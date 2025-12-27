using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Infrastructure.Http;
using IServices;
using Model.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.Collections;
using System.Net;
using Common.Infrastructure.Storage;
using System.Security.Cryptography;
using Services;

namespace Services.System
{
    /// <summary>
    /// 文件上传接口实现（单活Provider：通过DI注入IFileStorage）
    /// </summary>
    public class FileService : IFileService
    {
        private const int ChunkSize = 4 * 1024 * 1024; // 每个分片的大小
        private const int ImageMaxSize = 28 * 1024 * 1024; // 缩略图和水印最大值
        private readonly SemaphoreSlim _semaphore = new(1, 10); // 初始化信号量为1，表示只允许一个线程进入
        private readonly IConfigService _configService;
        private readonly IFileStorage _storage; // 运行期仅注入一个实现：本地或OSS

        public FileService(IConfigService configService, IFileStorage storage)
        {
            _configService = configService;
            _storage = storage;
        }

        private static string BuildObjectKey(SysConfigDto config, string fileName)
        {
            // 与本地一致的目录结构：/FilePath/yyyyMM/dd/ 或 yyyyMMdd/
            string prefix = config.FilePath?.Trim('/') ?? "upload";
            string folder = config.FileSave == 1 ? DateTime.Now.ToString("yyyyMMdd") : (DateTime.Now.ToString("yyyyMM") + "/" + DateTime.Now.ToString("dd"));
            return $"{prefix}/{folder}/{fileName}";
        }

        #region 公开的方法
        /// <summary>
        /// 文件分片上传方法（返回的FilePath为"/"+objectKey，数据库不存域名）
        /// </summary>
        /// <param name="file">IFormFile</param>
        /// <param name="fileExt">文件扩展名</param>
        /// <param name="isThumb">是否生成缩略图</param>
        /// <param name="isWater">是否水印</param>
        /// <param name="thumbWidth">缩略图宽</param>
        /// <param name="thumbHeight">缩略图高</param>
        public async Task<FileDto> SaveAsync(IFormFile file, string? fileExt, bool isThumb, bool isWater, int? thumbWidth = null, int? thumbHeight = null)
        {
            // 检查文件字节数组是否为NULL
            if (file.Length == 0)
            {
                throw new ResponseException("请选择要上传的文件");
            }
            //检查扩展名是否为Null
            if (fileExt == null)
            {
                throw new ResponseException("未知文件上传失败");
            }
            fileExt = fileExt.Trim('.'); //去掉.只保留扩展名
            // 取得站点配置信息
            var config = await GetConfigAsync();
            // 检查文件扩展名是否合法
            if (!CheckFileExt(config, fileExt))
            {
                throw new ResponseException($"不允许上传{fileExt}类型的文件");
            }
            // 检查文件大小是否合法
            if (!CheckFileSize(config, fileExt, file.Length))
            {
                throw new ResponseException($"文件超过限制的大小");
            }

            string newGuidName = Guid.NewGuid().ToString(); // 随机生成的Guid文件名
            string newFileName = $"{newGuidName}.{fileExt}"; // 生成新的文件名
            string newThumbnailFileName = $"{newGuidName}_thumb.{fileExt}"; // 生成缩略图文件名

            // 预构造对象键（与本地目录结构一致，无前导斜杠）
            string mainObjectKey = BuildObjectKey(config, newFileName);
            string thumbObjectKey = BuildObjectKey(config, newThumbnailFileName);

            FileDto fileDto = new(); // 返回的文件信息对象
            byte[]? fileData = null; // 要存储的文件流（可能为压缩/水印后的图片数据）
            byte[]? thumbData = null; // 缩略图的文件流

            // 如果是图片且在28M以内则需要检查缩略图和水印
            if (file.ContentType.Contains("image") && file.Length <= ImageMaxSize)
            {
                //等待信号量变得可用
                await _semaphore.WaitAsync();

                try
                {
                    byte[] byteData;
                    // 读取文件流
                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        byteData = ms.ToArray(); // 转换成二进制
                    }
                    // 超设定最大宽高
                    if (config.ImgMaxHeight > 0 || config.ImgMaxWidth > 0)
                    {
                        fileData = ImageHelper.MakeThumbnail(byteData, fileExt, config.ImgMaxWidth, config.ImgMaxHeight);
                    }
                    // 缩略图
                    if (isThumb && config.ThumbnailWidth > 0 && config.ThumbnailHeight > 0)
                    {
                        thumbData = ImageHelper.MakeThumbnail(byteData, fileExt, thumbWidth ?? config.ThumbnailWidth, thumbHeight ?? config.ThumbnailHeight, config.ThumbnailMode);
                    }
                    // 水印
                    if (isWater && config.WatermarkType > 0)
                    {
                        switch (config.WatermarkType)
                        {
                            case 1:
                                fileData = ImageHelper.LetterWatermark(fileData ?? byteData, fileExt, config.WatermarkText, config.WatermarkPosition,
                                    config.WatermarkImgQuality, config.WatermarkFont, config.WatermarkFontSize);
                                break;
                            case 2:
                                // 获取水印图片数据 (不再依赖物理路径)
                                if (!string.IsNullOrEmpty(config.WatermarkPic))
                                {
                                    byte[]? watermarkBytes = null;
                                    using (var wStream = await _storage.GetAsync(config.WatermarkPic))
                                    {
                                        if (wStream != null)
                                        {
                                            using var wMs = new MemoryStream();
                                            await wStream.CopyToAsync(wMs);
                                            watermarkBytes = wMs.ToArray();
                                        }
                                    }

                                    if (watermarkBytes != null)
                                    {
                                        fileData = ImageHelper.ImageWatermark(fileData ?? byteData, fileExt,
                                            watermarkBytes, config.WatermarkPosition,
                                            config.WatermarkImgQuality, config.WatermarkTransparency);
                                    }
                                }
                                break;
                        }
                    }
                }
                finally
                {
                    _semaphore.Release();
                }
            }

