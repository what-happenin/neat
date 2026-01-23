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
using Microsoft.EntityFrameworkCore;
using Contracts.DataOrg;
using Core.Models;

namespace Web.Controllers.DataOrg
{
    /// <summary>
    /// 智能精炼 - 模板
    /// </summary>
    [Route("api/data-org/refine/templates")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "data-org")]
    public class TemplateController(ITemplateService templateService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly ITemplateService _templateService = templateService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 分页查询模板
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PaginationList<TemplateDto>>> GetPage([FromQuery] PageParameter pageParam, [FromQuery] TemplateParameter searchParam)
        {
            var result = await _templateService.GetPageAsync(pageParam, searchParam);
            return Ok(result);
        }

        /// <summary>
        /// 获取模板详情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TemplateDto>> Get([FromRoute] long id)
        {
            var entity = await _templateService.QueryAsync<RefineTemplate>(x => x.Id == id, i => i.Include(t => t.Group).Include(t => t.TemplateFile));
            if (entity == null) return NotFound();
            
            var result = _mapper.Map<TemplateDto>(entity);
            return Ok(result);
        }

        /// <summary>
        /// 根据分组获取模板列表
        /// </summary>
        [HttpGet("by-group")]
        public async Task<ActionResult<List<TemplateDto>>> ListByGroup([FromQuery] int? groupId)
        {
            var list = await _templateService.GetListByGroupAsync(groupId);
            return Ok(list);
        }

        /// <summary>
        /// 新增模板
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TemplateReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _templateService.AddAsync(reqDto);
            var result = _mapper.Map<TemplateDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 更新模板
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] TemplateReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _templateService.UpdateAsync(id, reqDto);
            if (!result)
            {
                return NotFound();
            }
            return Ok(result);
        }

        /// <summary>
        /// 删除模板
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var result = await _templateService.DeleteAsync(x => x.Id == id);
            if (!result)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}