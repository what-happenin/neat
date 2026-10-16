using Core.Infrastructure.BackgroundJobs;
using Hangfire;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Services.Platform.BackgroundJobs.Jobs.Recurring.System
{
    /// <summary>
    /// 系统日志清理任务（周期任务）：仅作调度入口，清理逻辑委托给登录日志/审计日志服务（周期与开关由 RecurringJobs 配置驱动）
    /// </summary>
    public class CleanupLogsJob(ILoginLogService loginLogService, IAuditLogService auditLogService,
        IOptions<RecurringJobsOptions> options, ILogger<CleanupLogsJob> logger)
    {
        /// <summary>
        /// 任务执行入口：先清理登录日志，再清理审计日志
        /// </summary>
        [JobDisplayName("清理系统日志")]
        public async Task ExecuteAsync()
        {
            var retentionDays = GetRetentionDays();
            var loginLogDeleted = await loginLogService.CleanupLogsAsync(retentionDays);
            var auditLogDeleted = await auditLogService.CleanupLogsAsync(retentionDays);
            logger.LogInformation("系统日志清理完成：删除登录日志 {LoginLogDeleted} 条、审计日志 {AuditLogDeleted} 条", loginLogDeleted, auditLogDeleted);
        }

        /// <summary>
        /// 从 RecurringJobs 配置读取保留天数（未配置时默认 90 天）
        /// </summary>
        private int GetRetentionDays()
        {
            var entry = options.Value.Jobs.FirstOrDefault(job => job.Id == JobIds.CleanupLogs);
            if (entry != null
                && entry.Args.TryGetValue("RetentionDays", out var value)
                && int.TryParse(value, out var days)
                && days > 0)
            {
                return days;
            }

            return 90;
        }
    }
}