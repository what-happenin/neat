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
    /// 答卷管理
    /// </summary>
    [Route("testing/answer-sheet")]
    [Route("api/testing/answer-sheets")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class AnswerSheetController(IAnswerSheetService answerSheetService, IMapper mapper) : ControllerBase
    {
        private readonly IAnswerSheetService _answerSheetService = answerSheetService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 答卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] AnswerSheetParameter query)
        {
            // 兜底保护
            if (query == null) query = new AnswerSheetParameter();

            var result = await _answerSheetService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取答卷列表（分页 + 对象化查询参数）
        /// 支持试卷ID（TestPaperId）、测验ID（QuizId）、会员ID（MemberId）、是否已交卷（IsSubmitted）、答卷状态（Status）；排序（OrderBy 如：-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] AnswerSheetParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<AnswerSheetDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _answerSheetService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个答卷
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var answerSheet = await _answerSheetService.QueryAsync<AnswerSheet>(c => c.Id == id)
                ?? throw new ResponseException($"答卷[{id}]不存在或已删除");
            var result = _mapper.Map<AnswerSheetDto>(answerSheet);
            return Ok(result);
        }

        /// <summary>
        /// 新增答卷
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AnswerSheetReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _answerSheetService.AddAsync(reqDto);
            var result = _mapper.Map<AnswerSheetDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改答卷
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] AnswerSheetReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _answerSheetService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<AnswerSheetReqDto> patchDocument)
        {
            var answerSheet = await _answerSheetService.QueryAsync<AnswerSheet>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"答卷[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<AnswerSheetReqDto>(answerSheet);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, answerSheet);
            await _answerSheetService.UpdateAsync(answerSheet);
            return NoContent();
        }

        /// <summary>
        /// 删除答卷（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _answerSheetService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除答卷
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _answerSheetService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}


