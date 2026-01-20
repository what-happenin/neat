using Contracts.Notification;
using Core.Enums;
using Core.Infrastructure.Sms;
using DataAccess.Database;
using Domain.Dtos.Notification;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Services.System;

namespace Services.Notification.Channels
{
    public class SmsChannel : INotificationChannel
    {
        private readonly Func<string, ISmsSender> _smsSenderFactory;
        private readonly IDbContextFactory _contextFactory;
        private readonly IConfiguration _configuration;

        public string Name => "SMS";

        public SmsChannel(Func<string, ISmsSender> smsSenderFactory, IDbContextFactory contextFactory, IConfiguration configuration)
        {
            _smsSenderFactory = smsSenderFactory;
            _contextFactory = contextFactory;
            _configuration = configuration;
        }

        public async Task<bool> SendAsync(UserMessageDto message)
        {
            try
            {
                // 1. 获取用户手机号
                string? phoneNumber = null;
                using (var context = _contextFactory.CreateContext(WriteRoRead.Read))
                {
                    var user = await context.Set<ApplicationUser>()
                        .Where(u => u.Id == message.UserId)
                        .Select(u => new { u.PhoneNumber })
                        .FirstOrDefaultAsync();
                    
                    phoneNumber = user?.PhoneNumber;
                }

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    return false;
                }

                // 2. 获取短信配置 (假设使用阿里云)
                var provider = "Aliyun"; // TODO: 可配置
                var accessKey = _configuration[$"Sms:{provider}:AccessKeyId"];
                var secretKey = _configuration[$"Sms:{provider}:AccessKeySecret"];
                var signName = _configuration[$"Sms:{provider}:SignName"];
                var templateId = _configuration[$"Sms:{provider}:TemplateId"]; // 通用通知模板ID

                if (string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey))
                {
                    // 未配置短信服务
                    return false;
                }

                // 3. 构造发送上下文
                var smsContext = new SmsSenderContext
                {
                    ProviderName = provider,
                    AccessKey = accessKey,
                    SecretKey = secretKey,
                    SignName = signName ?? "默认签名",
                    TemplateId = templateId ?? "SMS_123456789", // 示例模板ID
                    PhoneNumbers = phoneNumber,
                    TemplateParams = global::System.Text.Json.JsonSerializer.Serialize(new { content = message.Title }) // 假设模板有个 content 参数
                };

                // 4. 发送短信
                var sender = _smsSenderFactory(provider);
                await sender.SendAsync(smsContext);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
