using Common.Helpers;
using Common.Exceptions;
using IServices;
using Model.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Models.System;
using System.Net;
using Common.Infrastructure.Urls;
using Common.Infrastructure.Http;
using HttpRequest = Common.Infrastructure.Http.HttpRequest;

namespace API.Controllers
{
    /// <summary>
    /// 文件上传
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class UploadController(IWebHostEnvironment hostEnvironment, IFileService fileService, IFileAssetService fileAssetService, IUserService userService, IFileUrlProvider urlProvider, HttpClientWrapper httpClient) : ControllerBase
    {
        private readonly IWebHostEnvironment _hostEnvironment = hostEnvironment;
        private readonly IFileService _fileService = fileService;
        private readonly IFileAssetService _fileAssetService = fileAssetService;
        private readonly IUserService _userService = userService;
        private readonly IFileUrlProvider _urlProvider = urlProvider;
        private readonly HttpClientWrapper _httpClient = httpClient;

        /// <summary>
        /// 文件上传
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpLoadFile([FromForm] IFormCollection formCollection, [FromQuery] UploadParameter param)
        {
            //检查是否有文件上传
            if (formCollection.Files.Count == 0)
            {
                throw new ResponseException("请选择要上传文件");
            }
            var userId = _userService.GetUserId();
            if (userId <= 0) { throw new ResponseException("尚未登录或已超时，请登录后操作", Common.Emums.ErrorCode.TokenExpired); }

            List<FileDto> listFileDto = [];
            //创建MIME类型映射的提供程序
            var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
            //循环遍历要上传的文件
            foreach (IFormFile file in formCollection.Files)
            {
                string? fileExt = null;
                if (file.FileName.IndexOf('.') != -1)
                {
                    fileExt = FileUtils.GetFileExt(file.FileName);
                }
                else
                {
                    var dic = provider.Mappings.FirstOrDefault(x => x.Value.ToLower() == file.ContentType.ToLower());
                    fileExt = dic.Key?.Trim('.');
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
        public async Task<IActionResult> DeleteFile([FromQuery] string fileUri)
        {
            if (string.IsNullOrWhiteSpace(fileUri))
            {
                throw new ResponseException("文件路径不能为空");
            }
            await _fileService.DeleteAsync(fileUri);
            return Ok();
        }

        /// <summary>
        /// 加载远程图片返回Base64
        /// </summary>
        [HttpGet("remote")]
        [Authorize]
        public async Task<IActionResult> RemoteFile([FromQuery] string uri)
        {
            if (string.IsNullOrWhiteSpace(uri) || !uri.StartsWith("http"))
            {
                throw new ResponseException("请填写正确的网址");
            }
            var request = new HttpRequest
            {
                Url = uri,
                Method = HttpMethod.Get,
                ResponseMode = HttpResponseMode.Stream
            };
            var response = await _httpClient.SendAsync(request);

            if (response.ContentHeaders?.ContentType?.MediaType?.IndexOf("image") == -1)
            {
                throw new ResponseException($"抓取的不是图片文件");
            }
            byte[] byteData;
            using (var stream = response.Stream)
            {
                if (stream == null) throw new ResponseException("无法获取文件流");
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                byteData = ms.ToArray();
            }
            string result = Convert.ToBase64String(byteData);

            return Ok($"data:{response.ContentHeaders?.ContentType?.MediaType};base64,{result}");
        }
    }
}
