using Contracts;
using Contracts.Modules.System;
using Core.Models;
using Domain.Dtos.System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 定时任务管理（周期任务配置 + 调度操作 + 执行历史/统计）API
    /// 权限：仅 SuperAdmin（沿用 Hangfire Dashboard 权限模型，不新增权限点）
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/system/tasks")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "SuperAdmin")]
    public class RecurringJobController : ControllerBase
    {
        private readonly IRecurringJobManagementService _service;

        public RecurringJobController(IRecurringJobManagementService service)
        {
            _service = service;
        }

        /// <summary>
        /// 周期任务列表（DB 配置 + Hangfire 调度状态聚合）
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<RecurringJobViewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTasks([FromQuery] RecurringJobQueryParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _service.GetPageAsync(pageParam, searchParam);
            WritePaginationHeader(page.TotalCount, page.PageIndex, page.PageSize, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 可注册任务目录（新增/复制选型）
        /// </summary>
        [HttpGet("catalog")]
        [ProducesResponseType(typeof(List<RecurringJobCatalogDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCatalog()
        {
            return Ok(await _service.GetCatalogAsync());
        }

        /// <summary>
        /// 执行历史分页（周期 + 一次性作业）
        /// </summary>
        [HttpGet("history")]
        [ProducesResponseType(typeof(List<RecurringJobHistoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHistory([FromQuery] RecurringJobHistoryQueryParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _service.GetHistoryPageAsync(pageParam, searchParam);
            WritePaginationHeader(page.TotalCount, page.PageIndex, page.PageSize, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 汇总统计（头部卡片）
        /// </summary>
        [HttpGet("stats")]
        [ProducesResponseType(typeof(RecurringJobStatsDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStats()
        {
            return Ok(await _service.GetStatsAsync());
        }

        /// <summary>
        /// 新增周期任务（仅已注册 JobId，落库 + 注册调度）
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(RecurringJobViewDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Add([FromBody] RecurringJobSaveDto dto)
        {
            return Ok(await _service.AddAsync(dto));
        }

        /// <summary>
        /// 编辑周期任务（落库 + 同步调度器）
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(RecurringJobViewDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] RecurringJobSaveDto dto)
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }

        /// <summary>
        /// 删除周期任务（删 DB 记录 + 移出调度器）
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// 立即执行周期任务
        /// </summary>
        [HttpPost("{id:int}/trigger")]
        public async Task<IActionResult> Trigger([FromRoute] int id)
        {
            await _service.TriggerAsync(id);
            return Ok();
        }

        /// <summary>
        /// 失败任务重试（BackgroundJob.Requeue）
        /// </summary>
        [HttpPost("history/{jobId}/requeue")]
        public async Task<IActionResult> Requeue([FromRoute] string jobId)
        {
            await _service.RequeueAsync(jobId);
            return Ok();
        }

        private void WritePaginationHeader(int total, int pageIndex, int pageSize, int totalPages)
        {
            var payload = new { totalCount = total, pageIndex, pageSize, totalPages };
            Response.Headers["X-Pagination"] = JsonConvert.SerializeObject(payload);
        }
    }
}