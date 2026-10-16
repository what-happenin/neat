using System.Linq.Expressions;
using Core.Infrastructure.BackgroundJobs;
using Hangfire;
using Microsoft.Extensions.Logging;
using Services.Platform.BackgroundJobs.Jobs.Recurring.System;
using Services.Platform.BackgroundJobs.Jobs.Recurring.Notification;

namespace Services.Platform.BackgroundJobs.Scheduling
{
    /// <summary>
    /// Hangfire 周期任务注册器：按 appsettings.json 的 RecurringJobs 配置节注册/更新所有 Recurring Jobs。
    /// 调整任务周期、开关任务只需改配置文件，无需改代码。
    /// </summary>
    public static class HangfireJobRegistrar
    {
        /// <summary>
        /// 根据配置注册或更新所有周期任务；配置项缺失/关闭时同步清理调度器中残留的同名任务
        /// </summary>
        public static void RegisterRecurringJobs(IRecurringJobManager manager, RecurringJobsOptions options, ILogger logger)
        {
            foreach (var item in options.Jobs)
            {
                if (string.IsNullOrWhiteSpace(item.Id))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.Cron))
                {
                    logger.LogWarning("周期任务 {JobId} 未配置 Cron，跳过注册", item.Id);
                    continue;
                }

                // 按 JobId 分发到对应任务类型（新增任务：在此增补一个 case 即可，不需要改其它逻辑）
                switch (item.Id)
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
                        logger.LogWarning("周期任务配置包含未知 JobId：{JobId}，已忽略", item.Id);
                        break;
                }
            }
        }

        /// <summary>
        /// 注册单个任务；配置未启用时移除调度器中同名任务（支持配置化关闭）
        /// </summary>
        private static void Register<TJob>(IRecurringJobManager manager, RecurringJobOptionsItem item,
            Expression<Func<TJob, Task>> methodCall) where TJob : class
        {
            if (item.Enabled)
            {
                manager.AddOrUpdate(item.Id!, methodCall, item.Cron!);
            }
            else
            {
                manager.RemoveIfExists(item.Id!);
            }
        }
    }
}
