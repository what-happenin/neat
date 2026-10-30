using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Core.Infrastructure.Urls;
using Core.Infrastructure.Http;
using Core.Infrastructure.Security;
using HttpRequest = Core.Infrastructure.Http.HttpRequest;
using Core.Infrastructure.Storage;
using Newtonsoft.Json;
using Core.Constants;
using Core.Constants.Security;
using Web.Filters;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 文件上传
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/uploads")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class UploadController(
        IFileService fileService,
        IFileAssetService fileAssetService,
        ICurrentUserService currentUserService,
        IFileUrlProvider urlProvider,
        HttpClientWrapper httpClient,
        IFileStorage fileStorage,
        SafeRemoteFetchService safeRemoteFetch,
        ITextProvider textProvider) : ControllerBase
    {
        private readonly IFileService _fileService = fileService;
        private readonly IFileAssetService _fileAssetService = fileAssetService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IFileUrlProvider _urlProvider = urlProvider;
        private readonly HttpClientWrapper _httpClient = httpClient;
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly SafeRemoteFetchService _safeRemoteFetch = safeRemoteFetch;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 文件上传
        /// </summary>
        [HttpPost]
        [Authorize]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        [EnableRateLimiting("UploadPolicy")]
        public async Task<IActionResult> UpLoadFile([FromForm] IFormCollection formCollection, [FromQuery] UploadParameter param)
        {
            //检查是否有文件上传
            if (formCollection.Files.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("System.Upload.FileRequired"));
            }
            var userId = _currentUserService.GetUserId();
            //if (userId <= 0) { throw new ResponseException("尚未登录或已超时，请登录后操作", Core.Enums.ErrorCode.TokenExpired); }

            List<FileDto> listFileDto = [];
            //循环遍历要上传的文件
            foreach (IFormFile file in formCollection.Files)
            {
                // FR-4 名称级安全校验（白名单 + 双扩展名归一 + 路径穿越 + 超长名）；内容级魔数校验在 FileService.SaveAsync 兜底
                var nameError = UploadSecurityValidator.ValidateFileName(file.FileName);
                if (nameError != null)
                {
                    // 区分「拒绝列表 / 白名单外 / 名称非法（穿越、超长）」三类提示，避免把穿越/超长误报为扩展名问题
                    var ext = UploadSecurityValidator.GetLastExtension(file.FileName);
                    var msg = UploadPolicy.IsBlocked(ext)
                        ? _textProvider.Get("System.Upload.ExtBlocked", ext)
                        : UploadPolicy.IsAllowed(ext)
                            ? _textProvider.Get("System.Upload.NameIllegal")
                            : _textProvider.Get("System.Upload.ExtNotAllowed", ext);
                    throw new ResponseException(msg);
                }

                string? fileExt = null;
                if (file.FileName.Contains('.'))
                {
                    fileExt = PathKeyHelper.GetFileExt(file.FileName);
                }

                // 1) 保存文件并获取文件信息（含 contentType/sha256/storageProvider 等）
                var dto = await _fileService.SaveAsync(file, fileExt, param.Thumb > 0, param.Water > 0, param.TWidth, param.THeight);

                // 2) 登记或复用文件资产（幂等 + 并发防抖）  TODO:这里可以优化。是文件上传了才做幂等判断吗？不是没有意义了
                var asset = await _fileAssetService.AddOrGetAsync(new FileAsset
                {
                    OwnerUserId = userId,
                    StorageProvider = dto.StorageProvider ?? "Local",
                    Path = dto.FilePath ?? string.Empty,
                    Sha256 = dto.Sha256,
                    Size = dto.FileSize,
                    ContentType = dto.ContentType,
                    OriginalName = file.FileName,
                    FileExtension = fileExt,
                    MetaJson = null
                });
                dto.AssetId = asset.Id;

                // 3) 为前端展示提供可访问URL（根据当前Provider拼接/签名），但入库仍仅保存相对路径
                dto.FilePath = _urlProvider.ToPublicUrl(dto.FilePath, HttpContext);

                listFileDto.Add(dto);
            }
            //返回文件上传地址（含资产信息）
            return Ok(listFileDto);
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        [HttpDelete]
        [Authorize]
        [PermissionAuthorize(Permissions.System.FileAsset.Delete)]
        public async Task<IActionResult> DeleteFile([FromQuery] string fileUri)
        {
            if (string.IsNullOrWhiteSpace(fileUri))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.FilePathRequired"));
            }
            await _fileService.DeleteAsync(fileUri);
            return Ok();
        }

        /// <summary>
        /// 加载远程图片返回Base64（FR-5 走 SSRF 防护：仅公网 http/https，解析后固定已验证 IP 建连、禁重定向）
        /// </summary>
        [HttpGet("remote")]
        [Authorize]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        [EnableRateLimiting("UploadPolicy")]
        public async Task<IActionResult> RemoteFile([FromQuery] string uri)
        {
            if (string.IsNullOrWhiteSpace(uri) || !uri.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.InvalidUrl"));
            }

            // SSRF 防护统一入口：内网/回环/域名解析到私网段/重定向跳板全部在 SafeRemoteFetchService 内拦截
            try
            {
                var (_, byteData, contentType) = await _safeRemoteFetch.FetchAsync(uri, HttpContext.RequestAborted);
                if (contentType is null || contentType.IndexOf("image", StringComparison.OrdinalIgnoreCase) == -1)
                {
                    throw new ResponseException(_textProvider.Get("System.Upload.NotImage"));
                }

                string result = Convert.ToBase64String(byteData);
                return Ok($"data:{contentType};base64,{result}");
            }
            catch (HttpRequestException)
            {
                // 内网/回环/拦截/超时/大小超限统一按 SSRF 拒绝提示；Serilog 已记录详情
                throw new ResponseException(_textProvider.Get("System.Upload.RemoteUrlBlocked"));
            }
        }

        #region OSS Direct Upload

        /// <summary>
        /// 获取OSS上传签名 (Policy)
        /// </summary>
        /// <param name="fileName">文件名 (用于生成后缀)</param>
        /// <param name="dirType">目录类型 (e.g. upload, avatar, document)</param>
        /// <returns>签名信息</returns>
        [HttpGet("oss/policy")]
        [Authorize]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        [EnableRateLimiting("UploadPolicy")]
        public IActionResult GetPolicy([FromQuery] string fileName, [FromQuery] string dirType = "upload")
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.FileNameRequired"));
            }

            // FR-4 名称级安全校验（白名单 + 双扩展名归一 + 路径穿越 + 超长名），直传签名阶段即拒绝高危后缀
            var nameError = UploadSecurityValidator.ValidateFileName(fileName);
            if (nameError != null)
            {
                var ext = UploadSecurityValidator.GetLastExtension(fileName);
                var msg = UploadPolicy.IsBlocked(ext)
                    ? _textProvider.Get("System.Upload.ExtBlocked", ext)
                    : UploadPolicy.IsAllowed(ext)
                        ? _textProvider.Get("System.Upload.NameIllegal")
                        : _textProvider.Get("System.Upload.ExtNotAllowed", ext);
                throw new ResponseException(msg);
            }
            // dirType 不经 ValidateFileName（非文件名），此处独立防路径穿越
            if (UploadSecurityValidator.ContainsTraversal(dirType))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.NameIllegal"));
            }

            // 规范化目录类型，防止路径穿越
            dirType = dirType.Trim().TrimStart('/').TrimEnd('/').Replace("..", "").Replace("\\", "/");
            if (string.IsNullOrWhiteSpace(dirType))
            {
                dirType = "upload";
            }

            // 构造目录前缀：{dirType}/{yyyyMM}/{dd}/
            string folder = DateTime.Now.ToString("yyyyMM") + "/" + DateTime.Now.ToString("dd");
            string dir = $"{dirType}/{folder}/";

            try
            {
                var result = _fileStorage.GeneratePostPolicy(dir, fileName);
                return Ok(result);
            }
            catch (NotSupportedException)
            {
                throw new ResponseException(_textProvider.Get("System.Upload.DirectUploadNotSupported"));
            }
        }

        /// <summary>
        /// 上传完成回调
        /// </summary>
        /// <param name="input">回调参数</param>
        /// <returns>文件信息</returns>
        [HttpPost("oss/callback")]
        [Authorize]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        [EnableRateLimiting("ExternalCallbackPolicy")]
        public async Task<IActionResult> Callback([FromBody] OssCallbackDto input)
        {
            var userId = _currentUserService.GetUserId();
            // 校验参数
            if (string.IsNullOrWhiteSpace(input.ObjectKey))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.ObjectKeyRequired"));
            }

            // FR-4 直传登记链路安全校验：扩展名白名单 + 双扩展名归一 + 路径穿越（直传只有登记这一道防线，必须在此收口）
            var fileName = input.OriginalName ?? input.ObjectKey;
            var nameError = UploadSecurityValidator.ValidateFileName(fileName);
            if (nameError != null)
            {
                var ext = UploadSecurityValidator.GetLastExtension(fileName);
                var msg = UploadPolicy.IsBlocked(ext)
                    ? _textProvider.Get("System.Upload.ExtBlocked", ext)
                    : _textProvider.Get("System.Upload.ExtNotAllowed", ext);
                throw new ResponseException(msg);
            }
            if (UploadSecurityValidator.ContainsTraversal(input.ObjectKey))
            {
                throw new ResponseException(_textProvider.Get("System.Upload.NameIllegal"));
            }

            // 登记文件资产 (使用 AddOrGetAsync 实现幂等)
            // 注意：StorageProvider 默认为 AliyunOss，因为这是直传接口
            // 路径处理：OSS Key 通常不带 /，但系统内部 Path 习惯带 /
            var path = "/" + input.ObjectKey.TrimStart('/');

            var asset = await _fileAssetService.AddOrGetAsync(new FileAsset
            {
                OwnerUserId = userId,
                StorageProvider = "AliyunOss",
                Path = path,
                Sha256 = input.Sha256,
                Size = input.FileSize,
                ContentType = input.ContentType,
                OriginalName = input.OriginalName,
                FileExtension = PathKeyHelper.GetFileExt(input.OriginalName),
                MetaJson = JsonConvert.SerializeObject(new { input.OriginalName })
            });

            // 构造返回结果
            var dto = new FileDto
            {
                AssetId = asset.Id,
                FileName = input.OriginalName,
                FileSize = input.FileSize,
                FileExt = PathKeyHelper.GetFileExt(input.OriginalName),
                ContentType = input.ContentType,
                Sha256 = asset.Sha256,
                StorageProvider = asset.StorageProvider,
                FilePath = _urlProvider.ToPublicUrl(asset.Path, HttpContext),
                ThumbPath = new List<string>() // 直传暂不处理缩略图
            };

            return Ok(dto);
        }

        #endregion
    }
}
