using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Common.Infrastructure.Realtime.Services
{
    /// <summary>
    /// 基于Server-Sent Events (SSE) 的实时通道实现
    /// </summary>
    public class SseChannel : IRealtimeChannel
    {
        // 使用线程安全的字典存储客户端连接
        private readonly ConcurrentDictionary<string, RealtimeClient> _clients = new();
        private readonly ILogger<SseChannel> _logger;

        /// <summary>
        /// 初始化 SSE 通道
        /// </summary>
        /// <param name="logger">日志记录器</param>
        public SseChannel(ILogger<SseChannel> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 获取当前总连接数
        /// </summary>
        public int TotalClients => _clients.Count;

        /// <summary>
        /// 获取当前活跃连接数
        /// </summary>
        public int ActiveConnections => _clients.Count;

        /// <summary>
        /// 添加新的客户端连接
        /// </summary>
        /// <param name="client">客户端连接对象</param>
        /// <returns>异步任务</returns>
        public async Task AddClientAsync(RealtimeClient client)
        {
            _clients[client.Id] = client;
            _logger.LogInformation("Client connected: {ClientId} (User: {UserId})", 
                client.Id, client.UserId);
            await Task.CompletedTask;
        }

        /// <summary>
        /// 移除并断开客户端连接
        /// </summary>
        /// <param name="clientId">客户端ID</param>
        /// <returns>异步任务</returns>
        public async Task RemoveClientAsync(string clientId)
        {
            if (_clients.TryRemove(clientId, out var client))
            {
                client.CancellationTokenSource.Cancel();
                _logger.LogInformation("Client disconnected: {ClientId}", clientId);
            }
            await Task.CompletedTask;
        }

        /// <summary>
        /// 发布事件给符合条件的所有客户端
        /// </summary>
        /// <param name="event">要发布的事件</param>
        /// <returns>异步任务</returns>
        public async Task PublishAsync(RealtimeEvent @event)
        {
            // 筛选目标客户端
            var targetClients = _clients.Values
                .Where(c => ShouldReceiveEvent(c, @event))
                .ToList();

            foreach (var client in targetClients)
            {
                try
                {
                    // 构造 SSE 格式消息
                    // 格式规范:
                    // event: {eventName}\n
                    // id: {eventId}\n
                    // data: {json_data}\n\n
                    var message = $"event: {@event.EventName}\n" +
                                 $"id: {@event.EventId}\n" +
                                 $"data: {JsonSerializer.Serialize(@event.Data)}\n\n";
                    
                    // 写入响应流并刷新
                    await client.Response.WriteAsync(message);
                    await client.Response.Body.FlushAsync();
                }
                catch (Exception ex)
                {
                    // 发送失败时移除该客户端
                    _logger.LogError(ex, "Error sending message to client {ClientId}", client.Id);
                    await RemoveClientAsync(client.Id);
                }
            }
        }

        /// <summary>
        /// 判断客户端是否应该接收该事件
        /// </summary>
        /// <param name="client">客户端连接</param>
        /// <param name="event">事件对象</param>
        /// <returns>如果应该接收则返回 true，否则返回 false</returns>
        private bool ShouldReceiveEvent(RealtimeClient client, RealtimeEvent @event)
        {
            // 如果事件指定了用户ID，则只发送给该用户
            if (@event.Tags.TryGetValue("userId", out var targetUserId))
            {
                return client.UserId == targetUserId;
            }
            // 默认广播给所有用户
            return true;
        }
    }
}
