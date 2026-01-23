using AutoMapper;
using Web.Filters;
using Core.Enums;
using Core.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core.Exceptions;
using Domain.Entities.DataOrg;
using Domain.Dtos.DataOrg.SmartRefine;
using Core.Helpers;
using Domain.Dtos;
using Server.Core.Infrastructure.Localization.Abstractions;
using Domain.Abstractions.Dtos;
using Contracts.DataOrg;
using Core.Models;

namespace Web.Controllers.DataOrg.SmartRefine
{
    /// <summary>
    /// 智能精炼 - 模板分组
    /// </summary>
    [Route("api/data-org/refine/template-groups")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "data-org")]
    public class TemplateGroupController(ITemplateGroupService templateGroupService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly ITemplateGroupService _templateGroupService = templateGroupService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 分页查询分组
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PaginationList<TemplateGroupDto>>> GetPage([FromQuery] PageParameter pageParam, [FromQuery] TemplateGroupParameter searchParam)
        {
            var result = await _templateGroupService.GetPageAsync(pageParam, searchParam);
            return Ok(result);
        }

        /// <summary>
        /// 获取所有分组（列表）
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<TemplateGroupDto>>> GetList([FromQuery] bool? isActive, [FromQuery] string? keyword)
        {
            var result = await _templateGroupService.GetListAsync(isActive, keyword);
            return Ok(result);
        }

        /// <summary>
        /// 新增分组
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TemplateGroupReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _templateGroupService.AddAsync(reqDto);
            var result = _mapper.Map<TemplateGroupDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 更新分组
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] TemplateGroupReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _templateGroupService.UpdateAsync(id, reqDto);
            if (!result)
            {
                return NotFound();
            }
            return Ok(result);
        }

        /// <summary>
        /// 删除分组
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var result = await _templateGroupService.DeleteAsync(x => x.Id == id);
            if (!result)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}