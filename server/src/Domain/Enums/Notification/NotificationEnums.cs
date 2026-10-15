using System.ComponentModel;

namespace Domain.Enums.Notification
{
    /// <summary>
    /// 站内信短信发送状态
    /// </summary>
    public enum SmsSendStatus
    {
        /// <summary>
        /// 未使用短信（默认）
        /// </summary>
        [Description("未使用")]
        Unused = 0,

        /// <summary>
        /// 待发送
        /// </summary>
        [Description("待发送")]
        Pending = 1,

        /// <summary>
        /// 发送成功
        /// </summary>
        [Description("发送成功")]
        Success = 2,

        /// <summary>
        /// 发送失败
        /// </summary>
        [Description("发送失败")]
        Failed = 3
    }

    /// <summary>
    /// 站内信业务类型常量（BizType 取值，用于消息与业务实体的关联跳转）
    /// </summary>
    public static class MessageBizTypes
    {
        /// <summary>
        /// 公告：由发布公告自动生成的站内信
        /// </summary>
        public const string Announcement = "ANNOUNCEMENT";
    }

    /// <summary>
    /// 通知模板类型
    /// </summary>
    public enum NotifyTemplateType
    {
        /// <summary>
        /// 邮件
        /// </summary>
        [Description("邮件")]
        Email = 1,

        /// <summary>
        /// 短信
        /// </summary>
        [Description("短信")]
        Sms = 2,

        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeChat = 3
    }

    /// <summary>
    /// 站内信类型
    /// </summary>
    public enum UserMessageType
    {
        /// <summary>
        /// 通知
        /// </summary>
        [Description("通知")]
        Notification = 1,

        /// <summary>
        /// 提醒
        /// </summary>
        [Description("提醒")]
        Remind = 2,

        /// <summary>
        /// 私信
        /// </summary>
        [Description("私信")]
        Chat = 3
    }

    /// <summary>
    /// 消息优先级
    /// </summary>
    public enum MessagePriority
    {
        [Description("普通")]
        Normal = 0,
        [Description("高")]
        High = 1,
        [Description("低")]
        Low = 2
    }

    /// <summary>
    /// 公告发布范围
    /// </summary>
    public enum AnnouncementScope
    {
        /// <summary>
        /// 全员
        /// </summary>
        [Description("全员")]
        All = 0,

        /// <summary>
        /// 指定部门
        /// </summary>
        [Description("指定部门")]
        Department = 1,

        /// <summary>
        /// 指定角色
        /// </summary>
        [Description("指定角色")]
        Role = 2
    }

    /// <summary>
    /// 公告状态
    /// </summary>
    public enum AnnouncementStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft = 0,

        /// <summary>
        /// 已发布
        /// </summary>
        [Description("已发布")]
        Published = 1,

        /// <summary>
        /// 已撤回
        /// </summary>
        [Description("已撤回")]
        Withdrawn = 2
    }
}
