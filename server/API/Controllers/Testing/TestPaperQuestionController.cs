using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using IServices.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Common.Exceptions;
using Model.Entities.Testing;
using Model.Dtos;
using Model.Dtos.Testing;
using Common.Helpers;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 试卷题目管理
    /// </summary>
    [Route("testing/paper-question")]
    [Route("api/testing/test-paper-questions")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class TestPaperQuestionController(ITestPaperQuestionService testPaperQuestionService, IMapper mapper) : ControllerBase
    {
        private readonly ITestPaperQuestionService _testPaperQuestionService = testPaperQuestionService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 试卷题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] TestPaperQuestionParameter query)
        {
            // 兜底保护
            if (query == null) query = new TestPaperQuestionParameter();

            var result = await _testPaperQuestionService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取试卷题目列表（分页 + 对象化查询参数）
        /// 支持试卷ID（TestPaperId）、题目ID（QuestionId）、启用状态（IsActive）、题目来源类型（SourceType）；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] TestPaperQuestionParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<TestPaperQuestionDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _testPaperQuestionService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个试卷题目
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var testPaperQuestion = await _testPaperQuestionService.QueryAsync<TestPaperQuestion>(c => c.Id == id)
                ?? throw new ResponseException($"试卷题目[{id}]不存在或已删除");
            var result = _mapper.Map<TestPaperQuestionDto>(testPaperQuestion);
            return Ok(result);
        }

        /// <summary>
        /// 新增试卷题目
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TestPaperQuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _testPaperQuestionService.AddAsync(reqDto);
            var result = _mapper.Map<TestPaperQuestionDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改试卷题目
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] TestPaperQuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _testPaperQuestionService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<TestPaperQuestionReqDto> patchDocument)
        {
            var testPaperQuestion = await _testPaperQuestionService.QueryAsync<TestPaperQuestion>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"试卷题目[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<TestPaperQuestionReqDto>(testPaperQuestion);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, testPaperQuestion);
            await _testPaperQuestionService.UpdateAsync(testPaperQuestion);
            return NoContent();
        }

        /// <summary>
        /// 删除试卷题目（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _testPaperQuestionService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除试卷题目
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _testPaperQuestionService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}


