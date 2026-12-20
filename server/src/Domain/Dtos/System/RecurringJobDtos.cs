namespace Domain.Dtos.System
{
    /// <summary>
    /// 周期任务列表查询参数
    /// </summary>
    public class RecurringJobQueryParameter : Domain.Abstractions.Dtos.BaseParameter
    {
        /// <summary>分组标签</summary>
        public string? Tag { get; set; }

        /// <summary>任务ID（JobId 模糊）</summary>
        public string? JobId { get; set; }

        /// <summary>启用状态筛选：null=全部 / true=启用 / false=停用</summary>
        public bool? Enabled { get; set; }

        /// <summary>创建时间-开始（含）</summary>
        public DateTime? CreatedStart { get; set; }

        /// <summary>创建时间-结束（含）</summary>
        public DateTime? CreatedEnd { get; set; }
    }

    /// <summary>
    /// 执行历史查询参数
    /// </summary>
    public class RecurringJobHistoryQueryParameter : Domain.Abstractions.Dtos.BaseParameter
    {
        /// <summary>任务ID（周期任务 JobId 筛选）</summary>
        public string? TaskId { get; set; }

        /// <summary>状态筛选：success / failed / (空=全部)</summary>
        public string? RunStatus { get; set; }

        /// <summary>执行时间-开始（含）</summary>
        public DateTime? RunStart { get; set; }

        /// <summary>执行时间-结束（含）</summary>
        public DateTime? RunEnd { get; set; }
    }

    /// <summary>
    /// 周期任务参数项（键值对）
    /// </summary>
    public class RecurringJobArgDto
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// 周期任务视图（列表项，DB 配置 + Hangfire 调度状态聚合）
    /// </summary>
    public class RecurringJobViewDto
    {
        public int Id { get; set; }
        public string JobId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Remark { get; set; }
        public string? Tag { get; set; }
        public string Cron { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public int TimeoutSeconds { get; set; }
        public int MaxRetry { get; set; }
        public List<RecurringJobArgDto> Args { get; set; } = [];
        public int SortOrder { get; set; }
        public DateTime? CreatedAt { get; set; }

        /// <summary>上次执行时间（无则 null）</summary>
        public string? LastRunAt { get; set; }
        /// <summary>上次执行结果：success / failed / none</summary>
        public string LastRunResult { get; set; } = "none";
        /// <summary>下次执行时间（无则 null）</summary>
        public string? NextRunAt { get; set; }
        /// <summary>上次失败原因（失败时）</summary>
        public string? LastError { get; set; }
        /// <summary>累计执行次数（近端窗口统计）</summary>
        public int RunCount { get; set; }
        /// <summary>成功率 0-100（近端窗口统计）</summary>
        public double SuccessRate { get; set; }
    }

    /// <summary>
    /// 周期任务保存请求（新增/编辑共用）
    /// </summary>
    public class RecurringJobSaveDto
    {
        /// <summary>新增时必填（JobId，需在已注册目录中）；编辑时忽略（以路由 id 为准）</summary>
        public string? JobId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Remark { get; set; }
        public string? Tag { get; set; }
        public string? Cron { get; set; }
        public bool Enabled { get; set; } = true;
        public int TimeoutSeconds { get; set; } = 600;
        public int MaxRetry { get; set; } = 3;
        public List<RecurringJobArgDto> Args { get; set; } = [];
        public int SortOrder { get; set; }
    }

    /// <summary>
    /// 执行历史记录（周期 + 一次性作业，来自 IMonitoringApi 只读）
    /// </summary>
    public class RecurringJobHistoryDto
    {
        /// <summary>Hangfire 作业 JobId</summary>
        public string JobId { get; set; } = string.Empty;
        /// <summary>任务 Id（周期任务）或空（一次性作业）</summary>
        public string? TaskId { get; set; }
        /// <summary>任务显示名（优先 DB 配置，否则 JobDisplayName/JobId）</summary>
        public string DisplayName { get; set; } = string.Empty;
        /// <summary>执行时间</summary>
        public string RunAt { get; set; } = string.Empty;
        /// <summary>状态：success / failed / running</summary>
        public string Status { get; set; } = "running";
        /// <summary>耗时（毫秒）</summary>
        public long? DurationMs { get; set; }
        /// <summary>异常摘要（失败时）</summary>
        public string? Exception { get; set; }
    }

    /// <summary>
    /// 任务管理统计（头部卡片数据）
    /// </summary>
    public class RecurringJobStatsDto
    {
        public int Total { get; set; }
        public int Enabled { get; set; }
        /// <summary>累计执行次数（近端窗口统计）</summary>
        public int TotalRuns { get; set; }
        /// <summary>今日执行次数（近端窗口统计）</summary>
        public int TodayRuns { get; set; }
        /// <summary>近 7 天失败次数（近端窗口统计，取失败记录集）</summary>
        public int Failed7d { get; set; }
        /// <summary>平均执行耗时（毫秒）</summary>
        public double AvgDurationMs { get; set; }
    }

    /// <summary>
    /// 可注册任务目录项（新增/复制选型）
    /// </summary>
    public class RecurringJobCatalogDto
    {
        public string JobId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Tag { get; set; }
        public string? Description { get; set; }
    }
}