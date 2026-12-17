using AutoMapper;
using Core.Constants;
using Core.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Server.Core.Infrastructure.Localization.Abstractions;
using Web.Filters;
using Web.Hosting.Controllers;
using Contracts.Modules.System;
using Domain.Abstractions.Dtos;
using Domain.Dtos.System;
using Domain.Entities.System;
using Core.Models;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 字典管理接口（两级字典：类型 DictType + 数据 DictData，管理侧 CRUD + 公共查询）
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/dicts")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class DictController(IDictService dictService, IMapper mapper, ITextProvider textProvider) : AdminControllerBase(textProvider)
    {
        private readonly IDictService _dictService = dictService;
        private readonly IMapper _mapper = mapper;

        // ==================== 字典类型 ====================

        /// <summary>
        /// 分页查询字典类型
        /// 示例：GET /api/admin/system/dicts/types?pageIndex=1&amp;pageSize=10&amp;keyword=性别
        /// </summary>
        [HttpGet("types")]
        [PermissionAuthorize(Permissions.System.Dict.View)]
        [ProducesResponseType(typeof(List<DictTypeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTypePage([FromQuery] PageParameter pageParam, [FromQuery] DictTypeParameter searchParam)
        {
            var page = await _dictService.GetTypePageAsync(pageParam, searchParam);
            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 查询单个字典类型
        /// </summary>
        [HttpGet("types/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.View)]
        [ProducesResponseType(typeof(DictTypeDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTypeById([FromRoute] int id)
        {
            var dto = await _dictService.GetTypeByIdAsync(id);
            return Ok(dto);
        }

        /// <summary>
        /// 新增字典类型
        /// </summary>
        [HttpPost("types")]
        [PermissionAuthorize(Permissions.System.Dict.Add)]
        [ProducesResponseType(typeof(DictTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddType([FromBody] DictTypeReqDto reqDto)
        {
            var dto = await _dictService.AddTypeAsync(reqDto);
            return Ok(dto);
        }

        /// <summary>
        /// 更新字典类型
        /// </summary>
        [HttpPut("types/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Edit)]
        public async Task<IActionResult> UpdateType([FromRoute] int id, [FromBody] DictTypeReqDto reqDto)
        {
            await _dictService.UpdateTypeAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字典类型（可改 IsActive 启用/停用）
        /// </summary>
        [HttpPatch("types/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Edit)]
        public async Task<IActionResult> PatchType([FromRoute] int id, [FromBody] JsonPatchDocument<DictTypeReqDto> patchDocument)
        {
            var current = await _dictService.GetTypeByIdAsync(id);
            var patched = _mapper.Map<DictTypeReqDto>(current);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }
            await _dictService.UpdateTypeAsync(id, patched);
            return NoContent();
        }

        /// <summary>
        /// 删除字典类型（有数据时拒绝）
        /// </summary>
        [HttpDelete("types/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Delete)]
        public async Task<IActionResult> DeleteType([FromRoute] int id)
        {
            await _dictService.DeleteTypeAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除字典类型（一次事务：任一下有数据则整批拒绝）
        /// </summary>
        [HttpDelete("types")]
        [PermissionAuthorize(Permissions.System.Dict.Delete)]
        public async Task<IActionResult> DeleteTypes([FromQuery] string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var typeIds = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(static s => int.TryParse(s.Trim(), out var v) ? (int?)v : null)
                .Where(static v => v.HasValue)
                .Select(static v => v!.Value)
                .ToList();
            if (typeIds.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }

            await _dictService.DeleteTypeBatchAsync(typeIds);
            return NoContent();
        }

        // ==================== 字典数据 ====================

        /// <summary>
        /// 分页查询字典数据（按类型码过滤）
        /// 示例：GET /api/admin/system/dicts/data?typeCode=sys_user_sex&amp;pageIndex=1&amp;pageSize=20
        /// </summary>
        [HttpGet("data")]
        [PermissionAuthorize(Permissions.System.Dict.View)]
        [ProducesResponseType(typeof(List<DictDataDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDataPage([FromQuery] PageParameter pageParam, [FromQuery] DictDataParameter searchParam)
        {
            var page = await _dictService.GetDataPageAsync(pageParam, searchParam);
            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 查询单个字典数据
        /// </summary>
        [HttpGet("data/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.View)]
        [ProducesResponseType(typeof(DictDataDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDataById([FromRoute] int id)
        {
            var dto = await _dictService.GetDataByIdAsync(id);
            return Ok(dto);
        }

        /// <summary>
        /// 新增字典数据
        /// </summary>
        [HttpPost("data")]
        [PermissionAuthorize(Permissions.System.Dict.Add)]
        [ProducesResponseType(typeof(DictDataDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddData([FromBody] DictDataReqDto reqDto)
        {
            var dto = await _dictService.AddDataAsync(reqDto);
            return Ok(dto);
        }

        /// <summary>
        /// 更新字典数据
        /// </summary>
        [HttpPut("data/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Edit)]
        public async Task<IActionResult> UpdateData([FromRoute] int id, [FromBody] DictDataReqDto reqDto)
        {
            await _dictService.UpdateDataAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字典数据（可改 IsActive/IsDefault 等）
        /// </summary>
        [HttpPatch("data/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Edit)]
        public async Task<IActionResult> PatchData([FromRoute] int id, [FromBody] JsonPatchDocument<DictDataReqDto> patchDocument)
        {
            var current = await _dictService.GetDataByIdAsync(id);
            var patched = _mapper.Map<DictDataReqDto>(current);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }
            await _dictService.UpdateDataAsync(id, patched);
            return NoContent();
        }

        /// <summary>
        /// 删除字典数据
        /// </summary>
        [HttpDelete("data/{id}")]
        [PermissionAuthorize(Permissions.System.Dict.Delete)]
        public async Task<IActionResult> DeleteData([FromRoute] int id)
        {
            await _dictService.DeleteDataAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除字典数据（一次事务，all-or-nothing）
        /// </summary>
        [HttpDelete("data")]
        [PermissionAuthorize(Permissions.System.Dict.Delete)]
        public async Task<IActionResult> DeleteDataList([FromQuery] string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var dataIds = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(static s => int.TryParse(s.Trim(), out var v) ? (int?)v : null)
                .Where(static v => v.HasValue)
                .Select(static v => v!.Value)
                .ToList();
            if (dataIds.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }
            await _dictService.DeleteDataBatchAsync(dataIds);
            return NoContent();
        }
    }
}