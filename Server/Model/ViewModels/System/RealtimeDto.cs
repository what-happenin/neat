using System.Collections.Generic;

namespace Model.ViewModels.System
{
    /// <summary>
    /// 实时事件传输对象
    /// </summary>
    public class RealtimeEventDto
    {
        /// <summary>
        /// 事件名称
        /// </summary>
        public required string EventName { get; set; }

        /// <summary>
        /// 事件数据
        /// </summary>
        public required object Data { get; set; }

        /// <summary>
        /// 附加标签
        /// </summary>
        public Dictionary<string, string> Tags { get; set; } = new();
    }

    /// <summary>
    /// 实时连接统计数据传输对象
    /// </summary>
    public class RealtimeStatsDto
    {
        /// <summary>
        /// 总连接数
        /// </summary>
        public int TotalClients { get; set; }

        /// <summary>
        /// 活跃连接数
        /// </summary>
        public int ActiveConnections { get; set; }

        /// <summary>
        /// 唯一用户数
        /// </summary>
        public int UniqueUsers { get; set; }
    }
}
