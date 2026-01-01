using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IServices;
using Model.Dtos.DataOrg;
using Newtonsoft.Json;
using Hangfire;
using Services.BackgroundJobs.Jobs.DataOrg;
using Model.Abstractions.Dtos;
using Model.Dtos.System;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Models;

namespace API.Controllers.DataOrg
{
    /// <summary>
    /// 智能整理 (Smart Refine) 接口
    /// </summary>
    [ApiController]
    [Route("api/data-org/refine")]
    [ApiExplorerSettings(GroupName = "data-org")]
    //[Authorize]
    public class SmartRefineController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IUserService _userService;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly DataExporterFactory _dataExporterFactory;

        public SmartRefineController(
            IJobService jobService,
            IUserService userService,
            IBackgroundJobClient backgroundJobClient,
            DataExporterFactory dataExporterFactory)
        {
            _jobService = jobService;
            _userService = userService;
            _backgroundJobClient = backgroundJobClient;
            _dataExporterFactory = dataExporterFactory;
        }

        /// <summary>
        /// 创建精炼任务
        /// </summary>
        [HttpPost("tasks")]
        public async Task<IActionResult> CreateTask([FromBody] SmartRefineJobMeta meta)
        {
            // 1. 创建任务 (挂起状态)
            var userId = _userService.GetUserId();
            // 初始总数为0，将在处理过程中更新
            var job = await _jobService.CreateJobAsync("DataOrg.SmartRefine", userId, 0, JsonConvert.SerializeObject(meta));

            return Ok(new { JobId = job.Id });
        }

        /// <summary>
        /// 启动精炼任务
        /// </summary>
        [HttpPost("tasks/{id}/start")]
        public async Task<IActionResult> StartTask([FromRoute] long id)
        {
            // 验证是否存在
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();

            // 加入队列
            _backgroundJobClient.Enqueue<SmartRefineJob>(x => x.ExecuteAsync(id));

            return Ok(new { Message = "Task started" });
        }

