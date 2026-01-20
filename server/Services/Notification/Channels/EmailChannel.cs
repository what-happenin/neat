using Contracts.Notification;
using Core.Enums;
using Core.Infrastructure.Email;
using DataAccess.Database;
using Domain.Dtos.Notification;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Services.System;

namespace Services.Notification.Channels
{
    public class EmailChannel : INotificationChannel
    {
        private readonly IEmailSender _emailSender;
        private readonly IDbContextFactory _contextFactory;
        private readonly IConfiguration _configuration;

        public string Name => "Email";

        public EmailChannel(IEmailSender emailSender, IDbContextFactory contextFactory, IConfiguration configuration)
        {
            _emailSender = emailSender;
            _contextFactory = contextFactory;
            _configuration = configuration;
        }

        public async Task<bool> SendAsync(UserMessageDto message)
        {
            try
            {
                // 1. 获取用户邮箱
                string? email = null;
                using (var context = _contextFactory.CreateContext(WriteRoRead.Read))
                {
                    // 仅查询需要的字段
                    var user = await context.Set<ApplicationUser>()
                        .Where(u => u.Id == message.UserId)
                        .Select(u => new { u.Email })
                        .FirstOrDefaultAsync();
                    
                    email = user?.Email;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    return false; // 用户无邮箱，视为跳过
                }

                // 2. 构建邮件配置
                var options = new EmailOptions
                {
                    Host = _configuration["Email:Host"],
                    Port = int.TryParse(_configuration["Email:Port"], out var port) ? port : 25,
                    UseSsl = bool.TryParse(_configuration["Email:UseSsl"], out var ssl) ? ssl : false,
                    UserName = _configuration["Email:UserName"],
                    Password = _configuration["Email:Password"],
                    FromName = _configuration["Email:FromName"],
                    FromAddress = _configuration["Email:FromAddress"]
                };

                // 3. 发送邮件
                await _emailSender.SendAsync(options, email, message.Title, message.Content);
                return true;
            }
            catch
            {
                // 发送失败不应中断主流程
                return false;
            }
        }
    }
}
