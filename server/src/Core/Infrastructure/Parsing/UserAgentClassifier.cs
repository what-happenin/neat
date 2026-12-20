namespace Core.Infrastructure.Parsing
{
    /// <summary>
    /// User-Agent 解析工具：登录日志落库时拆分"操作系统/浏览器"，浏览器口径与首页统计保持一致
    /// </summary>
    public static class UserAgentClassifier
    {
        /// <summary>
        /// UAParser 会跑全量正则，同 UA 重复解析代价高；缓存「UA → 操作系统」结果（真实场景 UA 种类有限，收益明显）
        /// </summary>
        private static readonly UAParser.Parser DefaultParser = UAParser.Parser.GetDefault();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> OperatingSystemCache = new(StringComparer.Ordinal);

        /// <summary>
        /// 浏览器家族关键词分类（与首页"浏览器分布"统计同源）
        /// </summary>
        /// <param name="userAgent">原始 User-Agent 头</param>
        /// <returns>浏览器家族名称（Edge/Firefox/Chrome/Safari/Opera/其他）</returns>
        public static string ClassifyBrowser(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return "其他";
            }

            // 注意匹配顺序：Edge/Opera 的 UA 同时包含 "Chrome"，必须先于 Chrome 判断
            if (userAgent.Contains("Edg/", StringComparison.OrdinalIgnoreCase))
            {
                return "Edge";
            }
            if (userAgent.Contains("OPR/", StringComparison.OrdinalIgnoreCase)
                || userAgent.Contains("Opera", StringComparison.OrdinalIgnoreCase))
            {
                return "Opera";
            }
            if (userAgent.Contains("Firefox", StringComparison.OrdinalIgnoreCase))
            {
                return "Firefox";
            }
            if (userAgent.Contains("Chrome", StringComparison.OrdinalIgnoreCase))
            {
                return "Chrome";
            }
            if (userAgent.Contains("Safari", StringComparison.OrdinalIgnoreCase))
            {
                return "Safari";
            }

            return "其他";
        }

        /// <summary>
        /// 操作系统（UAParser 解析 + 缓存；项目已在审计模块用同款；UAParser 不区分 Windows 10/11）
        /// </summary>
        /// <param name="userAgent">原始 User-Agent 头</param>
        /// <returns>操作系统名（解析失败返回 Unknown）</returns>
        public static string GetOperatingSystem(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return "Unknown";
            }

            if (OperatingSystemCache.TryGetValue(userAgent, out var cached))
            {
                return cached;
            }

            try
            {
                var os = DefaultParser.Parse(userAgent).OS.ToString();
                OperatingSystemCache.TryAdd(userAgent, os);
                return os;
            }
            catch
            {
                return "Unknown";
            }
        }
    }
}