            // 保存主文件
            string savedMainKey;
            if (fileData != null)
            {
                using var ms = new MemoryStream(fileData);
                savedMainKey = await _storage.SaveAsync(ms, mainObjectKey, file.ContentType);
            }
            else
            {
                using var input = file.OpenReadStream();
                savedMainKey = await _storage.SaveAsync(input, mainObjectKey, file.ContentType);
            }
            // 数据层统一存相对路径（带前导/以兼容历史调用）
            fileDto.FilePath = "/" + savedMainKey;

            // 保存缩略图
            if (thumbData != null)
            {
                using var tms = new MemoryStream(thumbData);
                var savedThumbKey = await _storage.SaveAsync(tms, thumbObjectKey, file.ContentType);
                fileDto.ThumbPath = new List<string> { "/" + savedThumbKey };
            }
            else
            {
                fileDto.ThumbPath = new List<string>();
            }

            // 附加信息
            fileDto.FileName = file.FileName;
            fileDto.FileSize = file.Length;
            fileDto.FileExt = fileExt;
            fileDto.ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? null : file.ContentType;
            fileDto.StorageProvider = _storage.GetType().Name.Contains("Aliyun", StringComparison.OrdinalIgnoreCase) ? "AliyunOss" : "Local";

            try
            {
                if (fileData != null)
                {
                    using var sha = SHA256.Create();
                    var hash = sha.ComputeHash(fileData);
                    fileDto.Sha256 = BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
                }
                else
                {
                    using var s = file.OpenReadStream();
                    using var sha = SHA256.Create();
                    var hash = await sha.ComputeHashAsync(s);
                    fileDto.Sha256 = BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
                }
            }
            catch { }

            return fileDto;
        }

        /// <summary>
        /// 裁剪图片并保存
        /// </summary>
        public async Task<FileDto> CropAsync(string fileUri, int cropWidth, int cropHeight, int X, int Y)
        {
            string fileExt = FileUtils.GetFileExt(fileUri); //文件扩展名，不含“.”
            if (string.IsNullOrEmpty(fileExt) || !IsImage(fileExt))
            {
                throw new ResponseException($"该文件不是图片");
            }

            byte[]? byteData = null;
            //判断是否远程文件
            if (fileUri.ToLower().StartsWith("http://") || fileUri.ToLower().StartsWith("https://"))
            {
                using HttpClient client = new();
                byteData = await client.GetByteArrayAsync(fileUri);
            }
            else //本地源文件 (存储在当前配置的 Storage 中)
            {
                // 解析 objectKey (去掉开头的 /)
                string key = fileUri.TrimStart('/');
                using var stream = await _storage.GetAsync(key);
                if (stream != null)
                {
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    byteData = ms.ToArray();
                }
            }
            if (byteData == null)
            {
                throw new ResponseException($"无法获取原图片");
            }
            //裁剪后得到文件流
            byteData = ImageHelper.MakeThumbnail(byteData, fileExt, cropWidth, cropHeight, X, Y);

            //保存文件
            var result = await SaveImageAsync(byteData, fileUri);
            // 删除原图
            await DeleteAsync(fileUri);

            return result;
        }

