using Domain.Dtos.Notification;

namespace Contracts.Modules.Notification
{
    /// <summary>
    /// 通知通道接口
    /// </summary>
    public interface INotificationChannel
    {
        /// <summary>
        /// 通道名称 (如 Email, SMS)
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 发送通知
        /// </summary>
        /// <param name="message">消息内容</param>
        /// <returns>是否成功</returns>
        Task<bool> SendAsync(UserMessageDto message);
    }
}
