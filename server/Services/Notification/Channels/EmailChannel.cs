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
    public class EmailChannel(IEmailSender emailSender, AppDbContext context, IConfiguration configuration) : INotificationChannel
    {
        private readonly IEmailSender _emailSender = emailSender;
        private readonly AppDbContext _context = context;
        private readonly IConfiguration _configuration = configuration;

        public string Name => "Email";

        public async Task<bool> SendAsync(UserMessageDto message)
        {
            try
            {
                // 1. 获取用户邮箱
                string? email = null;
                // 仅查询需要的字段
                var user = await _context.Set<ApplicationUser>()
                    .Where(u => u.Id == message.UserId)
                    .Select(u => new { u.Email })
                    .FirstOrDefaultAsync();
                
                email = user?.Email;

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
