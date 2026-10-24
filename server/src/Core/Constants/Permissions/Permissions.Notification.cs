namespace Core.Constants
{
    public partial class Permissions
    {
        /// <summary>
        /// Notification 保留域：公告/用户消息/通知模板。前缀域段与实体所在域对齐。
        /// </summary>
        public static partial class Notification
        {
            public static class Announcement
            {
                public const string View = "notification:announcement:view";
                public const string Add = "notification:announcement:add";
                public const string Edit = "notification:announcement:edit";
                public const string Delete = "notification:announcement:delete";
            }

            public static class UserMessage
            {
                public const string View = "notification:user_message:view";
                public const string Add = "notification:user_message:add";
                public const string Edit = "notification:user_message:edit";
                public const string Delete = "notification:user_message:delete";
                public const string Send = "notification:user_message:send";
            }

            public static class NotifyTemplate
            {
                public const string View = "notification:notify_template:view";
                public const string Add = "notification:notify_template:add";
                public const string Edit = "notification:notify_template:edit";
                public const string Delete = "notification:notify_template:delete";
            }
        }
    }
}