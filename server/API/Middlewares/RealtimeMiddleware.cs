using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Models;
using Common.Infrastructure.Realtime.Services;
using Microsoft.AspNetCore.Http;

namespace API.Middlewares
{
    /// <summary>
    /// 实时通信中间件，用于处理 SSE (Server-Sent Events) 连接请求
    /// </summary>
    public class RealtimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IRealtimeChannel _channel;
        private readonly IConnectionLimiter _limiter;

        /// <summary>
        /// 初始化实时中间件
        /// </summary>
        /// <param name="next">请求委托</param>
        /// <param name="channel">实时通道</param>
        /// <param name="limiter">连接限制器</param>
        public RealtimeMiddleware(RequestDelegate next, IRealtimeChannel channel, IConnectionLimiter limiter)
        {
            _next = next;
            _channel = channel;
            _limiter = limiter;
        }

        /// <summary>
        /// 处理 HTTP 请求
        /// </summary>
        /// <param name="context">HTTP 上下文</param>
        /// <returns>异步任务</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (IsSseRequest(context))
            {
                await HandleSseRequestAsync(context);
                return;
            }
            await _next(context);
        }

        /// <summary>
        /// 判断是否为 SSE 连接请求
        /// </summary>
        /// <param name="context">HTTP 上下文</param>
        /// <returns>如果是 SSE 请求则返回 true</returns>
        private bool IsSseRequest(HttpContext context)
        {
            // 检查路径是否为连接端点，且请求头 Accept 是否为 text/event-stream
            return context.Request.Path.StartsWithSegments("/api/realtime/connect") &&
                   string.Equals(context.Request.Headers["Accept"], "text/event-stream", 
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 处理 SSE 连接请求
        /// </summary>
        /// <param name="context">HTTP 上下文</param>
        /// <returns>异步任务</returns>
        private async Task HandleSseRequestAsync(HttpContext context)
        {
            // 获取当前认证用户的 ID
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            // 如果未认证，尝试从 Query 参数获取 client_id (用于匿名用户或特殊客户端)
            if (string.IsNullOrEmpty(userId))
            {
                userId = context.Request.Query["client_id"];
            }

            if (string.IsNullOrEmpty(userId))
            {
                context.Response.StatusCode = 401;
                return;
            }

            // 检查连接限制
            if (!_limiter.CanConnect(userId))
            {
                context.Response.StatusCode = 429; // Too Many Requests
                await context.Response.WriteAsync("Too many connections");
                return;
            }

            // 设置 SSE 响应头
            context.Response.Headers.Append("Content-Type", "text/event-stream");
            context.Response.Headers.Append("Cache-Control", "no-cache");
            context.Response.Headers.Append("Connection", "keep-alive");

            // 创建客户端连接对象
            var client = new RealtimeClient
            {
                Id = Guid.NewGuid().ToString("N"),
                UserId = userId,
                Response = context.Response,
                CancellationTokenSource = new CancellationTokenSource()
            };

            // 注册到通道
            await _channel.AddClientAsync(client);
            _limiter.IncrementUserConnections(userId);

            try
            {
                // 保持连接打开，直到客户端断开或服务端关闭
                while (!context.RequestAborted.IsCancellationRequested && !client.CancellationTokenSource.Token.IsCancellationRequested)
                {
                    // 每30秒发送一次心跳包，防止连接超时
                    await Task.Delay(TimeSpan.FromSeconds(30), context.RequestAborted);
                    await context.Response.WriteAsync(": heartbeat\n\n");
                    await context.Response.Body.FlushAsync();
                }
            }
            catch (OperationCanceledException)
            {
                // 客户端断开连接，属于正常情况，忽略异常
            }
            finally
            {
                // 清理连接
                await _channel.RemoveClientAsync(client.Id);
                _limiter.DecrementUserConnections(userId);
            }
        }
    }
}
