using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IServices;
using Model.Dtos.DataOrg;
using Model.Dtos.DataOrg.SmartRefine;
using Newtonsoft.Json;
using Hangfire;
using Services.BackgroundJobs.Jobs.DataOrg;
using Model.Abstractions.Dtos;
using Model.Dtos.System;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Models;

using Services.DataOrg.SmartRefine;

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
        private readonly ISmartRefineService _smartRefineService;

        public SmartRefineController(
            IJobService jobService,
            IUserService userService,
            IBackgroundJobClient backgroundJobClient,
            DataExporterFactory dataExporterFactory,
            ISmartRefineService smartRefineService)
        {
            _jobService = jobService;
            _userService = userService;
            _backgroundJobClient = backgroundJobClient;
            _dataExporterFactory = dataExporterFactory;
            _smartRefineService = smartRefineService;
        }

        /// <summary>
        /// 分析模板文件
        /// </summary>
        [HttpPost("template/analyze")]
        public async Task<IActionResult> AnalyzeTemplate([FromQuery] long fileId)
        {
            var result = await _smartRefineService.AnalyzeTemplateAsync(fileId);
            return Ok(result);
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
            [FromQuery] SmartRefineResultQuery query)
        {
            var result = await _smartRefineService.GetPagedResultAsync(id, query);
            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 导出任务结果
        /// </summary>
        [HttpGet("tasks/{id}/download")]
        public async Task<IActionResult> DownloadResult([FromRoute] long id)
        {
            var exportRows = await _smartRefineService.GetExportDataAsync(id);

            if (exportRows == null || !exportRows.Any())
            {
                return BadRequest("没有可导出的成功数据");
            }

            // 使用统一导出基础设施
            // 1. 获取导出器 (目前支持 xlsx)
            var exporter = _dataExporterFactory.GetExporter("xlsx");
            
            // 2. 准备文件名
            var fileName = $"任务结果_{id}_{DateTime.Now:yyyyMMddHHmmss}{exporter.FileExtension}";
            
            // 3. 准备导出选项
            var options = new ExportOptions
            {
                FileName = fileName,
                // 对于动态 Dictionary 数据，不传递 ColumnMapping，
                // 让 ExcelExportService 自动处理 (我们已优化该服务支持 IDictionary)
                ColumnMapping = new Dictionary<string, string>() 
            };

            // 4. 执行导出
            var bytes = await exporter.ExportAsync(exportRows, options);

            // 5. 返回文件
            return File(bytes, exporter.MimeType, fileName);
        }
    }
}
