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
    /// 测验管理
    /// </summary>
    [Route("testing/quiz")]
    [Route("api/testing/quizzes")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class QuizController(IQuizService quizService, IMapper mapper) : ControllerBase
    {
        private readonly IQuizService _quizService = quizService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 测验下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] QuizParameter query)
        {
            // 兜底保护
            if (query == null) query = new QuizParameter();

            var result = await _quizService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取测验列表（分页 + 对象化查询参数）
        /// 支持测验类型（Type）、测验状态（Status）、启用状态（IsActive）、课程ID（CourseId）、关键字（Keyword）；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QuizParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<QuizDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _quizService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个测验
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var quiz = await _quizService.QueryAsync<Quiz>(c => c.Id == id)
                ?? throw new ResponseException($"测验[{id}]不存在或已删除");
            var result = _mapper.Map<QuizDto>(quiz);
            return Ok(result);
        }

        /// <summary>
        /// 新增测验
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] QuizReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _quizService.AddAsync(reqDto);
            var result = _mapper.Map<QuizDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改测验
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuizReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _quizService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<QuizReqDto> patchDocument)
        {
            var quiz = await _quizService.QueryAsync<Quiz>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"测验[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<QuizReqDto>(quiz);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, quiz);
            await _quizService.UpdateAsync(quiz);
            return NoContent();
        }

        /// <summary>
        /// 删除测验（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _quizService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除测验
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _quizService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}


