using System.Threading.Tasks;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Models;
using Microsoft.Extensions.Logging;

namespace Common.Infrastructure.Realtime.Services
{
    /// <summary>
    /// 实时服务实现类，封装具体的事件发送逻辑
    /// </summary>
    public class RealtimeService : IRealtimeService
    {
        private readonly IRealtimeChannel _channel;
        private readonly ILogger<RealtimeService> _logger;

        /// <summary>
        /// 初始化实时服务
        /// </summary>
        /// <param name="channel">实时通道</param>
        /// <param name="logger">日志记录器</param>
        public RealtimeService(IRealtimeChannel channel, ILogger<RealtimeService> logger)
        {
            _channel = channel;
            _logger = logger;
        }

        /// <summary>
        /// 发送事件给指定用户
        /// </summary>
        /// <param name="userId">目标用户ID</param>
        /// <param name="eventName">事件名称</param>
        /// <param name="data">事件数据</param>
        /// <returns>异步任务</returns>
        public async Task SendToUserAsync(string userId, string eventName, object data)
        {
            var @event = new RealtimeEvent
            {
                EventName = eventName,
                Data = data,
                Tags = { ["userId"] = userId }
            };
            
            _logger.LogDebug("Sending {EventName} to user {UserId}", eventName, userId);
            await _channel.PublishAsync(@event);
        }

        /// <summary>
        /// 广播事件给所有在线用户
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="data">事件数据</param>
        /// <returns>异步任务</returns>
        public async Task BroadcastAsync(string eventName, object data)
        {
            var @event = new RealtimeEvent
            {
                EventName = eventName,
                Data = data
            };
            
            _logger.LogDebug("Broadcasting {EventName} to all clients", eventName);
            await _channel.PublishAsync(@event);
        }

        /// <summary>
        /// 获取实时连接统计信息
        /// </summary>
        /// <returns>统计信息对象</returns>
        public async Task<RealtimeStats> GetStatsAsync()
        {
            return await Task.FromResult(new RealtimeStats
            {
                TotalClients = _channel.TotalClients,
                ActiveConnections = _channel.ActiveConnections
            });
        }
    }
}
