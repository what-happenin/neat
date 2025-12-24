using System.Threading.Tasks;

namespace Common.Infrastructure.Email
{
    /// <summary>
    /// 邮件发送接口
    /// </summary>
    public interface IEmailSender
    {
        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="options">配置选项</param>
        /// <param name="toAddress">收件人地址</param>
        /// <param name="subject">邮件标题</param>
        /// <param name="body">邮件内容（支持HTML）</param>
        /// <returns></returns>
        Task SendAsync(EmailOptions options, string toAddress, string subject, string body);
    }
}
