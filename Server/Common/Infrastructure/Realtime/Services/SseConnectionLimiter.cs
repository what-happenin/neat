using System;
using System.Collections.Concurrent;

namespace Common.Infrastructure.Realtime.Services
{
    /// <summary>
    /// 连接限制器接口
    /// </summary>
    public interface IConnectionLimiter
    {
        /// <summary>
        /// 检查用户是否允许建立新连接
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>是否允许</returns>
        bool CanConnect(string userId);

        /// <summary>
        /// 增加用户连接计数
        /// </summary>
        /// <param name="userId">用户ID</param>
        void IncrementUserConnections(string userId);

        /// <summary>
        /// 减少用户连接计数
        /// </summary>
        /// <param name="userId">用户ID</param>
        void DecrementUserConnections(string userId);
    }

    /// <summary>
    /// SSE连接限制器实现
    /// </summary>
    public class SseConnectionLimiter : IConnectionLimiter
    {
        private readonly ConcurrentDictionary<string, int> _userConnections = new();
        private readonly int _maxConnectionsPerUser = 5;

        /// <summary>
        /// 检查用户是否允许建立新连接
        /// </summary>
        public bool CanConnect(string userId)
        {
            var current = _userConnections.GetOrAdd(userId, 0);
            return current < _maxConnectionsPerUser;
        }

        /// <summary>
        /// 增加用户连接计数
        /// </summary>
        public void IncrementUserConnections(string userId)
        {
            _userConnections.AddOrUpdate(userId, 1, (_, current) => current + 1);
        }

        /// <summary>
        /// 减少用户连接计数
        /// </summary>
        public void DecrementUserConnections(string userId)
        {
            _userConnections.AddOrUpdate(userId, 0, (_, current) => Math.Max(0, current - 1));
        }
    }
}
