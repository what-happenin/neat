using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace Common.Infrastructure.Email
{
    /// <summary>
    /// SMTP邮件发送实现
    /// </summary>
    public class SmtpEmailSender : IEmailSender
    {
        /// <summary>
        /// 发送邮件
        /// </summary>
        public async Task SendAsync(EmailOptions options, string toAddress, string subject, string body)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }
            if (options.Host == null || options.UserName == null || options.FromAddress == null)
            {
                throw new Exception("邮件发送配置不完整：Host/UserName/FromAddress 为空");
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(options.FromName, options.FromAddress));
                message.To.Add(new MailboxAddress(null, toAddress));
                message.Subject = subject;
                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                // 异步连接
                await client.ConnectAsync(options.Host, options.Port, options.UseSsl);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                // 异步认证
                await client.AuthenticateAsync(options.UserName, options.Password);
                // 异步发送
                await client.SendAsync(message);
                // 异步断开
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                var contextInfo = $"host={options.Host}, port={options.Port}, user={options.UserName}, from={options.FromAddress}, to={toAddress}";
                throw new Exception($"邮件发送失败（{contextInfo}）：{ex.Message}", ex);
            }
        }
    }
}
