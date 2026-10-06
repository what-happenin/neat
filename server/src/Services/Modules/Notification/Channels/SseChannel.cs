using Contracts.Modules.Notification;
using Core.Infrastructure.Realtime.Abstractions;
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
                // eventName: "Notification" (前端需监听此事件)
                await _realtimeService.SendToUserAsync(message.UserId.ToString(), "Notification", message);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
