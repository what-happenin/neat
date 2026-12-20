namespace Domain.Dtos.Monitor
{
    /// <summary>
    /// 在线用户监控统计卡（GET api/admin/monitor/online/stats）
    /// </summary>
    public class OnlineMonitorStatsDto
    {
        /// <summary>当前在线会话数（全部活跃会话，含同用户多端）</summary>
        public int OnlineSessions { get; set; }

        /// <summary>当前在线用户数（在线会话去重后的用户数）</summary>
        public int OnlineUsers { get; set; }

        /// <summary>今日成功登录次数</summary>
        public int TodayLogins { get; set; }

        /// <summary>今日独立用户数（今日登录过的去重用户）</summary>
        public int TodayIndependentUsers { get; set; }

        /// <summary>今日失败登录次数</summary>
        public int TodayFailedLogins { get; set; }
    }

    /// <summary>
    /// 在线会话行数据（页面卡片：账号/状态/IP/位置/设备/登录时间）
    /// </summary>
    public class OnlineSessionDto
    {
        /// <summary>会话标识（令牌 jti），强退用</summary>
        public string SessionId { get; set; } = string.Empty;

        /// <summary>用户ID</summary>
        public int UserId { get; set; }

        /// <summary>用户名（登录标识，如 admin）</summary>
        public string? UserName { get; set; }

        /// <summary>姓名</summary>
        public string? RealName { get; set; }

        /// <summary>登录 IP</summary>
        public string? Ip { get; set; }

        /// <summary>登录位置（省市区 + 运营商，如「浙江省 金华市 电信」；无法解析为 null）</summary>
        public string? Location { get; set; }

        /// <summary>设备摘要（浏览器 · 操作系统，如「Chrome · Windows」）</summary>
        public string? Device { get; set; }

        /// <summary>登录时间</summary>
        public DateTime LoginTime { get; set; }

        /// <summary>会话过期时间</summary>
        public DateTime ExpiredTime { get; set; }

        /// <summary>状态（在线/离线）</summary>
        public string Status { get; set; } = "在线";
    }

    /// <summary>
    /// 在线会话查询参数（IP / 位置筛选 + 分页）
    /// </summary>
    public class OnlineSessionParameter : Domain.Abstractions.Dtos.PageParameter
    {
        /// <summary>IP 关键字（包含匹配）</summary>
        public string? Ip { get; set; }

        /// <summary>登录位置关键字（包含匹配）</summary>
        public string? Location { get; set; }
    }

    /// <summary>
    /// 最近登录查询参数（用户名筛选 + 分页，复用登录日志）
    /// </summary>
    public class RecentLoginParameter : Domain.Abstractions.Dtos.PageParameter
    {
        /// <summary>用户名关键字（包含匹配）</summary>
        public string? UserName { get; set; }
    }

    /// <summary>
    /// IP 分布地图数据（GET api/admin/monitor/online/map-data）
    /// </summary>
    public class OnlineMonitorMapDto
    {
        /// <summary>在线会话总数（与统计卡一致口径）</summary>
        public int TotalSessions { get; set; }

        /// <summary>可定位会话数（非内网且解析出归属的会话）</summary>
        public int LocatedSessions { get; set; }

        /// <summary>中国区省份聚合（省份 + 计数 + 城市明细，按计数倒序）</summary>
        public List<ProvinceMapDto> China { get; set; } = [];

        /// <summary>全球国家聚合（国家 + 计数，按计数倒序；中国会话并入 China）</summary>
        public List<CountryMapDto> World { get; set; } = [];
    }

    /// <summary>
    /// 中国地图省份节点（ECharts geo name 与 DataV china.json 一致）
    /// </summary>
    public class ProvinceMapDto
    {
        /// <summary>省份名（官方全称，如「重庆市」「内蒙古自治区」）</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>该省份在线会话数</summary>
        public int Count { get; set; }

        /// <summary>城市明细（按计数倒序，取前 N）</summary>
        public List<CityMapDto> Cities { get; set; } = [];
    }

    /// <summary>
    /// 省份下城市节点
    /// </summary>
    public class CityMapDto
    {
        /// <summary>城市名（如「福州市」）</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>该城市在线会话数</summary>
        public int Count { get; set; }

        /// <summary>运营商（如「中国电信」，可空）</summary>
        public string? Isp { get; set; }
    }

    /// <summary>
    /// 全球地图国家节点（ECharts world.json 使用英文名）
    /// </summary>
    public class CountryMapDto
    {
        /// <summary>国家名（英文，如 China / Australia）</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>该国家在线会话数</summary>
        public int Count { get; set; }
    }
}