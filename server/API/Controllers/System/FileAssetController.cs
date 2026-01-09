using Common.Enums;
using Common.Helpers;
using Common.Exceptions;
using IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Entities.System;
using Model.Dtos.System;

namespace API.Controllers.System
{
    /// <summary>
    /// 文件资产管理 API
    /// 提供：创建文件资产记录
    /// </summary>
    [ApiController]
    [Route("system/file-assets")]
    [Route("api/system/file-assets")]
    [ApiExplorerSettings(GroupName = "system")]
    [Authorize]
    public class FileAssetController : ControllerBase
    {
        private readonly IFileAssetService _fileAssetService;
        private readonly IUserService _userService;

        public FileAssetController(IFileAssetService fileAssetService, IUserService userService)
        {
            _fileAssetService = fileAssetService;
            _userService = userService;
        }

        /// <summary>
        /// 创建文件资产记录
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<FileAssetDto>> CreateFileAsset([FromBody] CreateFileAssetDto dto)
        {
            var userId = _userService.GetUserId();
            if (userId <= 0)
            {
                throw new ResponseException("尚未登录或已超时，请登录后操作", ErrorCode.TokenExpired);
            }

            var fileAsset = new FileAsset
            {
                OwnerUserId = userId,
                StorageProvider = dto.StorageProvider ?? "Local",
                Path = dto.Path,
                Sha256 = dto.Sha256,
                Size = dto.Size,
                ContentType = dto.ContentType,
                MetaJson = dto.MetaJson
            };

            var id = await _fileAssetService.AddAsync(fileAsset);

            return Ok(new FileAssetDto
            {
                Id = id,
                Path = fileAsset.Path,
                Size = fileAsset.Size,
                ContentType = fileAsset.ContentType
            });
        }
    }
}

