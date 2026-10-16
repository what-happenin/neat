using Contracts.Modules.System;
using Core.Extensions;
using Domain.Dtos.System;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace Services.Platform.BackgroundJobs.Jobs.OnDemand.System
{
    /// <summary>
    /// 行政区划 JSON 文件导入作业（按需触发，非定时调度）：读取临时文件 → 批量幂等导入 → 写进度摘要到缓存 → 清理临时文件。
    /// 由文件上传接口动态入队（taskId 作为作业标识，前端按 taskId 轮询进度）。
    /// 与周期任务（Jobs/System、Jobs/Notification）区分：本类作业由业务事件触发，一次性执行。
    /// </summary>
    public class AreaImportJob(IAreaService areaService, ILogger<AreaImportJob> logger)
    {
        /// <summary>
        /// 导入任务执行入口
        /// </summary>
        /// <param name="taskId">导入任务标识（与缓存进度键 Area:Import:{taskId} 对齐）</param>
        /// <param name="tempFilePath">上传 JSON 的临时文件绝对路径</param>
        [JobDisplayName("行政区划文件导入")]
        public async Task ExecuteAsync(string taskId, string tempFilePath)
        {
            // 1) 读取并反序列化临时文件（兼容两种形态：顶层数组 / slightlee 的 {meta,data:[...]} 包装）
            List<AreasImportDto>? list = null;
            if (File.Exists(tempFilePath))
            {
                list = await ParseFileAsync(tempFilePath);
            }
            if (list is null || list.Count == 0)
            {
                await areaService.SetImportStatusAsync(taskId, new AreaImportStatusDto
                {
                    Status = "failed",
                    Message = "JSON 文件为空或格式有误，请检查后重试",
                });
                return;
            }

            try
            {
                // 2) 批量幂等导入（服务端分批落库，耗时在后台完成）
                var result = await areaService.ImportWithSummaryAsync(list);
                await areaService.SetImportStatusAsync(taskId, new AreaImportStatusDto
                {
                    Status = "done",
                    Inserted = result.Inserted,
                    Updated = result.Updated,
                    Message = $"导入完成：新增 {result.Inserted} 条，更新 {result.Updated} 条",
                });
                logger.LogInformation("行政区划导入完成：taskId={TaskId}, inserted={Inserted}, updated={Updated}", taskId, result.Inserted, result.Updated);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "行政区划导入失败：taskId={TaskId}", taskId);
                await areaService.SetImportStatusAsync(taskId, new AreaImportStatusDto
                {
                    Status = "failed",
                    Message = $"导入失败：{ex.Message}",
                });
            }
            finally
            {
                // 3) 清理临时文件，避免残留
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
        /// 读取 JSON 文件并解析为导入数据（兼容顶层数组与 slightlee 包装形态）
        /// </summary>
        private static async Task<List<AreasImportDto>?> ParseFileAsync(string tempFilePath)
        {
            var bytes = await File.ReadAllBytesAsync(tempFilePath);
            return AreasImportFormats.Parse(bytes);
        }
    }
}
