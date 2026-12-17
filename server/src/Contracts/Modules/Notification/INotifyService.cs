using Core.Infrastructure.Email;
using Core.Infrastructure.Sms;
using Domain.Dtos.Notification;

namespace Contracts.Modules.Notification
{
    /// <summary>
    /// 统一通知服务接口
    /// </summary>
    public interface INotifyService
    {
        /// <summary>
        /// 发送站内信 (自动根据配置分发到各渠道)
        /// </summary>
        /// <param name="input">消息内容</param>
        /// <returns></returns>
        Task SendMessageAsync(UserMessageReqDto input);

        /// <summary>
        /// 发布公告
        /// </summary>
        /// <param name="input">公告内容</param>
        /// <returns></returns>
        Task PublishAnnouncementAsync(AnnouncementReqDto input);

        /// <summary>
        /// 撤回公告
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <returns></returns>
        Task WithdrawAnnouncementAsync(long id);

        /// <summary>
        /// 发送短信（统一发送契约；验证码等直发场景）
        /// </summary>
        /// <param name="context">短信发送上下文（手机号/签名/模板/参数）</param>
        /// <returns>提供方 RequestId</returns>
        Task<string> SendSmsAsync(SmsSenderContext context);

        /// <summary>
        /// 发送邮件（统一发送契约；验证码等直发指定收件人场景）
        /// </summary>
        /// <param name="options">邮件 SMTP 配置</param>
        /// <param name="toAddress">收件人地址</param>
        /// <param name="title">邮件标题</param>
        /// <param name="content">邮件内容（支持 HTML）</param>
        /// <returns></returns>
        Task SendEmailAsync(EmailOptions options, string toAddress, string title, string content);
    }
}
