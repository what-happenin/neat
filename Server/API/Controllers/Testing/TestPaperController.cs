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
    /// 试卷管理
    /// </summary>
    [Route("testing/paper")]
    [Route("api/testing/test-papers")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class TestPaperController(ITestPaperService testPaperService, IMapper mapper) : ControllerBase
    {
        private readonly ITestPaperService _testPaperService = testPaperService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 试卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] TestPaperParameter query)
        {
            // 兜底保护
            if (query == null) query = new TestPaperParameter();

            var result = await _testPaperService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取试卷列表（分页 + 对象化查询参数）
        /// 支持试卷类型（Type）、试卷状态（Status）、启用状态（IsActive）、关键字（Keyword）；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] TestPaperParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<TestPaperDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _testPaperService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个试卷
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var testPaper = await _testPaperService.QueryAsync<TestPaper>(c => c.Id == id)
                ?? throw new ResponseException($"试卷[{id}]不存在或已删除");
            var result = _mapper.Map<TestPaperDto>(testPaper);
            return Ok(result);
        }

        /// <summary>
        /// 新增试卷
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TestPaperReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _testPaperService.AddAsync(reqDto);
            var result = _mapper.Map<TestPaperDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改试卷
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] TestPaperReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _testPaperService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<TestPaperReqDto> patchDocument)
        {
            var testPaper = await _testPaperService.QueryAsync<TestPaper>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"试卷[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<TestPaperReqDto>(testPaper);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, testPaper);
            await _testPaperService.UpdateAsync(testPaper);
            return NoContent();
        }

        /// <summary>
        /// 删除试卷（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _testPaperService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除试卷
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _testPaperService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}


