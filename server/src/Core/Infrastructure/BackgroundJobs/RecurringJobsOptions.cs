namespace Core.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 周期任务配置（绑定 appsettings.json 的 RecurringJobs 节点）
    /// </summary>
    public class RecurringJobsOptions
    {
        /// <summary>
        /// 配置节名称
        /// </summary>
        public const string SectionName = "RecurringJobs";

        /// <summary>
        /// 周期任务定义列表
        /// </summary>
        public List<RecurringJobOptionsItem> Jobs { get; set; } = [];
    }

    /// <summary>
    /// 单个周期任务配置项
    /// </summary>
    public class RecurringJobOptionsItem
    {
        /// <summary>
        /// 任务唯一标识（与 <see cref="JobIds"/> 常量对应，注册器按此分发）
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// 是否启用（false 时启动会从调度器移除该任务，支持配置关闭）
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Cron 表达式（如 "0 2 * * *" 表示每天 02:00）
        /// </summary>
        public string? Cron { get; set; }

        /// <summary>
        /// 任务参数（不同任务按需读取；如日志清理任务的 RetentionDays 保留天数）
        /// </summary>
        public Dictionary<string, string> Args { get; set; } = [];
    }
}