using Contracts.Modules.Notification;
using Core.Infrastructure.Realtime.Abstractions;
using Core.Infrastructure.Realtime.Constants;
using Domain.Dtos.Notification;

namespace Services.Modules.Notification.Channels
{
    public class SseChannel : INotificationChannel
    {
        private readonly IRealtimeService _realtimeService;

        public string Name => "SSE";

        public SseChannel(IRealtimeService realtimeService)
        {
            _realtimeService = realtimeService;
        }

        public async Task<bool> SendAsync(UserMessageDto message)
        {
            try
            {
                // SSE 推送给指定用户
                // eventName: "notification.new"（前端实时通道监听此事件刷新未读角标；与公告联动推送的载荷结构保持一致）
                await _realtimeService.SendToUserAsync(message.UserId.ToString(), RealtimeConstants.EventNotificationNew, message);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
