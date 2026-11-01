namespace Core.Constants
{
    /// <summary>
    /// 首页统计缓存键（统一前缀，便于排查与批量清理）
    /// </summary>
    /// <remarks>
    /// [L0 常量]
    /// 1. 统计接口缓存键在此集中定义，禁止在业务代码里手拼字符串
    /// 2. 键前缀变更只需改动本文件
    /// </remarks>
    public static class DashboardCacheKeys
    {
        /// <summary>
        /// 顶部统计卡缓存键
        /// </summary>
        public const string Overview = "Statistics:Dashboard:Overview";

        /// <summary>
        /// 按统计天数生成登录趋势缓存键（onlySuccess=true 时单独成键，避免全量/成功两类数据互相污染）
        /// </summary>
        public static string Trends(int days, bool onlySuccess = false)
            => $"Statistics:Dashboard:Trends:{days}{(onlySuccess ? ":Success" : "")}";

        /// <summary>
        /// 按统计天数生成浏览器 UA 分布缓存键
        /// </summary>
        public static string LoginUa(int days) => $"Statistics:Dashboard:Ua:{days}";

        /// <summary>
        /// 按统计天数生成系统健康度缓存键
        /// </summary>
        public static string Health(int days) => $"Statistics:Dashboard:Health:{days}";
    }
}
