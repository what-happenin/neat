using AutoMapper;
using API.Filters;
using Common.Emums;
using Common.Extensions;
using IServices.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Model.Models;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Testing;
using Common.Helpers;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 题目管理
    /// </summary>
    [Route("admin/testing/question")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ApiExplorerSettings(GroupName = "testing")] // 指定该控制器属于 'testing' 分组
    public class QuestionController(IQuestionService questionService, IMapper mapper) : ControllerBase
    {
        private readonly IQuestionService _questionService = questionService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] QuestionParameter query)
        {
            if (query == null) query = new QuestionParameter();
            if (query.Limit <= 0) query.Limit = 20;
            if (query.Limit > 100) query.Limit = 100;

            var result = await _questionService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取题目列表（分页 + 对象化查询参数）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QuestionParameter searchParam, [FromQuery] PageParamater pageParam)
        {
            // 校验排序字段（如：SortOrder,-Id）
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<QuestionDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _questionService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个题目
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var entity = await _questionService.QueryAsync<Question>(x => x.Id == id)
                ?? throw new ResponseException($"题目[{id}]不存在或已删除");
            var result = _mapper.Map<QuestionDto>(entity);
            return Ok(result);
        }

        /// <summary>
        /// 新增题目
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] QuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var entity = _mapper.Map<Question>(reqDto);
            var newEntity = await _questionService.AddAsync(entity);
            var result = _mapper.Map<QuestionDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改题目
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuestionReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _questionService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<QuestionReqDto> patchDocument)
        {
            var entity = await _questionService.QueryAsync<Question>(x => x.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"题目[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<QuestionReqDto>(entity);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, entity);
            await _questionService.UpdateAsync(entity);
            return NoContent();
        }

        /// <summary>
        /// 删除题目（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _questionService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除题目
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _questionService.DeleteAsync(x => idList.Contains(x.Id));
            return NoContent();
        }

        #endregion
    }
}

