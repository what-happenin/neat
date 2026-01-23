using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Contracts;
using Domain.Dtos.DataOrg;
using Domain.Dtos.DataOrg.SmartRefine;
using Newtonsoft.Json;
using Hangfire;
using Services.BackgroundJobs.Jobs.DataOrg;
using Domain.Abstractions.Dtos;
using Domain.Dtos.System;
using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Models;

using Core.Helpers;
using Services.DataOrg.SmartRefine;
using Domain.Entities.Member;
using Domain.Enums.System;
using Core.Models;

namespace Web.Controllers.DataOrg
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
        private readonly IMemberPointRecordService _memberPointRecordService;

        public SmartRefineController(
            IJobService jobService,
            IUserService userService,
            IBackgroundJobClient backgroundJobClient,
            DataExporterFactory dataExporterFactory,
            ISmartRefineService smartRefineService,
            IMemberPointRecordService memberPointRecordService)
        {
            _jobService = jobService;
            _userService = userService;
            _backgroundJobClient = backgroundJobClient;
            _dataExporterFactory = dataExporterFactory;
            _smartRefineService = smartRefineService;
            _memberPointRecordService = memberPointRecordService;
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
            var userId = _userService.GetUserId();

            var jobId = await _smartRefineService.CreateRefineJobAsync(meta, userId);

            // 积分扣除逻辑 (仅针对登录会员)
            // 将积分扣除逻辑上移至 Controller，避免 Service 层横向依赖
            if (userId > 0)
            {
                try
                {
                    // 预处理文件列表 (确保与 Service 内部逻辑一致，用于计算积分)
                    int fileCount = 0;
                    if (meta.SourceFileIds != null && meta.SourceFileIds.Any())
                    {
                        fileCount = meta.SourceFileIds.Count;
                    }
                    else if (meta.SourceFileId > 0)
                    {
                        fileCount = 1;
                    }

                    // 计算规则：基础消耗 10 积分 + 每个文件 5 积分
                    long costPoints = 10 + (fileCount * 5);

                    await _memberPointRecordService.AddAsync(new MemberPointRecords
                    {
                        UserId = (int)userId,
                        Value = (int)-costPoints, // 负数表示扣除
                        Description = $"智能精炼任务消耗 (任务ID: {jobId}, 文件数: {fileCount})",
                        AddTime = DateTime.Now
                    });
                }
                catch (Exception ex)
                {
                    // 扣费失败 (如余额不足)，标记任务失败
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, $"创建失败: 账户积分不足或扣费异常 ({ex.Message})");
                    
                    // 向上抛出异常，让全局过滤器捕获并返回错误信息给前端
                    throw;
                }
            }

            return Ok(new { JobId = jobId });
        }

        /// <summary>
        /// 获取我的精炼任务列表
        /// </summary>
        [HttpGet("tasks")]
        public async Task<IActionResult> GetList([FromQuery] SmartRefineJobQuery query)
        {
            var userId = _userService.GetUserId();
            
            // 构造 JobParameter
            var jobParam = new JobParameter
            {
                Category = "DataOrg.SmartRefine",
                Keyword = query.Keyword,
                Status = query.Status.HasValue ? (int)query.Status.Value : 0
            };

            var pageParam = new PageParameter
            {
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            var jobs = await _jobService.QueryJobsAsync(pageParam, jobParam);

            var dtos = new List<SmartRefineJobDto>();
            foreach (var item in jobs.Items)
            {
                var dto = new SmartRefineJobDto
                {
                    Id = item.Id,
                    JobType = item.JobCategory,
                    Status = item.Status,
                    CreateTime = item.CreatedTime,
                    StartTime = item.StartedAt,
                    EndTime = item.FinishedAt,
                    Progress = item.Progress,
                    Total = item.Total,
                    Succeeded = item.Succeeded,
                    Failed = item.Failed
                };

                // Parse Meta for TemplateName and FileCount
                if (!string.IsNullOrEmpty(item.MetaJson))
                {
                    try
                    {
                        var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(item.MetaJson);
                        if (meta != null)
                        {
                            dto.TemplateName = meta.Config?.TemplateName;
                            dto.FileCount = meta.SourceFileIds?.Count ?? (meta.SourceFileId > 0 ? 1 : 0);
                        }
                    }
                    catch { }
                }

                dtos.Add(dto);
            }

            return Ok(PaginationList<SmartRefineJobDto>.Create(jobs.PageIndex, jobs.PageSize, jobs.TotalCount, dtos));
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        [HttpDelete("tasks/{id}")]
        public async Task<IActionResult> DeleteTask([FromRoute] long id)
        {
            var userId = _userService.GetUserId();
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();
            
            // 权限验证
            if (job.CreateId != userId) 
            {
                 return Forbid();
            }

            // 删除任务 (软删除)
            await _jobService.DeleteAsync(job);
            
            return Ok();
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
        /// 获取任务详情
        /// </summary>
        [HttpGet("tasks/{id}")]
        public async Task<IActionResult> GetTaskDetails([FromRoute] long id)
        {
            var result = await _smartRefineService.GetJobDetailsAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// 获取任务统计数据 (图表用)
        /// </summary>
        [HttpGet("tasks/{id}/statistics")]
        public async Task<IActionResult> GetTaskStatistics([FromRoute] long id)
        {
            var result = await _smartRefineService.GetTaskStatisticsAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// 获取全局看板统计数据
        /// </summary>
        [HttpGet("stats/summary")]
        public async Task<IActionResult> GetGlobalStatistics()
        {
            var userId = _userService.GetUserId();
            var result = await _smartRefineService.GetGlobalStatisticsAsync(userId);
            return Ok(result);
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