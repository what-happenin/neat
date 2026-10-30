using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Http;
using System.Net;
using Core.Infrastructure.Storage;
using Core.Infrastructure.Urls;
using Core.Infrastructure.Media;
using Core.Infrastructure.Security;
using Core.Constants.Security;
using System.Diagnostics.CodeAnalysis;
using System.Net.Sockets;
using System.Security.Cryptography;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Services.Foundation.Storage
{
    /// <summary>
    /// 文件上传服务（单活 Provider：通过 DI 注入 IFileStorage）
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 允许依赖 ConfigService
    /// 2. 严禁引用 User、Org 等同层服务
    /// 3. 严禁引用 L1 业务模块
    /// </remarks>
    [SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
        Justification = "SemaphoreSlim 仅作进程内并发闸门且未使用 AvailableWaitHandle，按官方说明无需释放。")]
    public class FileService : IFileService
    {
        /// <summary>
        /// 参与缩略图与水印处理的图片体积上限
        /// </summary>
        private const int ImageMaxSize = 28 * 1024 * 1024;

        /// <summary>
        /// 可直接上传的图片扩展名
        /// </summary>
        private static readonly HashSet<string> ImageExtensions =
            new(StringComparer.OrdinalIgnoreCase) { "bmp", "jpeg", "jpg", "gif", "png", "webp" };

        /// <summary>
        /// 禁止上传的可执行/脚本类扩展名（单一来源：UploadPolicy.BlockedExtensions，含 svg/html/php/exe 等高危类型）
        /// </summary>
        private static readonly HashSet<string> BlockedExtensions = UploadPolicy.BlockedExtensions;

        private readonly SemaphoreSlim _semaphore = new(1, 10);
        private readonly IConfigService _configService;
        private readonly IFileStorage _storage;
        private readonly ITextProvider _textProvider;

        public FileService(IConfigService configService, IFileStorage storage, ITextProvider textProvider)
        {
            _configService = configService;
            _storage = storage;
            _textProvider = textProvider;
        }

        /// <summary>
        /// 文件上传（返回的 FilePath 为 "/"+objectKey，数据库不存域名）
        /// </summary>
        public async Task<FileDto> SaveAsync(IFormFile file, string? fileExt, bool isThumb, bool isWater, int? thumbWidth = null, int? thumbHeight = null)
        {
            if (file.Length == 0)
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.SelectFile"));
            }
            if (fileExt == null)
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.UnknownUploadFailed"));
            }

            fileExt = fileExt.Trim('.');
            var config = await GetConfigAsync();
            EnsureUploadAllowed(config, fileExt, file.Length);

            // FR-4 内容级魔数校验（控制器之外的第二道防线，杜绝其它调用方绕过名称校验直接落盘）
            using (var verifyStream = file.OpenReadStream())
            {
                var header = new byte[16];
                var read = await verifyStream.ReadAsync(header.AsMemory(0, 16));
                var headerError = UploadSecurityValidator.ValidateFileHeader(fileExt, header.AsSpan(0, read));
                if (headerError != null)
                {
                    throw new ResponseException(_textProvider.Get("Foundation.File.ContentMismatch", fileExt));
                }
            }

            var newGuidName = Guid.NewGuid().ToString();
            var mainObjectKey = BuildObjectKey(config, $"{newGuidName}.{fileExt}");
            var thumbObjectKey = BuildObjectKey(config, $"{newGuidName}_thumb.{fileExt}");

            var fileDto = new FileDto();
            byte[]? fileData = null;
            byte[]? thumbData = null;

            // 只有 28M 以内的图片才做压缩、缩略图与水印处理
            if (file.ContentType.Contains("image") && file.Length <= ImageMaxSize)
            {
                await _semaphore.WaitAsync();
                try
                {
                    var byteData = await ReadAllBytesAsync(file);
                    if (config.ImgMaxHeight > 0 || config.ImgMaxWidth > 0)
                    {
                        fileData = ImageHelper.MakeThumbnail(byteData, fileExt, config.ImgMaxWidth, config.ImgMaxHeight);
                    }
                    if (isThumb && config.ThumbnailWidth > 0 && config.ThumbnailHeight > 0)
                    {
                        thumbData = ImageHelper.MakeThumbnail(byteData, fileExt,
                            thumbWidth ?? config.ThumbnailWidth, thumbHeight ?? config.ThumbnailHeight, config.ThumbnailMode);
                    }
                    if (isWater && config.WatermarkType > 0)
                    {
                        fileData = await ApplyWatermarkAsync(fileData ?? byteData, fileExt, config);
                    }
                }
                finally
                {
                    _semaphore.Release();
                }
            }

            // 主文件优先存处理后的数据，未处理时直接流式落盘
            if (fileData != null)
            {
                using var processed = new MemoryStream(fileData);
                fileDto.FilePath = "/" + await _storage.SaveAsync(processed, mainObjectKey, file.ContentType);
            }
            else
            {
                using var raw = file.OpenReadStream();
                fileDto.FilePath = "/" + await _storage.SaveAsync(raw, mainObjectKey, file.ContentType);
            }

            fileDto.ThumbPath = [];
            if (thumbData != null)
            {
                using var thumbs = new MemoryStream(thumbData);
                var savedThumbKey = await _storage.SaveAsync(thumbs, thumbObjectKey, file.ContentType);
                fileDto.ThumbPath.Add("/" + savedThumbKey);
            }

            fileDto.FileName = file.FileName;
            fileDto.FileSize = file.Length;
            fileDto.FileExt = fileExt;
            fileDto.ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? null : file.ContentType;
            fileDto.StorageProvider = CurrentProviderName();
            fileDto.Sha256 = fileData != null
                ? ComputeSha256(fileData)
                : await ComputeSha256Async(file);
            return fileDto;
        }

        /// <summary>
        /// 裁剪图片并保存（裁剪成功后删除原图）
        /// </summary>
        public async Task<FileDto> CropAsync(string fileUri, int cropWidth, int cropHeight, int X, int Y)
        {
            var fileExt = PathKeyHelper.GetFileExt(fileUri);
            if (string.IsNullOrEmpty(fileExt) || !IsImage(fileExt))
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.NotImage"));
            }

            var byteData = await LoadSourceBytesAsync(fileUri)
                ?? throw new ResponseException(_textProvider.Get("Foundation.File.OriginalImageUnavailable"));

            byteData = ImageHelper.MakeThumbnail(byteData, fileExt, cropWidth, cropHeight, X, Y);
            var result = await SaveImageAsync(byteData, fileUri);
            await DeleteAsync(fileUri);
            return result;
        }

        /// <summary>
        /// 保存远程图片到当前存储
        /// </summary>
        public async Task<FileDto> RemoteAsync(string sourceUri)
        {
            if (!IsExternalIpAddress(sourceUri))
            {
                throw new ResponseException("INVALID_URL");
            }

            using var client = new HttpClient();
            using var response = await client.GetAsync(sourceUri);
            if (response == null)
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.FetchFailed"));
            }
            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.FetchError", response.StatusCode, response.RequestMessage));
            }
            if (response.Content.Headers.ContentType?.MediaType?.Contains("image") == false)
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.FetchedNotImage"));
            }

            return await SaveImageAsync(await response.Content.ReadAsByteArrayAsync(), sourceUri);
        }

        /// <summary>
        /// 删除文件（兼容绝对 URL 与相对路径）
        /// </summary>
        public async Task<bool> DeleteAsync(string fileUri)
        {
            var keyOrPath = IsAbsoluteUrl(fileUri)
                ? new Uri(fileUri).AbsolutePath.TrimStart('/')
                : fileUri.TrimStart('/');
            return await _storage.DeleteAsync(keyOrPath);
        }

        /// <summary>
        /// 保存图片字节流（裁剪、远程抓取共用，落库前不再做缩放）
        /// </summary>
        private async Task<FileDto> SaveImageAsync(byte[] byteData, string fileName)
        {
            var fileExt = PathKeyHelper.GetFileExt(fileName);
            if (string.IsNullOrEmpty(fileExt) || !IsImage(fileExt))
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.NotImage"));
            }

            var config = await GetConfigAsync();
            EnsureUploadAllowed(config, fileExt, byteData.Length);

            if ((config.ImgMaxHeight > 0 || config.ImgMaxWidth > 0)
                && ImageHelper.MakeThumbnail(byteData, fileExt, config.ImgMaxWidth, config.ImgMaxHeight) is { } resized)
            {
                byteData = resized;
            }

            var objectKey = BuildObjectKey(config, $"{Guid.NewGuid()}.{fileExt}");
            var fileDto = new FileDto { ContentType = $"image/{fileExt}" };
            using (var ms = new MemoryStream(byteData))
            {
                fileDto.FilePath = "/" + await _storage.SaveAsync(ms, objectKey, fileDto.ContentType);
            }

            fileDto.FileName = fileName;
            fileDto.FileSize = byteData.Length;
            fileDto.FileExt = fileExt;
            fileDto.StorageProvider = CurrentProviderName();
            fileDto.Sha256 = ComputeSha256(byteData);
            return fileDto;
        }

        /// <summary>
        /// 读取上传文件全部字节
        /// </summary>
        private static async Task<byte[]> ReadAllBytesAsync(IFormFile file)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// 按水印类型叠加水印，返回处理后的字节；无有效水印时原样返回
        /// </summary>
        private async Task<byte[]?> ApplyWatermarkAsync(byte[] source, string fileExt, StorageConfig config)
        {
            switch (config.WatermarkType)
            {
                case 1:
                    return ImageHelper.LetterWatermark(source, fileExt, config.WatermarkText, config.WatermarkPosition,
                        config.WatermarkImgQuality, config.WatermarkFont, config.WatermarkFontSize);

                case 2:
                    var watermarkBytes = await LoadWatermarkPicAsync(config.WatermarkPic);
                    return watermarkBytes == null
                        ? source
                        : ImageHelper.ImageWatermark(source, fileExt, watermarkBytes, config.WatermarkPosition,
                            config.WatermarkImgQuality, config.WatermarkTransparency);

                default:
                    return source;
            }
        }

        /// <summary>
        /// 加载水印图片字节（存储层读取，不依赖物理路径）
        /// </summary>
        private async Task<byte[]?> LoadWatermarkPicAsync(string? watermarkPic)
        {
            if (string.IsNullOrEmpty(watermarkPic))
            {
                return null;
            }
            using var stream = await _storage.GetAsync(watermarkPic);
            if (stream == null)
            {
                return null;
            }
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// 按来源加载待裁剪图片：远程 URL 直取，本地走存储层
        /// </summary>
        private async Task<byte[]?> LoadSourceBytesAsync(string fileUri)
        {
            if (IsAbsoluteUrl(fileUri))
            {
                using var client = new HttpClient();
                return await client.GetByteArrayAsync(fileUri);
            }

            using var stream = await _storage.GetAsync(fileUri.TrimStart('/'));
            if (stream == null)
            {
                return null;
            }
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// 扩展名与体积双重校验，不通过直接拒绝上传
        /// </summary>
        private void EnsureUploadAllowed(StorageConfig config, string fileExt, long fileSize)
        {
            if (!CheckFileExt(config, fileExt))
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.ExtNotAllowed", fileExt));
            }
            if (!CheckFileSize(config, fileExt, fileSize))
            {
                throw new ResponseException(_textProvider.Get("Foundation.File.ExceedsSizeLimit"));
            }
        }

        /// <summary>
        /// 拼接对象键，目录结构与本地存储保持一致：{FilePath}/yyyyMMdd/ 或 {FilePath}/yyyyMM/dd/
        /// </summary>
        private static string BuildObjectKey(StorageConfig config, string fileName)
        {
            var prefix = config.FilePath?.Trim('/') ?? "upload";
            var folder = config.FileSave == 1
                ? DateTime.Now.ToString("yyyyMMdd")
                : $"{DateTime.Now:yyyyMM}/{DateTime.Now:dd}";
            return $"{prefix}/{folder}/{fileName}";
        }

        private async Task<StorageConfig> GetConfigAsync() => await _configService.GetAsync<StorageConfig>();

        private string CurrentProviderName()
            => _storage.GetType().Name.Contains("Aliyun", StringComparison.OrdinalIgnoreCase) ? "AliyunOss" : "Local";

        private static string? ComputeSha256(byte[] data)
        {
            try
            {
                return Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
            }
            catch
            {
                return null;
            }
        }

        private static async Task<string?> ComputeSha256Async(IFormFile file)
        {
            try
            {
                using var stream = file.OpenReadStream();
                using var sha = SHA256.Create();
                return Convert.ToHexString(await sha.ComputeHashAsync(stream)).ToLowerInvariant();
            }
            catch
            {
                return null;
            }
        }

        private static bool IsAbsoluteUrl(string uri)
            => uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
               || uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        private static bool IsImage(string? fileExt)
            => !string.IsNullOrWhiteSpace(fileExt) && ImageExtensions.Contains(fileExt);

        /// <summary>
        /// 先挡脚本类扩展名，再校验白名单（图片扩展名 + 视频扩展名 + 附件扩展名）
        /// </summary>
        private static bool CheckFileExt(StorageConfig config, string fileExt)
        {
            if (BlockedExtensions.Contains(fileExt))
            {
                return false;
            }
            var allowed = $"{config.FileExtension},{config.VideoExtension}".Split(',');
            return allowed.Any(ext => ext.Trim().Equals(fileExt, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 按文件类别挑选对应的体积上限（配置单位为 KB）
        /// </summary>
        private static bool CheckFileSize(StorageConfig config, string fileExt, long fileSize)
        {
            if (config.VideoExtension == null)
            {
                return false;
            }

            var videoExtensions = config.VideoExtension.Split(',');
            long limitKb;
            if (IsImage(fileExt))
            {
                limitKb = config.ImgSize;
            }
            else if (videoExtensions.Any(ext => ext.Trim().Equals(fileExt, StringComparison.OrdinalIgnoreCase)))
            {
                limitKb = config.VideoSize;
            }
            else
            {
                limitKb = config.AttachSize;
            }

            return limitKb <= 0 || fileSize <= limitKb * 1024;
        }

        /// <summary>
        /// 目标地址是否是公网可访问地址（私网地址一律拒绝）
        /// </summary>
        private static bool IsExternalIpAddress(string url)
        {
            var uri = new Uri(url);
            switch (uri.HostNameType)
            {
                case UriHostNameType.Dns:
                    return Dns.GetHostEntry(uri.DnsSafeHost).AddressList
                        .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                        .Any(ip => !IsPrivateIp(ip));

                case UriHostNameType.IPv4:
                    return !IsPrivateIp(IPAddress.Parse(uri.DnsSafeHost));

                default:
                    return false;
            }
        }

        /// <summary>
        /// 回环地址与 RFC1918 / 链路本地私网地址判定
        /// </summary>
        private static bool IsPrivateIp(IPAddress address)
        {
            if (IPAddress.IsLoopback(address))
            {
                return true;
            }
            if (address.AddressFamily != AddressFamily.InterNetwork)
            {
                return false;
            }

            var bytes = address.GetAddressBytes();
            return bytes[0] switch
            {
                10 => true,
                // 172.16.0.0 ~ 172.31.255.255
                172 => bytes[1] >= 16 && bytes[1] <= 31,
                192 => bytes[1] == 168,
                // 169.254.0.0 ~ 169.254.255.255
                169 => bytes[1] == 254,
                _ => false
            };
        }
    }
}
