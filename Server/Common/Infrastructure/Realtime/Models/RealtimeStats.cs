namespace Common.Infrastructure.Realtime.Models
{
    /// <summary>
    /// 实时服务统计信息
    /// </summary>
    public class RealtimeStats
    {
        /// <summary>
        /// 总客户端连接数
        /// </summary>
        public int TotalClients { get; set; }

        /// <summary>
        /// 当前活跃连接数
        /// </summary>
        public int ActiveConnections { get; set; }
    }
}
