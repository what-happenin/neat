using System.ComponentModel;

namespace Domain.Enums.Notification
{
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
