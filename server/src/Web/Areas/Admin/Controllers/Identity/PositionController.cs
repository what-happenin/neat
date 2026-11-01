using Contracts.Modules.Identity;
using Microsoft.AspNetCore.Mvc;
using Domain.Abstractions.Dtos;
using Domain.Dtos.Identity;
using Domain.Dtos.Common;
using Core.Constants;
using Core.Infrastructure.Serialization;
using Microsoft.AspNetCore.JsonPatch;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 岗位表管理 API（岗位表管理）
    /// </summary>
    [Area("Admin")]
    [Route("/api/admin/identity/positions")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class PositionController : ControllerBase
    {
        private readonly IPositionService _positionService;

        public PositionController(IPositionService positionService)
        {
            _positionService = positionService;
        }

        /// <summary>
        /// 客户端下拉/选择（轻量，不分页）
        /// </summary>
        [HttpGet("options")]
        [PermissionAuthorize(Permissions.Identity.Position.View)]
        [ProducesResponseType(typeof(OptionsResult<OptionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Options([FromQuery] PositionParameter searchParam)
        {
            var result = await _positionService.GetOptionsAsync(searchParam);
            return Ok(result);
        }

        /// <summary>
        /// 分页查询岗位表
        /// </summary>
        // 分页头：沿用项目通用 SerializeJson 扩展（OpenApiClient/LoginLog 同款），避免额外类型依赖
        [HttpGet]
        [PermissionAuthorize(Permissions.Identity.Position.View)]
        [ProducesResponseType(typeof(IEnumerable<PositionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPage([FromQuery] PositionParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _positionService.GetPageAsync(pageParam, searchParam);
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
        /// 按 ID 查询岗位表
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.Identity.Position.View)]
        [ProducesResponseType(typeof(PositionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var dto = await _positionService.GetByIdAsync(id);
            return Ok(dto);
        }

        /// <summary>
        /// 新增岗位表
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Identity.Position.Add)]
        [ProducesResponseType(typeof(PositionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PositionDto>> Add([FromBody] PositionReqDto reqDto)
        {
            var dto = await _positionService.AddAsync(reqDto);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// 更新岗位表
        /// </summary>
        [HttpPut("{id:long}")]
        [PermissionAuthorize(Permissions.Identity.Position.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] PositionReqDto reqDto)
        {
            await _positionService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新岗位表（JSON Patch，供行内快改用）
        /// </summary>
        [HttpPatch("{id:long}")]
        [PermissionAuthorize(Permissions.Identity.Position.Edit)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<PositionReqDto> patchDocument)
        {
            await _positionService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除岗位表（单个）
        /// </summary>
        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.Identity.Position.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _positionService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除岗位表
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.Identity.Position.Delete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return BadRequest(new { message = "ids 不能为空" });
            }
            await _positionService.DeleteAsync(x => ids.Contains(x.Id));
            return NoContent();
        }
    }
}
