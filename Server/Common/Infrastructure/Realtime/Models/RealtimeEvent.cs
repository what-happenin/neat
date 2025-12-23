using System;
using System.Collections.Generic;

namespace Common.Infrastructure.Realtime.Models
{
    /// <summary>
    /// 实时事件模型
    /// </summary>
    public class RealtimeEvent
    {
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EventName { get; set; } = string.Empty;

        /// <summary>
        /// 事件唯一标识符，默认生成新的UUID
        /// </summary>
        public string EventId { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// 事件携带的数据载荷
        /// </summary>
        public object Data { get; set; } = new();

        /// <summary>
        /// 事件产生的时间戳（UTC）
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 事件标签集合，用于筛选目标用户等
        /// </summary>
        public Dictionary<string, string> Tags { get; set; } = new();
    }
}
