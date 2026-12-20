using System.Linq.Expressions;
using Core.Infrastructure.BackgroundJobs;
using Domain.Entities.System;
using Hangfire;
using Microsoft.Extensions.Logging;
using Services.BackgroundJobs.Jobs.Recurring.System;
using Services.BackgroundJobs.Jobs.Recurring.Notification;

namespace Services.BackgroundJobs.Scheduling
{
    /// <summary>
    /// Hangfire 周期任务注册器：按数据库（<see cref="SysRecurringJob"/>，DB 优先的唯一事实源）注册/更新所有 Recurring Jobs。
    /// appsettings 的 RecurringJobs 节仅作为「首次种子导入」的初始值（一次性导入后以 DB 为准，删除 DB 记录重启不复活）。
    /// 调整任务周期、开关任务在管理界面操作后即时生效，无需重启。
    /// </summary>
    public static class HangfireJobRegistrar
    {
        /// <summary>
        /// 根据 DB 配置注册或更新所有周期任务；DB 记录缺失（被删除）时同步清除调度器中残留的同名任务。
        /// 注：传入的 items 即为「当前应调度的完整集合」，注册器按此幂等收敛调度器状态。
        /// </summary>
        public static void RegisterRecurringJobs(IRecurringJobManager manager, IEnumerable<SysRecurringJob> items, ILogger logger)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.JobId))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.Cron))
                {
                    logger.LogWarning("周期任务 {JobId} 未配置 Cron，跳过注册", item.JobId);
                    continue;
                }

                // 按 JobId 分发到对应任务类型（新增任务：在 JobIds 常量 + 此 switch 中增补一个 case 即可）
                switch (item.JobId)
                {
                    case JobIds.CleanupLogs:
                        Register<CleanupLogsJob>(manager, item, static job => job.ExecuteAsync());
                        break;
                    case JobIds.CleanupExpiredRefreshTokens:
                        Register<CleanupExpiredRefreshTokensJob>(manager, item, static job => job.ExecuteAsync());
                        break;
                    case JobIds.CleanupUserMessages:
                        Register<CleanupUserMessagesJob>(manager, item, static job => job.ExecuteAsync());
                        break;
                    default:
                        logger.LogWarning("周期任务配置包含未知 JobId：{JobId}，已忽略", item.JobId);
                        break;
                }
            }
        }

        /// <summary>
        /// 注册单个任务；任务未启用时移除调度器中同名任务（支持运行时停用）
        /// </summary>
        private static void Register<TJob>(IRecurringJobManager manager, SysRecurringJob item,
            Expression<Func<TJob, Task>> methodCall) where TJob : class
        {
            if (item.Enabled)
            {
                manager.AddOrUpdate(item.JobId!, methodCall, item.Cron!);
            }
            else
            {
                manager.RemoveIfExists(item.JobId!);
            }
        }
    }
}