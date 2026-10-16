using Contracts.Modules.Notification;
using Hangfire;

namespace Services.Platform.BackgroundJobs.Jobs.Recurring.Notification
{
    /// <summary>
    /// 历史站内信清理任务（周期任务）：仅作调度入口，清理逻辑委托给站内信服务
    /// （已读 + 普通优先级 + 超期 6 个月 + 无业务关联，分批物理删除避免长事务锁表）
    /// </summary>
    public class CleanupUserMessagesJob(IUserMessageService userMessageService)
    {
        /// <summary>
        /// 任务执行入口
        /// </summary>
        [JobDisplayName("清理历史站内信")]
        public Task ExecuteAsync()
            => userMessageService.CleanupExpiredAsync(DateTime.Now.AddMonths(-6));
    }
}