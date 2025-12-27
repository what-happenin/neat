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
    /// 章节内容管理
    /// </summary>
    [Route("learning/content")]
    [Route("api/learning/contents")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "learning")] // 指定该控制器属于 'learning' 分组
    public class ContentController(IContentService contentService, IMapper mapper) : ControllerBase
    {
        private readonly IContentService _contentService = contentService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 内容下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        /// <param name="query">查询参数（支持按章节ID、内容类型、启用状态筛选）</param>
        /// <returns>选项列表</returns>
        [HttpGet("options")]
        public async Task<IActionResult> Options([FromQuery] ContentParameter query)
        {
            // 兜底保护
            if (query == null) query = new ContentParameter();

            var result = await _contentService.GetOptionsAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// 获取内容列表（分页 + 对象化查询参数）
        /// 支持按章节ID、内容类型、难度级别、启用状态等条件筛选；排序（OrderBy 如：SortOrder,-Id）
        /// </summary>
        /// <param name="searchParam">搜索参数</param>
        /// <param name="pageParam">分页参数</param>
        /// <returns>分页内容列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] ContentParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 校验排序字段
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<ContentDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }

            var page = await _contentService.GetPageAsync(pageParam, searchParam);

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
        /// 根据ID获取单个内容
        /// </summary>
        /// <param name="id">内容ID</param>
        /// <returns>内容详情</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var content = await _contentService.QueryAsync<Content>(c => c.Id == id)
                ?? throw new ResponseException($"内容[{id}]不存在或已删除");
            
            var result = _mapper.Map<ContentDto>(content);
            // 补充所属章节名称
            result.ChapterName = await _contentService.GetChapterNameAsync(id);
            
            return Ok(result);
        }

        /// <summary>
        /// 新增内容
        /// </summary>
        /// <param name="reqDto">内容请求 DTO</param>
        /// <returns>新增的内容信息</returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ContentReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _contentService.AddAsync(reqDto);
            var result = _mapper.Map<ContentDto>(newEntity);
            // 补充所属章节名称
            result.ChapterName = await _contentService.GetChapterNameAsync(result.Id);
            
            return Ok(result);
        }

        /// <summary>
        /// 修改内容
        /// </summary>
        /// <param name="id">内容ID</param>
        /// <param name="reqDto">内容请求 DTO</param>
        /// <returns>无内容返回</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] ContentReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _contentService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// 支持部分字段更新，如只更新标题、描述等
        /// </summary>
        /// <param name="id">内容ID</param>
        /// <param name="patchDocument">JSON Patch 文档</param>
        /// <returns>无内容返回</returns>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<ContentReqDto> patchDocument)
        {
            var content = await _contentService.QueryAsync<Content>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"内容[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<ContentReqDto>(content);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            // 交由服务层统一处理
            await _contentService.UpdateAsync(id, dtoToPatch);
            return NoContent();
        }

        /// <summary>
        /// 删除内容（支持单个）
        /// </summary>
        /// <param name="id">内容ID</param>
        /// <returns>无内容返回</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var result = await _contentService.DeleteAsync(c => c.Id == id);
            if (!result)
            {
                throw new ResponseException($"内容[{id}]不存在或已删除");
            }
            return NoContent();
        }

        /// <summary>
        /// 批量删除内容
        /// </summary>
        /// <param name="ids">内容ID集合（逗号分隔）</param>
        /// <returns>无内容返回</returns>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            var result = await _contentService.DeleteAsync(c => idList.Contains(c.Id));
            if (!result)
            {
                throw new ResponseException("删除失败，请检查内容是否存在");
            }
            return NoContent();
        }

        #endregion
    }
}

