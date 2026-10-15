using Web.Filters;
using Core.Extensions;
using Contracts.Modules.System;
using Microsoft.AspNetCore.Mvc;
using Core.Exceptions;
using Core.Infrastructure.Serialization;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 开放平台客户端凭据管理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/openapi-clients")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Produces("application/json")]
    public class OpenApiClientController(IOpenApiClientService openApiClientService, ITextProvider textProvider) : ControllerBase
    {
        private readonly IOpenApiClientService _openApiClientService = openApiClientService;
        private readonly ITextProvider _textProvider = textProvider;

        #region 管理员接口

        /// <summary>
        /// 客户端下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        [PermissionAuthorize(Permissions.OpenApi.Client.View)]
        public async Task<IActionResult> Options([FromQuery] OpenApiClientParameter query)
        {
            if (query == null)
            {
                query = new OpenApiClientParameter();
            }

            var result = await _openApiClientService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取客户端列表（分页 + 对象化查询参数）
        /// 支持启用状态（IsActive）、拥有者（OwnerUserId）、关键字（Keyword）；可自定义排序（OrderBy 如："SortOrder,-Id"）
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.OpenApi.Client.View)]
        [ProducesResponseType(typeof(IEnumerable<OpenApiClientDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<OpenApiClientDto>>> GetList([FromQuery] OpenApiClientParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<OpenApiClientDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var page = await _openApiClientService.GetPageAsync(pageParam, searchParam);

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

        /// <summary>
        /// 根据ID获取单个客户端
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.OpenApi.Client.View)]
        [ProducesResponseType(typeof(OpenApiClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OpenApiClientDto>> GetById([FromRoute] long id)
        {
            var result = await _openApiClientService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增客户端
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.OpenApi.Client.Add)]
        [ProducesResponseType(typeof(OpenApiClientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OpenApiClientDto>> Add([FromBody] OpenApiClientReqDto reqDto)
        {
            var result = await _openApiClientService.AddAsync(reqDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// 修改客户端
        /// </summary>
        [HttpPut("{id:long}")]
        [PermissionAuthorize(Permissions.OpenApi.Client.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update([FromRoute] long id, [FromBody] OpenApiClientReqDto reqDto)
        {
            await _openApiClientService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id:long}")]
        [PermissionAuthorize(Permissions.OpenApi.Client.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Patch([FromRoute] long id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<OpenApiClientReqDto> patchDocument)
        {
            await _openApiClientService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除客户端（支持单个）
        /// 说明：物理删除（硬删），直接从数据库移除记录
        /// </summary>
        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.OpenApi.Client.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete([FromRoute] long id)
        {
            await _openApiClientService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除客户端
        /// 说明：物理删除（硬删）
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.OpenApi.Client.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _openApiClientService.DeleteAsync(q => idList.Contains(q.Id));
            return NoContent();
        }

        /// <summary>
        /// 重置客户端密钥：重新生成并加密写库；明文密钥仅本接口返回一次，调用方需立即保存
        /// </summary>
        [HttpPost("{id:long}/reset-secret")]
        [PermissionAuthorize(Permissions.OpenApi.Client.Edit)]
        [ProducesResponseType(typeof(OpenApiClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OpenApiClientDto>> ResetSecret([FromRoute] long id)
        {
            var result = await _openApiClientService.ResetSecretAsync(id);
            return Ok(result);
        }

        #endregion
    }
}
