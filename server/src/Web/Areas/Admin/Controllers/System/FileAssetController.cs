using Core.Enums;
using Core.Infrastructure.Serialization;
using Core.Infrastructure.Urls;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 文件资产管理 API
    /// 提供：创建文件资产记录
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/system/file-assets")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class FileAssetController : ControllerBase
    {
        private readonly IFileAssetService _fileAssetService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IFileUrlProvider _urlProvider;
        private readonly ITextProvider _textProvider;

        public FileAssetController(IFileAssetService fileAssetService, ICurrentUserService currentUserService, IMapper mapper, IFileUrlProvider urlProvider, ITextProvider textProvider)
        {
            _fileAssetService = fileAssetService;
            _currentUserService = currentUserService;
            _mapper = mapper;
            _urlProvider = urlProvider;
            _textProvider = textProvider;
        }

        [HttpGet]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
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
            Response.Headers.Append("x-pagination", paginationMetadata.SerializeJson());

            return Ok(page.Items);
        }

        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var asset = await _fileAssetService.GetByIdAsync(id);
            if (asset == null)
            {
                throw new ResponseException(_textProvider.Get("System.FileAsset.NotFound", id), ErrorCode.NotFound);
            }

            var dto = _mapper.Map<FileAssetDto>(asset);
            dto.Url = _urlProvider.ToPublicUrl(asset.Path) ?? asset.Path;

            return Ok(dto);
        }

        /// <summary>
        /// 创建文件资产记录
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.FileAsset.View)]
        public async Task<ActionResult<FileAssetDto>> CreateFileAsset([FromBody] CreateFileAssetDto dto)
        {
            var userId = _currentUserService.GetUserId();
            if (userId <= 0)
            {
                throw new ResponseException(_textProvider.Get("Identity.User.NotLoggedIn"), ErrorCode.TokenExpired);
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
                Url = _urlProvider.ToPublicUrl(fileAsset.Path) ?? fileAsset.Path,
                Size = fileAsset.Size,
                ContentType = fileAsset.ContentType
            });
        }

        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.System.FileAsset.Delete)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _fileAssetService.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete]
        [PermissionAuthorize(Permissions.System.FileAsset.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"), ErrorCode.ParamError);
            }

            var idList = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(static x => long.TryParse(x, out var value) ? value : (long?)null)
                .Where(static x => x.HasValue)
                .Select(static x => x!.Value)
                .ToList();

            if (idList.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"), ErrorCode.ParamError);
            }

            foreach (var id in idList)
            {
                await _fileAssetService.DeleteAsync(id);
            }

            return NoContent();
        }
    }
}
