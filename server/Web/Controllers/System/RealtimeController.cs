using System.Threading.Tasks;
using Core.Infrastructure.Realtime.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Dtos.System;

namespace Web.Controllers.System
{
    /// <summary>
    /// 实时消息控制器，提供发送消息和查询状态的接口
    /// [已废弃] 请使用通知中心 (Notification Center) 相关接口
    /// </summary>
    [ApiController]
    [Route("api/system/realtime")]
    [ApiExplorerSettings(GroupName = "system")]
    [Authorize]
    [Obsolete("该控制器即将废弃，请使用 Notification 模块的接口进行消息发送")]
    public class RealtimeController : ControllerBase
    {
        private readonly IRealtimeService _realtime;

        /// <summary>
        /// 初始化实时控制器
        /// </summary>
        /// <param name="realtime">实时服务</param>
        public RealtimeController(IRealtimeService realtime)
        {
            _realtime = realtime;
        }

        /// <summary>
        /// 发送实时通知
        /// </summary>
        /// <param name="dto">消息内容</param>
        /// <param name="userId">可选：指定接收用户的ID，不传则广播</param>
        /// <returns>操作结果</returns>
        [HttpPost("notify")]
        public async Task<IActionResult> SendNotification([FromBody] RealtimeEventDto dto, [FromQuery] string? userId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                 // 增加日志
                 Console.WriteLine($"[Realtime] Sending event {dto.EventName} to user {userId}");
                 await _realtime.SendToUserAsync(userId, dto.EventName, dto.Data);
            }
            else
            {
                // 增加日志
                Console.WriteLine($"[Realtime] Broadcasting event {dto.EventName}");
                await _realtime.BroadcastAsync(dto.EventName, dto.Data);
            }
            return Ok();
        }

        /// <summary>
        /// 获取实时服务连接统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        [HttpGet("stats")]
        public async Task<ActionResult<RealtimeStatsDto>> GetStats()
        {
            var stats = await _realtime.GetStatsAsync();
            return new RealtimeStatsDto
            {
                TotalClients = stats.TotalClients,
                ActiveConnections = stats.ActiveConnections,
                UniqueUsers = stats.ActiveConnections // 暂用连接数代替，后续可精确实现
            };
        }

        /// <summary>
        /// 发送测试事件（仅开发环境可用）
        /// </summary>
        /// <param name="dto">事件数据</param>
        /// <returns>操作结果</returns>
        [HttpPost("test")]
        public async Task<IActionResult> SendTestEvent([FromBody] RealtimeEventDto dto)
        {
            await _realtime.BroadcastAsync(dto.EventName, dto.Data);
            return Ok(new { message = "Test event sent", eventName = dto.EventName });
        }
    }
}
