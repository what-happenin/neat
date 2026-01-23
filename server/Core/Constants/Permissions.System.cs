using System;

namespace Core.Constants
{
    public partial class Permissions
    {
        public static class System
        {
            public const string Root = "system:root";
            
            public static class Identity
            {
                public const string View = "system:identity:view";
            }

            public static class Feature
            {
                public const string View = "system:feature:view";
            }

            public static class User
            {
                public const string View = "system:user:view";
                public const string Add = "system:user:add";
                public const string Edit = "system:user:edit";
                public const string Delete = "system:user:delete";
                public const string ResetPwd = "system:user:reset_pwd";
            }
            
            public static class Role
            {
                public const string View = "system:role:view";
                public const string Add = "system:role:add";
                public const string Edit = "system:role:edit";
                public const string Delete = "system:role:delete";
                public const string Auth = "system:role:auth";
            }

            public static class Menu
            {
                public const string View = "system:menu:view";
                public const string Add = "system:menu:add";
                public const string Edit = "system:menu:edit";
                public const string Delete = "system:menu:delete";
            }
            
            public static class Org
            {
                public const string View = "system:org:view";
                public const string Add = "system:org:add";
                public const string Edit = "system:org:edit";
                public const string Delete = "system:org:delete";
            }

            public static class Log
            {
                public const string View = "system:log:view";
                public const string Delete = "system:log:delete"; // 通常只有查看和删除
            }

            public static class Site
            {
                public const string View = "system:site:view";
                public const string Config = "system:site:config";
                public const string Add = "system:site:add";
                public const string Edit = "system:site:edit";
                public const string Delete = "system:site:delete";
            }

            public static class Channel
            {
                public const string View = "system:channel:view";
                public const string Add = "system:channel:add";
                public const string Edit = "system:channel:edit";
                public const string Delete = "system:channel:delete";
            }

            public static class SiteMenu
            {
                public const string View = "system:sitemenu:view";
                public const string Add = "system:sitemenu:add";
                public const string Edit = "system:sitemenu:edit";
                public const string Delete = "system:sitemenu:delete";
            }

            public static class Area
            {
                public const string View = "system:area:view";
                public const string Add = "system:area:add";
                public const string Edit = "system:area:edit";
                public const string Delete = "system:area:delete";
            }

            public static class Jobs
            {
                public const string View = "system:jobs:view";
                public const string Add = "system:jobs:add";
                public const string Edit = "system:jobs:edit";
                public const string Delete = "system:jobs:delete";
            }

            public static class FileAsset
            {
                public const string View = "system:file:view";
                public const string Delete = "system:file:delete";
            }

            public static class SysApp
            {
                public const string View = "system:app:view";
                public const string Add = "system:app:add";
                public const string Edit = "system:app:edit";
                public const string Delete = "system:app:delete";
            }

            public static class DevTool
            {
                public const string View = "system:devtool:view";
                public const string CodeGen = "system:devtool:codegen";
            }

            public static class Payment
            {
                public const string View = "system:payment:view";
                public const string Add = "system:payment:add";
                public const string Edit = "system:payment:edit";
                public const string Delete = "system:payment:delete";
            }

            public static class OAuth
            {
                public const string View = "system:oauth:view";
                public const string Add = "system:oauth:add";
                public const string Edit = "system:oauth:edit";
                public const string Delete = "system:oauth:delete";
            }
            
            public static class NotifyTemplate
            {
                public const string View = "system:notifytemplate:view";
                public const string Add = "system:notifytemplate:add";
                public const string Edit = "system:notifytemplate:edit";
                public const string Delete = "system:notifytemplate:delete";
            }

            public static class Announcement
            {
                public const string View = "system:announcement:view";
                public const string Add = "system:announcement:add";
                public const string Edit = "system:announcement:edit";
                public const string Delete = "system:announcement:delete";
            }

            public static class UserMessage
            {
                public const string View = "system:usermessage:view";
                public const string Delete = "system:usermessage:delete";
                public const string Send = "system:usermessage:send";
                public const string Edit = "system:usermessage:edit";
            }
            
            public static class Setting
            {
                public const string View = "system:setting:view";
                public const string Edit = "system:setting:edit";
            }
        }
    }
}
