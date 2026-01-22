using Web.Filters;
using Core.Enums;
using Core.Extensions;
using Contracts.System;
using Microsoft.AspNetCore.Mvc;
using Core.Exceptions;
using Domain.Entities.System;
using Domain.Dtos.System;
using Core.Helpers;
using Domain.Dtos;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Constants;
using Microsoft.AspNetCore.Http;

namespace Web.Controllers.System
{
    /// <summary>
    /// 三方应用配置管理
    /// </summary>
    [Route("api/system/sys-apps")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    [Produces("application/json")]
    public class SysAppController(ISysAppService sysAppService, ITextProvider textProvider) : ControllerBase
    {
        private readonly ISysAppService _sysAppService = sysAppService;
        private readonly ITextProvider _textProvider = textProvider;

        #region 管理员接口

        /// <summary>
        /// 应用下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        [PermissionAuthorize(Permissions.System.SysApp.View)]
        public async Task<IActionResult> Options([FromQuery] SysAppParameter query)
        {
            if (query == null) query = new SysAppParameter();
            var result = await _sysAppService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取应用列表（分页 + 对象化查询参数）
        /// 支持启用状态（IsActive）、拥有者（OwnerUserId）、关键字（Keyword）；可自定义排序（OrderBy 如："SortOrder,-Id"）
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.SysApp.View)]
        [ProducesResponseType(typeof(IEnumerable<SysAppDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SysAppDto>>> GetList([FromQuery] SysAppParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<SysAppDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var page = await _sysAppService.GetPageAsync(pageParam, searchParam);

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

        /// <summary>
        /// 根据ID获取单个应用
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.System.SysApp.View)]
        [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SysAppDto>> GetById([FromRoute] long id)
        {
            var result = await _sysAppService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增应用
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.SysApp.Add)]
        [ProducesResponseType(typeof(SysAppDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SysAppDto>> Add([FromBody] SysAppReqDto reqDto)
        {
            var result = await _sysAppService.AddAsync(reqDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// 修改应用
        /// </summary>
        [HttpPut("{id:long}")]
        [PermissionAuthorize(Permissions.System.SysApp.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update([FromRoute] long id, [FromBody] SysAppReqDto reqDto)
        {
            await _sysAppService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id:long}")]
        [PermissionAuthorize(Permissions.System.SysApp.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Patch([FromRoute] long id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<SysAppReqDto> patchDocument)
        {
            await _sysAppService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除应用（支持单个）
        /// 说明：物理删除（硬删），直接从数据库移除记录
        /// </summary>
        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.System.SysApp.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete([FromRoute] long id)
        {
            await _sysAppService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除应用
        /// 说明：物理删除（硬删）
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.SysApp.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _sysAppService.DeleteAsync(q => idList.Contains(q.Id));
            return NoContent();
        }

        #endregion
    }
}
