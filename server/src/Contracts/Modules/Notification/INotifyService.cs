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
    }
}
