using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using IServices.Testing;
using Model.Entities.Testing;
using Model.Dtos;
using Model.Dtos.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Common.Exceptions;
using Microsoft.AspNetCore.JsonPatch;
using Common.Helpers;
using Model.Dtos.Common;
using Common.Constants;

namespace API.Controllers.Testing
{
    /// <summary>
    /// 题目分类管理
    /// </summary>
    [Route("testing/question-category")]
    [Route("api/testing/question-categories")]
    [ApiController]
    
    [ApiExplorerSettings(GroupName = "testing")]
    public class QuestionCategoryController(IQuestionCategoryService categoryService, IMapper mapper) : ControllerBase
    {
        private readonly IQuestionCategoryService _categoryService = categoryService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 获取树形目录列表（用于后台管理表格）
        /// 支持关键字、启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        [HttpGet]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.View)]
        public async Task<IActionResult> GetTreeList([FromQuery] QuestionCategoryParameter query)
        {
            if (query == null) query = new QuestionCategoryParameter();
            var categories = await _categoryService.GetTreeListAsync(query, writeAndRead: WriteRoRead.Read);
            return Ok(categories);
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段，性能优化，支持关键字过滤和数量限制
        /// </summary>
        [HttpGet("options")]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.View)]
        public async Task<IActionResult> GetOptions([FromQuery] QuestionCategoryParameter query)
        {
            if (query == null) query = new QuestionCategoryParameter();
            var options = await _categoryService.GetOptionsAsync(query, writeAndRead: WriteRoRead.Read);
            return Ok(options);
        }

        /// <summary>
        /// 根据ID获取单个分类
        /// </summary>
        [HttpGet("{id}")]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.View)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var category = await _categoryService.QueryAsync<QuestionCategory>(c => c.Id == id)
                ?? throw new ResponseException($"分类[{id}]不存在或已删除");
            var result = _mapper.Map<QuestionCategoryDto>(category);
            return Ok(result);
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        [HttpPost]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.Add)]
        public async Task<IActionResult> Add([FromBody] QuestionCategoryReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newCategory = await _categoryService.AddAsync(reqDto);
            var result = _mapper.Map<QuestionCategoryDto>(newCategory);
            return Ok(result);
        }

        /// <summary>
        /// 修改分类
        /// </summary>
        [HttpPut("{id}")]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.Edit)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuestionCategoryReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _categoryService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<QuestionCategoryReqDto> patchDocument)
        {
            var category = await _categoryService.QueryAsync<QuestionCategory>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"分类[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<QuestionCategoryReqDto>(category);

            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, category);
            await _categoryService.UpdateAsync(category);

            return NoContent();
        }

        /// <summary>
        /// 删除分类（非级联）
        /// 规则：若存在子分类或已被题目关联，则不允许删除并给出提示
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _categoryService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除分类（非级联）
        /// 规则：若存在子分类或已被题目关联，则不允许删除并给出提示
        /// </summary>
        [HttpDelete]
        [AuthorizeFilter(Permissions.QuestionCategory, ActionType.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _categoryService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}

