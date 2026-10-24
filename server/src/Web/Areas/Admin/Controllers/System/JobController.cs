using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Core.Constants;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 系统任务管理（Job 管理）API
    /// 提供：列表/详情/明细分页/明细修正
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/system/jobs")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize] // 如需限制仅 SuperAdmin，可改为 [Authorize(Roles = "SuperAdmin")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        /// <summary>
        /// 分页查询任务列表（对象化查询参数）
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Job.View)]
        public async Task<IActionResult> GetJobs([FromQuery] JobParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _jobService.QueryJobsAsync(pageParam, searchParam);
            WritePaginationHeader(page.TotalCount, pageParam.PageIndex, pageParam.PageSize, page.TotalPages);
            return Ok(page.Items);
        }

        /// <summary>
        /// 任务详情（不含明细）
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.System.Job.View)]
        public async Task<ActionResult<Job>> GetJob([FromRoute] long id)
        {
            var job = await _jobService.GetAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            return Ok(job);
        }

        /// <summary>
        /// 任务明细分页
        /// </summary>
        [HttpGet("{id:long}/items")]
        [PermissionAuthorize(Permissions.System.Job.View)]
        public async Task<IActionResult> GetJobItems([FromRoute] long id, [FromQuery] JobItemParameter searchParam,
            [FromQuery] PageParameter pageParam)
        {
            var page = await _jobService.QueryJobItemsAsync(id, pageParam, searchParam);
            WritePaginationHeader(page.TotalCount, pageParam.PageIndex, pageParam.PageSize, page.TotalPages);
            return Ok(page.Items);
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
        [PermissionAuthorize(Permissions.System.Job.Edit)]
        public async Task<IActionResult> PatchJobItem([FromRoute] long itemId, [FromBody] UpdateJobItemPartialDto dto)
        {
            await _jobService.UpdateJobItemPartialAsync(itemId, dto.ResultJson, dto.IssuesJson);
            return NoContent();
        }

        private void WritePaginationHeader(int total, int pageIndex, int pageSize, int totalPages)
        {
            var payload = new { totalCount = total, pageIndex, pageSize, totalPages };
            Response.Headers["X-Pagination"] = JsonConvert.SerializeObject(payload);
        }
    }
}

