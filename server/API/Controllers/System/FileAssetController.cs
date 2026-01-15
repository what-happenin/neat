using System;
using System.Linq;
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

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] FileAssetParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _fileAssetService.GetPageAsync(pageParam, searchParam);

            var paginationMetadata = new
            {
                totalCount = page.TotalCount,
                pageSize = page.PageSize,
                pageIndex = page.PageIndex,
                totalPages = page.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            return Ok(page.Items);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var asset = await _fileAssetService.GetByIdAsync(id);
            if (asset == null)
            {
                throw new ResponseException("文件资产不存在或已删除", ErrorCode.NotFound);
            }

            var dto = new FileAssetDto
            {
                Id = asset.Id,
                Path = asset.Path,
                Size = asset.Size,
                ContentType = asset.ContentType
            };

            return Ok(dto);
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

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _fileAssetService.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                throw new ResponseException("参数不符合规范", ErrorCode.ParamError);
            }

            var idList = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => long.TryParse(x, out var value) ? value : (long?)null)
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .ToList();

            if (idList.Count == 0)
            {
                throw new ResponseException("参数不符合规范", ErrorCode.ParamError);
            }

            foreach (var id in idList)
            {
                await _fileAssetService.DeleteAsync(id);
            }

            return NoContent();
        }
    }
}
