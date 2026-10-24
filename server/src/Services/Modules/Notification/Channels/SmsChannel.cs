using Contracts.Modules.Notification;
using Core.Infrastructure.Sms;
using DataAccess.Database;
using Domain.Dtos.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Services.Modules.Notification.Channels
{
    public class SmsChannel : INotificationChannel
    {
        public string Name => "SMS";

        public Task<bool> SendAsync(UserMessageDto message)
        {
            return Task.FromResult(true);
        }
    }
}
