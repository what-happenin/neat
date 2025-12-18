using IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Models.System;
using Model.Models.System.Enums;
using Newtonsoft.Json;

namespace API.Controllers.System
{
    /// <summary>
    /// 系统任务管理（Job 管理）API
    /// 提供：列表/详情/明细分页/明细修正
    /// </summary>
    [ApiController]
    [Route("system/jobs")]
    [ApiExplorerSettings(GroupName = "system")]
    [Authorize] // 如需限制仅 SuperAdmin，可改为 [Authorize(Roles = "SuperAdmin")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        /// <summary>
        /// 分页查询任务列表
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetJobs([FromQuery] string? category, [FromQuery] string? keyword,
            [FromQuery] JobStatus? status, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? orderBy = null)
        {
            var (items, total) = await _jobService.QueryJobsAsync(category, keyword, status, pageIndex, pageSize, orderBy);
            WritePaginationHeader(total, pageIndex, pageSize);
            return Ok(items);
        }

        /// <summary>
        /// 任务详情（不含明细）
        /// </summary>
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Job>> GetJob([FromRoute] long id)
        {
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();
            return Ok(job);
        }

        /// <summary>
        /// 任务明细分页
        /// </summary>
        [HttpGet("{id:long}/items")]
        public async Task<IActionResult> GetJobItems([FromRoute] long id, [FromQuery] JobItemStatus? status,
            [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] string? orderBy = null)
        {
            var (items, total) = await _jobService.QueryJobItemsAsync(id, status, pageIndex, pageSize, orderBy);
            WritePaginationHeader(total, pageIndex, pageSize);
            return Ok(items);
        }

        public class UpdateJobItemPartialDto
        {
            public string? ResultJson { get; set; }
            public string? IssuesJson { get; set; }
        }

        /// <summary>
        /// 人工修正任务明细（仅修改 ResultJson/IssuesJson）
        /// </summary>
        [HttpPatch("items/{itemId:long}")]
        public async Task<IActionResult> PatchJobItem([FromRoute] long itemId, [FromBody] UpdateJobItemPartialDto dto)
        {
            await _jobService.UpdateJobItemPartialAsync(itemId, dto.ResultJson, dto.IssuesJson);
            return NoContent();
        }

        private void WritePaginationHeader(int total, int pageIndex, int pageSize)
        {
            var payload = new { totalCount = total, pageIndex, pageSize };
            Response.Headers["X-Pagination"] = JsonConvert.SerializeObject(payload);
        }
    }
}