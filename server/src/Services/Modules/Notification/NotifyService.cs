using AutoMapper;
using Contracts.Modules.Notification;
using Core.Infrastructure.Email;
using Core.Infrastructure.Sms;
using Domain.Dtos.Notification;
using Domain.Enums.Notification;

namespace Services.Modules.Notification
{
    /// <summary>
    /// 统一通知服务实现
    /// [聚合服务] 负责协调站内信、公告及外部通知渠道 (Email/SMS/SSE)
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于基础层，禁止引用 L1 业务模块 (Course, Order)
    /// 2. 这是通知模块的顶层入口，禁止被 UserMessageService 等底层服务反向引用（防止循环依赖）
    /// 3. 如果需要业务数据，请通过参数传入或使用 IContentProvider 接口
    /// </remarks>
    public class NotifyService : INotifyService
    {
        private readonly IUserMessageService _userMessageService;
        private readonly IAnnouncementService _announcementService;
        private readonly IEnumerable<INotificationChannel> _channels;
        private readonly ISmsSender _smsSender;
        private readonly IEmailSender _emailSender;
        private readonly IMapper _mapper;

        public NotifyService(
            IUserMessageService userMessageService,
            IAnnouncementService announcementService,
            IEnumerable<INotificationChannel> channels,
            ISmsSender smsSender,
            IEmailSender emailSender,
            IMapper mapper)
        {
            _userMessageService = userMessageService;
            _announcementService = announcementService;
            _channels = channels;
            _smsSender = smsSender;
            _emailSender = emailSender;
            _mapper = mapper;
        }

        public async Task SendMessageAsync(UserMessageReqDto input)
        {
            // 1. 保存站内信
            var entity = await _userMessageService.AddAsync(input);
            var dto = _mapper.Map<UserMessageDto>(entity);

            // 2. 异步分发到其他通道
            foreach (var channel in _channels)
            {
                try
                {
                    // TODO: 根据用户设置或系统配置判断是否启用该通道
                    await channel.SendAsync(dto);
                }
                catch
                {
                    // 忽略发送失败，避免影响主流程
                    // TODO: 记录日志
                }
            }
        }

        public async Task PublishAnnouncementAsync(AnnouncementReqDto input)
        {
            // 确保状态为已发布
            input.Status = AnnouncementStatus.Published;
            input.PubTime = DateTime.Now;

            await _announcementService.AddAsync(input);

            // 公告一般不需要推送到个人通道，除非是 SSE 广播
            // 这里可以筛选 SSE 通道进行广播
            var sseChannel = _channels.FirstOrDefault(static c => c.Name == "SSE");
            if (sseChannel != null)
            {
                // 构造一个系统消息用于广播? 或者 SSE 通道支持特定的广播方法
                // 这里暂时留空，后续实现 SSE 时完善
            }
        }

        public async Task WithdrawAnnouncementAsync(long id)
        {
            await _announcementService.ChangeStatusAsync(id, AnnouncementStatus.Withdrawn);
        }

        public async Task<string> SendSmsAsync(SmsSenderContext context)
        {
            // 统一短信发送契约：转交 ISmsSender（Aliyun / Tencent 提供方由 DI 决定，未配置签名或密钥时由提供方抛明确错误）
            return await _smsSender.SendAsync(context);
        }

        public async Task SendEmailAsync(EmailOptions options, string toAddress, string title, string content)
        {
            // 统一邮件发送契约：直发指定收件人（验证码等场景），不依赖 UserMessage 落库
            await _emailSender.SendAsync(options, toAddress, title, content);
        }
    }
}