        /// <summary>
        /// 保存远程图片到本地
        /// </summary>
        public async Task<FileDto> RemoteAsync(string sourceUri)
        {
            if (!IsExternalIPAddress(sourceUri))
            {
                throw new ResponseException($"INVALID_URL");
            }
            using var response = await new HttpClient().GetAsync(sourceUri);
            if (response == null)
            {
                throw new ResponseException($"抓取文件错误");
            }
            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new ResponseException($"错误码：{response?.StatusCode}, {response?.RequestMessage}");
            }
            if (response.Content.Headers.ContentType?.MediaType?.IndexOf("image") == -1)
            {
                throw new ResponseException($"抓取的不是图片文件");
            }
            byte[] byteData = await response.Content.ReadAsByteArrayAsync();

            return await SaveImageAsync(byteData, sourceUri);
        }

        /// <summary>
        /// 删除文件（兼容绝对URL与相对路径）
        /// </summary>
        public async Task<bool> DeleteAsync(string fileUri)
        {
            // 解析 objectKey 或相对路径
            string keyOrPath;
            if (fileUri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || fileUri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                var u = new Uri(fileUri);
                keyOrPath = u.AbsolutePath.TrimStart('/');
            }
            else
            {
                keyOrPath = fileUri.TrimStart('/');
            }
            return await _storage.DeleteAsync(keyOrPath);
        }
        #endregion

        #region 辅助的私有方法
        /// <summary>
        /// 保存文件流的图片
        /// </summary>
        private async Task<FileDto> SaveImageAsync(byte[] byteData, string fileName)
        {
            string fileExt = FileUtils.GetFileExt(fileName); //文件扩展名，不含“.”
            var config = await GetConfigAsync(); // 取得站点配置信息
            var fileDto = new FileDto(); // 返回信息

            if (string.IsNullOrEmpty(fileExt) || !IsImage(fileExt))
            {
                throw new ResponseException($"该文件不是图片");
            }
            if (!CheckFileExt(config, fileExt))
            {
                throw new ResponseException($"不允许上传{fileExt}类型的文件");
            }
            if (!CheckFileSize(config, fileExt, byteData.Length))
            {
                throw new ResponseException($"文件超过限制的大小");
            }
            if (config.ImgMaxHeight > 0 || config.ImgMaxWidth > 0)
            {
                var thumbData = ImageHelper.MakeThumbnail(byteData, fileExt, config.ImgMaxWidth, config.ImgMaxHeight);
                if (thumbData != null)
                {
                    byteData = thumbData;
                }
            }
            string newFileName = Guid.NewGuid() + "." + fileExt; // 随机生成新的文件名
            string objectKey = BuildObjectKey(config, newFileName);

            // 保存文件（返回对象键）
            using (var ms = new MemoryStream(byteData))
            {
                var savedKey = await _storage.SaveAsync(ms, objectKey, $"image/{fileExt}");
                fileDto.FilePath = "/" + savedKey; // 库里存相对路径
            }

            //返回成功信息
            fileDto.FileName = fileName;
            fileDto.FileSize = byteData.Length;
            fileDto.FileExt = fileExt;
            fileDto.ContentType = $"image/{fileExt}";
            fileDto.StorageProvider = _storage.GetType().Name.Contains("Aliyun", StringComparison.OrdinalIgnoreCase) ? "AliyunOss" : "Local";
            try
            {
                using var sha = SHA256.Create();
                var hash = sha.ComputeHash(byteData);
                fileDto.Sha256 = BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
            }
            catch { }
            return fileDto;
        }

        /// <summary>
        /// 获取系统配置信息
        /// </summary>
        private async Task<SysConfigDto> GetConfigAsync()
        {
            var sysConfig = await _configService.QueryByTypeAsync(ConfigType.SysConfig);
            if (sysConfig == null)
            {
                throw new ResponseException("系统配置信息不存在");
            }
            var config = JsonHelper.ToJson<SysConfigDto>(sysConfig.JsonData);
            if (config == null)
            {
                throw new ResponseException("系统配置信息格式有误");
            }
            return config;
        }

        private string GetUpLoadPath(SysConfigDto config)
        {
            string path = $"/{config.FilePath}/";
            switch (config.FileSave)
            {
                case 1: //按年月日每天一个文件夹
                    path += DateTime.Now.ToString("yyyyMMdd");
                    break;
                default: //按年月/日存入不同的文件夹
                    path += DateTime.Now.ToString("yyyyMM") + "/" + DateTime.Now.ToString("dd");
                    break;
            }
            return path + "/";
        }

        private bool IsImage(string? fileExt)
        {
            if (string.IsNullOrWhiteSpace(fileExt))
            {
                return false;
            }
            ArrayList al = new ArrayList();
            al.Add("bmp");
            al.Add("jpeg");
            al.Add("jpg");
            al.Add("gif");
            al.Add("png");
            al.Add("webp");
            if (al.Contains(fileExt.ToLower()))
            {
                return true;
            }
            return false;
        }

        private bool CheckFileExt(SysConfigDto config, string fileExt)
        {
            //检查危险文件
            string[] excExt = { "asp", "aspx", "ashx", "asa", "asmx", "asax", "php", "jsp", "htm", "html" };
            for (int i = 0; i < excExt.Length; i++)
            {
                if (excExt[i].ToLower() == fileExt.ToLower())
                {
                    return false;
                }
            }
            //检查合法文件
            string[] allowExt = (config.FileExtension + "," + config.VideoExtension).Split(',');
            for (int i = 0; i < allowExt.Length; i++)
            {
                if (allowExt[i].ToLower() == fileExt.ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        private bool CheckFileSize(SysConfigDto config, string fileExt, long fileSize)
        {
            if (config.VideoExtension == null) return false;
            ArrayList lsVideoExt = new(config.VideoExtension.ToLower().Split(','));
            if (IsImage(fileExt))
            {
                if (config.ImgSize > 0 && fileSize > config.ImgSize * 1024)
                {
                    return false;
                }
            }
            else if (lsVideoExt.Contains(fileExt.ToLower()))
            {
                if (config.VideoSize > 0 && fileSize > config.VideoSize * 1024)
                {
                    return false;
                }
            }
            else
            {
                if (config.AttachSize > 0 && fileSize > config.AttachSize * 1024)
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsExternalIPAddress(string url)
        {
            var uri = new Uri(url);
            switch (uri.HostNameType)
            {
                case UriHostNameType.Dns:
                    var ipHostEntry = Dns.GetHostEntry(uri.DnsSafeHost);
                    foreach (IPAddress ipAddress in ipHostEntry.AddressList)
                    {
                        byte[] ipBytes = ipAddress.GetAddressBytes();
                        if (ipAddress.AddressFamily == global::System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            if (!IsPrivateIP(ipAddress))
                            {
                                return true;
                            }
                        }
                    }
                    break;

                case UriHostNameType.IPv4:
                    return !IsPrivateIP(IPAddress.Parse(uri.DnsSafeHost));
            }
            return false;
        }

        private bool IsPrivateIP(IPAddress myIPAddress)
        {
            if (IPAddress.IsLoopback(myIPAddress)) return true;
            if (myIPAddress.AddressFamily == global::System.Net.Sockets.AddressFamily.InterNetwork)
            {
                byte[] ipBytes = myIPAddress.GetAddressBytes();
                if (ipBytes[0] == 10)
                {
                    return true;
                }
                else if (ipBytes[0] == 172 && ipBytes[1] == 16)
                {
                    return true;
                }
                else if (ipBytes[0] == 192 && ipBytes[1] == 168)
                {
                    return true;
                }
                else if (ipBytes[0] == 169 && ipBytes[1] == 254)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
