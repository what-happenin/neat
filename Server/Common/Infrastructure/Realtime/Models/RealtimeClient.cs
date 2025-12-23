using System;
using System.Threading;
using Microsoft.AspNetCore.Http;

namespace Common.Infrastructure.Realtime.Models
{
    /// <summary>
    /// 实时客户端连接信息
    /// </summary>
    public class RealtimeClient
    {
        /// <summary>
        /// 连接唯一标识符
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 关联的用户ID
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// HTTP响应对象，用于写入SSE流
        /// </summary>
        public HttpResponse Response { get; set; } = default!;

        /// <summary>
        /// 取消令牌源，用于控制连接关闭
        /// </summary>
        public CancellationTokenSource CancellationTokenSource { get; set; } = default!;
    }
}
