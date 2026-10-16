using Hangfire;

namespace Services.Platform.BackgroundJobs.Jobs.Recurring.System
{
    /// <summary>
    /// 过期刷新令牌清理任务（周期任务）：仅作调度入口，清理逻辑委托给用户服务（周期与开关由 RecurringJobs 配置驱动）
    /// </summary>
    public class CleanupExpiredRefreshTokensJob(IIdentityUserService identityUserService)
    {
        /// <summary>
        /// 任务执行入口
        /// </summary>
        [JobDisplayName("清理过期刷新令牌")]
        public Task ExecuteAsync()
            => identityUserService.CleanupExpiredRefreshTokensAsync();
    }
}