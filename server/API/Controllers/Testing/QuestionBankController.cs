using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using IServices.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Common.Exceptions;
using Model.Entities;
using Model.Entities.Testing;
using Model.Dtos.Testing;
using Common.Helpers;
using Model.Dtos;
using Server.Common.Infrastructure.Localization.Abstractions;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 题库管理
    /// </summary>
    [Route("testing/question-bank")]
    [Route("api/testing/question-banks")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class QuestionBankController(IQuestionBankService questionBankService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IQuestionBankService _questionBankService = questionBankService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        #region 管理员接口

        /// <summary>
        /// 课程下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] QuestionBankParameter query)
        {
            // 兜底保护
            if (query == null) query = new QuestionBankParameter();

            var result = await _questionBankService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取题库列表（分页 + 对象化查询参数）
        /// 支持课程（CourseId）、启用状态（IsActive）、关键字（Keyword）；可自定义排序（OrderBy 如："SortOrder,-Id"）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QuestionBankParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 参数校验（排序字段）
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<QuestionBankDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var page = await _questionBankService.GetPageAsync(pageParam, searchParam);

            // x-pagination 响应头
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
        /// 根据ID获取单个题库
        /// </summary>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var qb = await _questionBankService.QueryAsync<QuestionBank>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));
            var result = _mapper.Map<QuestionBankDto>(qb);
            return Ok(result);
        }

        /// <summary>
        /// 新增题库
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] QuestionBankReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _questionBankService.AddAsync(reqDto);
            var result = _mapper.Map<QuestionBankDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改题库
        /// </summary>
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuestionBankReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _questionBankService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id:long}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<QuestionBankReqDto> patchDocument)
        {
            var qb = await _questionBankService.QueryAsync<QuestionBank>(q => q.Id == id, null, WriteRoRead.Write)
                     ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));

            var dtoToPatch = _mapper.Map<QuestionBankReqDto>(qb);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, qb);
            await _questionBankService.UpdateAsync(qb);
            return NoContent();
        }

        /// <summary>
        /// 删除题库（支持单个）
        /// 说明：物理删除（硬删），直接从数据库移除记录
        /// </summary>
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _questionBankService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除题库
        /// 说明：物理删除（硬删）
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _questionBankService.DeleteAsync(q => idList.Contains(q.Id));
            return NoContent();
        }

        #endregion
    }
}

