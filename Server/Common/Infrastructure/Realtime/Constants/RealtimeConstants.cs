namespace Common.Infrastructure.Realtime.Constants
{
    /// <summary>
    /// 实时通信相关常量
    /// </summary>
    public static class RealtimeConstants
    {
        /// <summary>
        /// 任务开始事件
        /// </summary>
        public const string EventJobStarted = "job.started";

        /// <summary>
        /// 任务进度事件
        /// </summary>
        public const string EventJobProgress = "job.progress";

        /// <summary>
        /// 任务完成事件
        /// </summary>
        public const string EventJobCompleted = "job.completed";

        /// <summary>
        /// 任务失败事件
        /// </summary>
        public const string EventJobFailed = "job.failed";

        /// <summary>
        /// 系统通知事件
        /// </summary>
        public const string EventNotification = "notification";

        /// <summary>
        /// 导出开始事件
        /// </summary>
        public const string EventExportStarted = "export.started";

        /// <summary>
        /// 导出完成事件
        /// </summary>
        public const string EventExportCompleted = "export.completed";

        /// <summary>
        /// 导出失败事件
        /// </summary>
        public const string EventExportFailed = "export.failed";
    }
}
