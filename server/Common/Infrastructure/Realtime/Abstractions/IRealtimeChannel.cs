using System.Threading.Tasks;
using Common.Infrastructure.Realtime.Models;

namespace Common.Infrastructure.Realtime.Abstractions
{
    /// <summary>
    /// 实时通道接口，负责底层的连接管理和消息发布
    /// </summary>
    public interface IRealtimeChannel
    {
        /// <summary>
        /// 添加客户端连接
        /// </summary>
        /// <param name="client">客户端连接信息</param>
        /// <returns>异步任务</returns>
        Task AddClientAsync(RealtimeClient client);

        /// <summary>
        /// 移除客户端连接
        /// </summary>
        /// <param name="clientId">客户端连接ID</param>
        /// <returns>异步任务</returns>
        Task RemoveClientAsync(string clientId);

        /// <summary>
        /// 发布事件到通道
        /// </summary>
        /// <param name="event">实时事件对象</param>
        /// <returns>异步任务</returns>
        Task PublishAsync(RealtimeEvent @event);
        
        /// <summary>
        /// 获取当前总连接数
        /// </summary>
        int TotalClients { get; }

        /// <summary>
        /// 获取当前活跃连接数
        /// </summary>
        int ActiveConnections { get; }
    }
}
