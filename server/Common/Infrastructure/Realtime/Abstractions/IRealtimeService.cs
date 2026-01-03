using System.Threading.Tasks;
using Common.Infrastructure.Realtime.Models;

namespace Common.Infrastructure.Realtime.Abstractions
{
    /// <summary>
    /// 实时服务接口，提供发送和广播事件的功能
    /// </summary>
    public interface IRealtimeService
    {
        /// <summary>
        /// 发送事件给指定用户
        /// </summary>
        /// <param name="userId">目标用户ID</param>
        /// <param name="eventName">事件名称</param>
        /// <param name="data">事件数据</param>
        /// <returns>异步任务</returns>
        Task SendToUserAsync(string userId, string eventName, object data);
        
        /// <summary>
        /// 发送事件给所有在线用户（广播）
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="data">事件数据</param>
        /// <returns>异步任务</returns>
        Task BroadcastAsync(string eventName, object data);
        
        /// <summary>
        /// 获取实时连接统计信息
        /// </summary>
        /// <returns>统计信息对象</returns>
        Task<RealtimeStats> GetStatsAsync();
    }
}
