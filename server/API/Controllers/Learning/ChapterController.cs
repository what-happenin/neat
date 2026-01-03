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
using Model.Dtos.Common;
using Model.Dtos;
using Common.Helpers;

namespace API.Controllers.Learning
{
    /// <summary>
    /// 课程章节管理
    /// </summary>
    [Route("learning/chapter")]
    [Route("api/learning/chapters")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "learning")] // 指定该控制器属于 'learning' 分组
    public class ChapterController(IChapterService chapterService, IMapper mapper) : ControllerBase
    {
        private readonly IChapterService _chapterService = chapterService;
        private readonly IMapper _mapper = mapper;

        #region 管理员接口

        /// <summary>
        /// 获取树形章节列表（用于后台管理表格）
        /// 支持关键字、启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetTreeList([FromQuery] ChapterParameter query)
        {
            if (query == null) query = new ChapterParameter();
            var chapters = await _chapterService.GetTreeListAsync(query, writeAndRead: WriteRoRead.Read);
            return Ok(chapters);
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段，性能优化，支持关键字过滤和数量限制
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> GetOptions([FromQuery] ChapterParameter query)
        {
            if (query == null) query = new ChapterParameter();
            var options = await _chapterService.GetOptionsAsync(query, writeAndRead: WriteRoRead.Read);
            return Ok(options);
        }

        /// <summary>
        /// 根据ID获取单个章节
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var chapter = await _chapterService.QueryAsync<Chapter>(c => c.Id == id)
                ?? throw new ResponseException($"章节[{id}]不存在或已删除");
            var result = _mapper.Map<ChapterDto>(chapter);
            return Ok(result);
        }

        /// <summary>
        /// 添加章节（业务初始化在 Service 内完成）
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ChapterReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var entity = _mapper.Map<Chapter>(reqDto);
            var newEntity = await _chapterService.AddAsync(entity);
            var result = _mapper.Map<ChapterDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改章节
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] ChapterReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _chapterService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<ChapterReqDto> patchDocument)
        {
            var chapter = await _chapterService.QueryAsync<Chapter>(c => c.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"章节[{id}]不存在或已删除");

            var dtoToPatch = _mapper.Map<ChapterReqDto>(chapter);
            patchDocument.ApplyTo(dtoToPatch, ModelState);

            if (!TryValidateModel(dtoToPatch))
            {
                return ValidationProblem(ModelState);
            }

            await _chapterService.UpdateAsync(id, dtoToPatch);
            return NoContent();
        }

        /// <summary>
        /// 删除章节（非级联）
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var result = await _chapterService.DeleteAsync(c => c.Id == id);
            if (!result)
            {
                throw new ResponseException($"章节[{id}]不存在或已删除");
            }
            return NoContent();
        }

        /// <summary>
        /// 批量删除章节（非级联）
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            var idList = ids.ToIEnumerable<long>() ?? throw new ResponseException("参数不符合规范");
            var result = await _chapterService.DeleteAsync(c => idList.Contains(c.Id));
            if (!result)
            {
                throw new ResponseException("删除失败，请检查章节是否存在");
            }
            return NoContent();
        }

        #endregion
    }
}