        /// <summary>
        /// 获取任务结果预览 (支持分页与筛选)
        /// </summary>
        [HttpGet("tasks/{id}/result")]
        public async Task<IActionResult> GetResult(
            [FromRoute] long id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] int status = -1) // -1=全部, 2=成功, 3=失败
        {
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();

            var pageParam = new PageParameter { PageIndex = page, PageSize = pageSize };
            var searchParam = new JobItemParameter { Status = status, OrderBy = "Id" };

            var pagedItems = await _jobService.QueryJobItemsAsync(id, pageParam, searchParam);
            
            var result = new
            {
                job.Total, 
                Success = job.Succeeded, // 使用任务统计作为全局计数
                Failed = job.Failed,
                Status = job.Status.ToString(),
                job.Progress,
                PagedTotal = pagedItems.TotalCount, // 匹配过滤条件的总数
                Columns = new List<object>(), 
                Rows = new List<object>()
            };

            var rows = new List<Dictionary<string, object>>();
            var columns = new List<Dictionary<string, string>>();
            bool columnsInferred = false;

            // Include "Issues" in rows if status is Failed or All
            bool includeIssues = status == -1 || status == (int)Model.Enums.System.JobItemStatus.Failed;

            foreach (var item in pagedItems.Items)
            {
                Dictionary<string, object>? rowData = null;

                if (item.Status == Model.Enums.System.JobItemStatus.Succeeded && !string.IsNullOrEmpty(item.ResultJson))
                {
                    try 
                    {
                        rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                    }
                    catch { /* Ignore parse error */ }
                }
                else if (item.Status == Model.Enums.System.JobItemStatus.Failed)
                {
                    // For failed items, try to show original payload + error
                    try
                    {
                        // Payload might be the original row JSON
                        if (!string.IsNullOrEmpty(item.PayloadJson))
                        {
                            rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.PayloadJson);
                        }
                    }
                    catch { }

                    if (rowData == null) rowData = new Dictionary<string, object>();
                    
                    // Append issues
                    if (!string.IsNullOrEmpty(item.IssuesJson))
                    {
                        rowData["_Error"] = item.IssuesJson; // Special column for error
                    }
                }

                if (rowData != null)
                {
                    // Add Status column for clarity if viewing mixed
                    rowData["_Status"] = item.Status.ToString();
                    rows.Add(rowData);

                    if (!columnsInferred && rowData.Keys.Count > 0)
                    {
                        foreach (var key in rowData.Keys)
                        {
                            if (key == "_Error" || key == "_Status") continue; // Skip system columns in auto-inference if preferred, or include them

                            columns.Add(new Dictionary<string, string> 
                            { 
                                { "prop", key }, 
                                { "label", key } 
                            });
                        }
                        
                        // Add system columns at the end
                        columns.Add(new Dictionary<string, string> { { "prop", "_Status" }, { "label", "状态" } });
                        if (includeIssues)
                        {
                            columns.Add(new Dictionary<string, string> { { "prop", "_Error" }, { "label", "错误信息" } });
                        }

                        columnsInferred = true;
                    }
                }
            }

            return Ok(new 
            {
                result.Total,
                result.Success,
                result.Failed,
                result.PagedTotal,
                Columns = columns,
                Rows = rows
            });
        }

        /// <summary>
        /// 导出任务结果
        /// </summary>
        [HttpGet("tasks/{id}/download")]
        public async Task<IActionResult> DownloadResult([FromRoute] long id)
        {
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();

            // Fetch all succeeded items
            var searchParam = new JobItemParameter { Status = (int)Model.Enums.System.JobItemStatus.Succeeded };
            // Use a large page size or separate method to get all. 
            // QueryJobItemsAsync is paginated. JobService.GetItemsAsync gets all but no filter.
            // Let's use GetItemsAsync and filter in memory (assuming result set fits in memory, which is requirement)
            var allItems = await _jobService.GetItemsAsync(id);
            var successItems = allItems.Where(x => x.Status == Model.Enums.System.JobItemStatus.Succeeded).ToList();

            if (!successItems.Any())
            {
                return BadRequest("没有可导出的成功数据");
            }

            // Parse data
            var exportRows = new List<Dictionary<string, object>>();
            HashSet<string> headers = new HashSet<string>();

            foreach (var item in successItems)
            {
                if (!string.IsNullOrEmpty(item.ResultJson))
                {
                    try
                    {
                        var row = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                        if (row != null)
                        {
                            exportRows.Add(row);
                            foreach (var key in row.Keys) headers.Add(key);
                        }
                    }
                    catch { }
                }
            }

            if (exportRows.Count == 0)
            {
                return BadRequest("数据解析为空");
            }

            // Prepare export options
            var columnMapping = new Dictionary<string, string>();
            foreach (var header in headers)
            {
                columnMapping[header] = header; // Prop -> Display Name
            }

            var options = new ExportOptions
            {
                FileName = $"任务结果_{job.Id}_{DateTime.Now:yyyyMMddHHmmss}",
                ColumnMapping = columnMapping
            };

            // Use generic dictionary export
            // ExcelExportService expects IEnumerable<T>. Since we have List<Dictionary<string, object>>, 
            // we need to check if ExcelExportService supports dynamic or Dictionary.
            // Looking at ExcelExportService.ExportAsync<T>, it uses reflection "typeof(T).GetProperty".
            // So it does NOT support Dictionary<string, object> directly if T is Dictionary.
            // However, MiniExcel supports dynamic/Dictionary directly if we use SaveAsAsync directly.
            // But ExcelExportService encapsulates it.
            
            // If ExcelExportService is strict about T properties, we might need to bypass it or update it.
            // ExcelExportService code:
            // var prop = typeof(T).GetProperty(propName);
            // This implies it ONLY works with strongly typed objects.
            
            // So we cannot use _dataExporterFactory.GetExporter("xlsx") directly if it's strictly typed.
            // We should use MiniExcel directly here or add support in ExcelExportService.
            
            // Since I cannot easily change ExcelExportService to support Dictionary (it would require changing logic),
            // I will use MiniExcel directly here for simplicity and robustness.
            
            var stream = new MemoryStream();
            await MiniExcelLibs.MiniExcel.SaveAsAsync(stream, exportRows);
            stream.Position = 0;

            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{options.FileName}.xlsx");
        }
    }
}
