namespace Core.Constants
{
    /// <summary>
    /// 首页统计默认参数（天数上限与默认值、缓存时长）
    /// </summary>
    /// <remarks>
    /// [L0 常量]
    /// 1. 统计窗口天数与缓存时长集中定义，避免魔法数字散落业务代码
    /// 2. 前端只传 7/30/365 三档，后端取值越界时回落默认值
    /// </remarks>
    public static class DashboardDefaults
    {
        /// <summary>
        /// 统计结果缓存时长（低变化数据 5 分钟即可）
        /// </summary>
        public static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

        /// <summary>
        /// 天数非法时回落的默认值
        /// </summary>
        public const int DefaultDays = 30;

        /// <summary>
        /// 趋势统计天数上限（近一年）
        /// </summary>
        public const int MaxTrendDays = 365;

        /// <summary>
        /// 健康度统计天数上限
        /// </summary>
        public const int MaxHealthDays = 90;

        /// <summary>
        /// 后端接口健康度默认统计天数
        /// </summary>
        public const int DefaultHealthDays = 7;
    }
}
