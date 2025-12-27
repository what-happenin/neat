using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using IServices.Learning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Common.Exceptions;
using Model.Entities.Learning;
using Model.Dtos.Learning;
using Common.Helpers;
using Model.Dtos;

namespace API.Controllers.Learning
{
    /// <summary>
    /// 课程资源管理
    /// </summary>
    [Route("learning/resource")]
    [Route("api/learning/resources")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "learning")] // 指定该控制器属于 'learning' 分组
    public class ResourceController(IResourceService resourceService, IMapper mapper) : ControllerBase
    {
        private readonly IResourceService _resourceService = resourceService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 资源下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] ResourceParameter query)
        {
            // 兜底保护
            if (query == null) query = new ResourceParameter();

            var result = await _resourceService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取资源列表（分页 + 对象化查询参数）
        /// 支持资源类型（ResourceType）、关键字（Keyword）；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] ResourceParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<ResourceDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _resourceService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个资源
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var resource = await _resourceService.QueryAsync<Resource>(r => r.Id == id)
                ?? throw new ResponseException($"资源[{id}]不存在或已删除");
            var result = _mapper.Map<ResourceDto>(resource);
            // 补充已关联课程ID
            result.CourseIds = await _resourceService.GetCourseIdsAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增资源
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ResourceReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _resourceService.AddAsync(reqDto);
            var result = _mapper.Map<ResourceDto>(newEntity);
            // 返回新建的 CourseIds（服务已维护映射，这里同步返回）
            result.CourseIds = await _resourceService.GetCourseIdsAsync(result.Id);
            return Ok(result);
        }

        /// <summary>
        /// 修改资源
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] ResourceReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _resourceService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<ResourceReqDto> patchDocument)
        {
            var resource = await _resourceService.QueryAsync<Resource>(r => r.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"资源[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<ResourceReqDto>(resource);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            // 交由服务层统一处理（包含课程关联同步）
            await _resourceService.UpdateAsync(id, dtoToPatch);
            return NoContent();
        }

        /// <summary>
        /// 删除资源（支持单个）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var result = await _resourceService.DeleteAsync(r => r.Id == id);
            if (!result)
            {
                throw new ResponseException($"资源[{id}]不存在或已删除");
            }
            return NoContent();
        }

        /// <summary>
        /// 批量删除资源
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            var result = await _resourceService.DeleteAsync(r => idList.Contains(r.Id));
            if (!result)
            {
                throw new ResponseException("删除失败，请检查资源是否存在");
            }
            return NoContent();
        }

        #endregion
    }
}

