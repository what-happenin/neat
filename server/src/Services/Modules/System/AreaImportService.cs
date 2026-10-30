using Core.Constants;
using Core.Exceptions;
using Core.Infrastructure.Realtime.Abstractions;
using Core.Infrastructure.Realtime.Constants;
using Domain.Enums.System;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Services.BackgroundJobs.Jobs.OnDemand.System;

namespace Services.Modules.System
{
    /// <summary>
    /// 地区文件导入编排服务：承接「上传文件 → 建任务 → 入队」与「后台执行 → 回写任务 → 实时推送」两段业务，
    /// 控制器与后台作业类均只做轻量调度入口，业务集中在此处。
    /// </summary>
    public class AreaImportService(
        IAreaService areaService,
        IJobService jobService,
        IRealtimeService realtimeService,
        ICurrentUserService currentUser,
        IWebHostEnvironment hostEnv,
        ILogger<AreaImportService> logger,
        ITextProvider textProvider) : IAreaImportService
    {
        /// <summary>
        /// 单文件大小上限（与前端上传组件一并限制，超出引导使用服务端脚本）
        /// </summary>
        private const long MaxFileSize = 20L * 1024 * 1024;

        /// <inheritdoc />
        public async Task<long> EnqueueFileImportAsync(string fileName, long length, Stream fileStream)
        {
            if (length > MaxFileSize)
            {
                throw new ResponseException(textProvider.Get("System.Area.ImportFileTooLarge"));
            }

            // 1) 临时落盘（上传目录，作业内读取后自动删除）
            var tempDir = Path.Combine(hostEnv.WebRootPath ?? Path.GetTempPath(), "upload", "temp");
            Directory.CreateDirectory(tempDir);
            var tempFile = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");
            await using (var stream = File.Create(tempFile))
            {
                await fileStream.CopyToAsync(stream);
            }

            // 2) 创建统一任务记录（地区导入类别，总数由作业解析后回填），入库后异步作业列表即可见
            var userId = currentUser.GetUserId();
            var job = await jobService.CreateJobAsync(JobCategories.RegionImport, userId, total: 0, metaJson: fileName);

            // 3) 入队异步作业（jobId 作为任务标识关联任务记录，后台回写状态/进度并推送 job.* 实时事件）
            BackgroundJob.Enqueue<AreaImportJob>(j => j.ExecuteAsync(job.Id, tempFile, userId));

            return job.Id;
        }

        /// <inheritdoc />
        public async Task ExecuteImportAsync(long jobId, string tempFilePath, int userId)
        {
            // 1) 读取并反序列化临时文件（兼容两种形态：顶层数组 / slightlee 的 {meta,data:[...]} 包装）
            List<AreasImportDto>? list = null;
            if (File.Exists(tempFilePath))
            {
                list = await ParseFileAsync(tempFilePath);
            }

            // 2) 置任务为进行中并推送初始进度，让异步作业列表即时可见「进行中」
            await jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);
            await PushProgressAsync(jobId, userId, progress: 0, succeeded: 0, failed: 0);

            if (list is null || list.Count == 0)
            {
                await FailAsync(jobId, userId, "JSON 文件为空或格式有误，请检查后重试");
                return;
            }

            try
            {
                // 3) 批量幂等导入（服务端分批落库，耗时在后台完成）
                var result = await areaService.ImportWithSummaryAsync(list);

                // 4) 回写任务记录：新增+更新均视为成功处理项，进度置 100 并记录完成时间
                var succeeded = result.Inserted + result.Updated;
                await jobService.UpdateJobProgressAsync(jobId, succeeded, 0, 100);
                await jobService.UpdateJobStatusAsync(jobId, JobStatus.Succeeded, finishedAt: DateTime.Now);

                // 5) 推送最终进度与完成事件（载荷字段与前端作业列表/导入弹窗监听对齐，避免前端一直等待）
                await PushProgressAsync(jobId, userId, 100, succeeded, 0);
                await realtimeService.SendToUserAsync(userId.ToString(), RealtimeConstants.EventJobCompleted, new
                {
                    jobId,
                    status = "succeeded",
                    total = succeeded,
                    succeeded,
                    failed = 0,
                    inserted = result.Inserted,
                    updated = result.Updated,
                    message = $"导入完成：新增 {result.Inserted} 条，更新 {result.Updated} 条",
                });
                logger.LogInformation("行政区划导入完成：jobId={JobId}, inserted={Inserted}, updated={Updated}", jobId, result.Inserted, result.Updated);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "行政区划导入失败：jobId={JobId}", jobId);
                await FailAsync(jobId, userId, $"导入失败：{ex.Message}");
            }
            finally
            {
                // 6) 清理临时文件，避免残留
                try
                {
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "删除导入临时文件失败：{Path}", tempFilePath);
                }
            }
        }

        /// <summary>
        /// 推送 job.progress 进度事件（载荷与前端已监听字段对齐）
        /// </summary>
        /// <param name="jobId">任务 ID</param>
        /// <param name="userId">目标用户 ID</param>
        /// <param name="progress">进度百分比 0-100</param>
        /// <param name="succeeded">成功项数</param>
        /// <param name="failed">失败项数</param>
        private async Task PushProgressAsync(long jobId, int userId, int progress, int succeeded, int failed)
        {
            await realtimeService.SendToUserAsync(userId.ToString(), RealtimeConstants.EventJobProgress, new
            {
                jobId,
                progress,
                total = succeeded + failed,
                succeeded,
                failed,
            });
        }

        /// <summary>
        /// 导入失败统一处理：回写任务状态为失败并推送 job.failed 事件（避免前端一直等待）
        /// </summary>
        /// <param name="jobId">任务 ID</param>
        /// <param name="userId">目标用户 ID</param>
        /// <param name="message">失败原因提示</param>
        private async Task FailAsync(long jobId, int userId, string message)
        {
            await jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, finishedAt: DateTime.Now);
            await realtimeService.SendToUserAsync(userId.ToString(), RealtimeConstants.EventJobFailed, new
            {
                jobId,
                status = "failed",
                message,
            });
        }

        /// <summary>
        /// 读取 JSON 文件并解析为导入数据（兼容顶层数组与 slightlee 包装形态）
        /// </summary>
        private static async Task<List<AreasImportDto>?> ParseFileAsync(string tempFilePath)
        {
            var bytes = await File.ReadAllBytesAsync(tempFilePath);
            return AreasImportFormats.Parse(bytes);
        }
    }
}
