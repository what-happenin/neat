using System;

namespace Common.Constants
{
    public partial class Permissions
    {
        public static class Member
        {
            public const string Root = "member:root:view";
            
            public static class Manage
            {
                 public const string View = "member:manage:view";
            }

            public static class Log
            {
                 public const string View = "member:log:view";
            }

            public static class Settings
            {
                 public const string View = "member:settings:view";
            }
            
            public static class Config
            {
                 public const string View = "member:config:view";
            }

            public static class NotifyTemplate
            {
                public const string View = "member:template:view";
                public const string Add = "member:template:add";
                public const string Edit = "member:template:edit";
                public const string Delete = "member:template:delete";
            }

            public static class Setting
            {
                public const string View = "member:setting:view";
                public const string Edit = "member:setting:edit";
            }

            public static class MemberInfo
            {
                public const string View = "member:info:view";
                public const string Add = "member:info:add";
                public const string Edit = "member:info:edit";
                public const string Delete = "member:info:delete";
                public const string Audit = "member:info:audit";
            }

            public static class Group
            {
                public const string View = "member:group:view";
                public const string Add = "member:group:add";
                public const string Edit = "member:group:edit";
                public const string Delete = "member:group:delete";
            }

            public static class Message
            {
                public const string View = "member:message:view";
                public const string Add = "member:message:add";
                public const string Edit = "member:message:edit";
                public const string Delete = "member:message:delete";
            }

            public static class Attach
            {
                public const string View = "member:attach:view";
                public const string Delete = "member:attach:delete";
            }

            public static class Recharge
            {
                public const string View = "member:recharge:view";
                public const string Add = "member:recharge:add";
                public const string Audit = "member:recharge:audit";
                public const string Delete = "member:recharge:delete";
            }
            
            public static class Balance
            {
                public const string View = "member:balance:view";
                public const string Add = "member:balance:add"; // 充值/扣款
                public const string Delete = "member:balance:delete";
            }
            
            public static class Point
            {
                public const string View = "member:point:view";
                public const string Add = "member:point:add"; // 积分调整
                public const string Delete = "member:point:delete";
            }
        }
    }
}
