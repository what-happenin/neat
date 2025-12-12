using AutoMapper;
using API.Filters;
using Common.Emums;
using Common.Extensions;
using IServices.Learning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Model.Models;
using Model.Models.Learning.Enums;
using Model.ViewModels.Learning;
using Common.Helpers;
using Model.ViewModels;

namespace API.Controllers.Learning
{
    /// <summary>
    /// 课程管理
    /// </summary>
    [Route("admin/learning/course")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [ApiExplorerSettings(GroupName = "learning")] // 指定该控制器属于 'learning' 分组
    public class CourseController(ICourseService courseService, IMapper mapper) : ControllerBase
    {
        private readonly ICourseService _courseService = courseService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 课程下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] CourseParameter query)
        {
            // 兜底保护
            if (query == null) query = new CourseParameter();
            if (query.Limit <= 0) query.Limit = 20;
            if (query.Limit > 100) query.Limit = 100;

            var result = await _courseService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取课程列表（分页 + 对象化查询参数）
        /// 支持分类（CategoryId）、启用状态（IsActive）、课程状态（Status）、关键字（Keyword）；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] CourseParameter searchParam, [FromQuery] PageParamater pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<CourseDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _courseService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个课程
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var course = await _courseService.QueryAsync<Course>(c => c.Id == id)
                ?? throw new ResponseException($"课程[{id}]不存在或已删除");
            var result = _mapper.Map<CourseDto>(course);
            return Ok(result);
        }

        /// <summary>
        /// 新增课程
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CourseReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var entity = _mapper.Map<Course>(reqDto);
            // 若前端未传或为空，则由后端自动生成编码（只读展示）
            if (string.IsNullOrWhiteSpace(entity.Code))
            {
                entity.Code = UtilHelper.GenerateRandomCode("CRS", 18);
            }
            var newEntity = await _courseService.AddAsync(entity);
            var result = _mapper.Map<CourseDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改课程
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] CourseReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _courseService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<CourseReqDto> patchDocument)
        {
            var course = await _courseService.QueryAsync<Course>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"课程[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<CourseReqDto>(course);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(dtoToPatch, course);
            await _courseService.UpdateAsync(course);
            return NoContent();
        }

        /// <summary>
        /// 删除课程（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _courseService.DeleteAsync(c => c.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除课程
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            await _courseService.DeleteAsync(c => idList.Contains(c.Id));
            return NoContent();
        }

        #endregion
    }
}

