using AutoMapper;
using API.Filters;
using Common.Emums;
using Common.Extensions;
using IServices.Learning;
using Model.Models.Learning;
using Model.ViewModels;
using Model.ViewModels.Learning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Common.Helpers;

namespace API.Controllers.Learning
{
    /// <summary>
    /// 课程分类管理
    /// </summary>
    [Route("admin/learning/category")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ApiExplorerSettings(GroupName = "learning")] // 指定该控制器属于'learning'分组
    public class CourseCategoryController(ICourseCategoryService categoryService, IMapper mapper) : ControllerBase
    {
        private readonly ICourseCategoryService _categoryService = categoryService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 获取树形目录列表
        /// 支持按父级（parentId）与启用状态（enable）可选过滤，均可为空；includeNone 为 true 时返回一个虚拟的“无父级分类”节点，供编辑父级选择使用。
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetTreeList([FromQuery] long? parentId, [FromQuery] bool? enable, [FromQuery] string? keyword, [FromQuery] bool includeNone = false)
        {
            var categories = await _categoryService.GetTreeListAsync(parentId, enable, keyword, writeAndRead: Common.Emums.WriteRoRead.Read, includeNone: includeNone);
            return Ok(categories);
        }

        /// <summary>
        /// 根据ID获取单个分类
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var category = await _categoryService.QueryAsync<CourseCategory>(c => c.Id == id)
                ?? throw new ResponseException($"分类[{id}]不存在或已删除");
            var result = _mapper.Map<CourseCategoryDto>(category);
            return Ok(result);
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CourseCategoryReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var category = _mapper.Map<CourseCategory>(reqDto);
            var newCategory = await _categoryService.AddAsync(category);

            //映射成DTO再返回，否则出错
            var result = _mapper.Map<CourseCategoryDto>(newCategory);
            return Ok(result);
        }

        /// <summary>
        /// 修改分类
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] CourseCategoryReqDto reqDto)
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
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<CourseCategoryReqDto> patchDocument)
        {
            var category = await _categoryService.QueryAsync<CourseCategory>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"分类[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<CourseCategoryReqDto>(category);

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
        /// 删除分类（级联删除）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _categoryService.DeleteCascadeAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除分类（级联删除）
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _categoryService.DeleteCascadeAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion

        #region 客户端接口

        /// <summary>
        /// 获取客户端树形目录列表（缓存）
        /// </summary>
        [HttpGet("/client/learning/category")]
        [AllowAnonymous]
        public async Task<IActionResult> ClientGetTreeList([FromQuery] long? parentId)
        {
            var cacheKey = $"{Request.Host}{Request.Path}{Request.QueryString}";
            var categories = await _categoryService.GetClientTreeListByCacheAsync(cacheKey, parentId);
            return Ok(categories);
        }

        #endregion
    }
}

