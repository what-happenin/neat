using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using IServices.System;
using Microsoft.AspNetCore.Mvc;
using Common.Exceptions;
using Model.Entities.System;
using Model.Dtos.System;
using Common.Helpers;
using Model.Dtos;
using Server.Common.Infrastructure.Localization.Abstractions;

namespace API.Controllers.System
{
    /// <summary>
    /// 三方应用配置管理
    /// </summary>
    [Route("system/sys-app")]
    [Route("api/system/sys-apps")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class SysAppController(ISysAppService sysAppService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly ISysAppService _sysAppService = sysAppService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        #region 管理员接口

        /// <summary>
        /// 应用下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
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
        public async Task<IActionResult> GetList([FromQuery] SysAppParameter searchParam, [FromQuery] PageParameter pageParam)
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
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var app = await _sysAppService.QueryAsync<SysApp>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.SysApp.NotFound", id));
            var result = _mapper.Map<SysAppDto>(app);
            return Ok(result);
        }

        /// <summary>
        /// 新增应用
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SysAppReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _sysAppService.AddAsync(reqDto);
            var result = _mapper.Map<SysAppDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改应用
        /// </summary>
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] SysAppReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _sysAppService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id:long}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<SysAppReqDto> patchDocument)
        {
            await _sysAppService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除应用（支持单个）
        /// 说明：物理删除（硬删），直接从数据库移除记录
        /// </summary>
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _sysAppService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除应用
        /// 说明：物理删除（硬删）
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _sysAppService.DeleteAsync(q => idList.Contains(q.Id));
            return NoContent();
        }

        #endregion
    }
}

