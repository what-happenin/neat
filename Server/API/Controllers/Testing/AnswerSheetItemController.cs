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
    /// 答卷明细管理
    /// </summary>
    [Route("testing/answer-sheet-item")]
    [Route("api/testing/answer-sheet-items")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class AnswerSheetItemController(IAnswerSheetItemService answerSheetItemService, IMapper mapper) : ControllerBase
    {
        private readonly IAnswerSheetItemService _answerSheetItemService = answerSheetItemService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 答卷明细下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] AnswerSheetItemParameter query)
        {
            // 兜底保护
            if (query == null) query = new AnswerSheetItemParameter();

            var result = await _answerSheetItemService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取答卷明细列表（分页 + 对象化查询参数）
        /// 支持答卷ID（AnswerSheetId）、试卷ID（TestPaperId）、题目ID（QuestionId）、是否正确（IsCorrect）、评分状态（ScoreStatus）；排序（OrderBy 如：-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] AnswerSheetItemParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<AnswerSheetItemDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _answerSheetItemService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个答卷明细
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var answerSheetItem = await _answerSheetItemService.QueryAsync<AnswerSheetItem>(c => c.Id == id)
                ?? throw new ResponseException($"答卷明细[{id}]不存在或已删除");
            var result = _mapper.Map<AnswerSheetItemDto>(answerSheetItem);
            return Ok(result);
        }

        /// <summary>
        /// 新增答卷明细
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AnswerSheetItemReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _answerSheetItemService.AddAsync(reqDto);
            var result = _mapper.Map<AnswerSheetItemDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改答卷明细
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] AnswerSheetItemReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _answerSheetItemService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<AnswerSheetItemReqDto> patchDocument)
        {
            var answerSheetItem = await _answerSheetItemService.QueryAsync<AnswerSheetItem>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"答卷明细[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<AnswerSheetItemReqDto>(answerSheetItem);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, answerSheetItem);
            await _answerSheetItemService.UpdateAsync(answerSheetItem);
            return NoContent();
        }

        /// <summary>
        /// 删除答卷明细（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _answerSheetItemService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除答卷明细
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _answerSheetItemService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}


