namespace Domain.Dtos.Statistics
{
    /// <summary>
    /// 首页顶部统计卡数据（overview）
    /// </summary>
    public class DashboardOverviewDto
    {
        /// <summary>
        /// 今日活跃登录数（今日成功登录去重后的用户数）
        /// </summary>
        public int TodayActiveUsers { get; set; }

        /// <summary>
        /// 用户总数（非软删用户）
        /// </summary>
        public int UserTotal { get; set; }

        /// <summary>
        /// 组织数量
        /// </summary>
        public int OrgTotal { get; set; }

        /// <summary>
        /// 近 7 天操作数（审计日志条数）
        /// </summary>
        public int Operation7d { get; set; }
    }

    /// <summary>
    /// 趋势点（trends）
    /// </summary>
    public class TrendPointDto
    {
        /// <summary>
        /// 日期（yyyy-MM-dd）
        /// </summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// 当日登录次数
        /// </summary>
        public int LoginCount { get; set; }
    }

    /// <summary>
    /// 分布项（login-ua 浏览器分布）
    /// </summary>
    public class DistributionItemDto
    {
        /// <summary>
        /// 分类名称（浏览器家族或其他）
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 数量
        /// </summary>
        public int Value { get; set; }
    }

    /// <summary>
    /// 系统健康度（health）
    /// </summary>
    public class SystemHealthDto
    {
        /// <summary>
        /// 正常次数（审计日志 2xx）
        /// </summary>
        public int Normal { get; set; }

        /// <summary>
        /// 异常次数（审计日志非 2xx）
        /// </summary>
        public int Abnormal { get; set; }
    }

    /// <summary>
    /// 运行环境信息（environment）
    /// </summary>
    public class SystemEnvironmentDto
    {
        /// <summary>
        /// .NET 运行时版本
        /// </summary>
        public string Runtime { get; set; } = string.Empty;

        /// <summary>
        /// 操作系统描述
        /// </summary>
        public string OsDescription { get; set; } = string.Empty;

        /// <summary>
        /// 数据库类型（ConnectionStrings:DBType）
        /// </summary>
        public string DatabaseType { get; set; } = string.Empty;

        /// <summary>
        /// 应用版本（读 appsettings.json 的 App:Version，与 git tag 同步）
        /// </summary>
        public string? AppVersion { get; set; }

        /// <summary>
        /// 当前工作盘盘符名称（如 "C:\\" / "/"，容器内取不到为 null）
        /// </summary>
        public string? DiskName { get; set; }

        /// <summary>
        /// 当前工作盘磁盘使用率（百分比，容器内取不到为 null）
        /// </summary>
        public int? DiskUsedPercent { get; set; }
    }
}