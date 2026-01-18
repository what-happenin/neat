namespace Common.Constants
{
    /// <summary>
    /// 权限资源常量定义
    /// </summary>
    public static class Permissions
    {
        #region New RBAC Permission Keys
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

            public static class OpenApi
            {
                public const string View = "system:app:view";
                public const string Add = "system:app:add";
                public const string Edit = "system:app:edit";
                public const string Delete = "system:app:delete";
            }

            public static class DevTool
            {
                public const string View = "system:devtool:view";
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
            
            public static class Setting
            {
                public const string View = "system:setting:view";
                public const string Edit = "system:setting:edit";
            }
        }
        
        public static class Article
        {
            /// <summary>
            /// 动态权限模板 (用于控制器)
            /// </summary>
            public static class Dynamic
            {
                public const string View = "article:channel_{channelId}:view";
                public const string Add = "article:channel_{channelId}:add";
                public const string Edit = "article:channel_{channelId}:edit";
                public const string Delete = "article:channel_{channelId}:delete";
                public const string Audit = "article:channel_{channelId}:audit";
            }

            public static class News
            {
                public const string View = "article:channel_1:view";
                public const string Add = "article:channel_1:add";
                public const string Edit = "article:channel_1:edit";
                public const string Delete = "article:channel_1:delete";
                public const string Audit = "article:channel_1:audit";
                
                public static class Category {
                     public const string View = "article:channel_1:cat:view";
                     public const string Edit = "article:channel_1:cat:edit";
                }
                public static class Label {
                     public const string View = "article:channel_1:label:view";
                     public const string Edit = "article:channel_1:label:edit";
                }
                public static class Comment {
                     public const string View = "article:channel_1:comment:view";
                }
                public static class Contribute {
                     public const string View = "article:channel_1:contribute:view";
                     public const string Edit = "article:channel_1:contribute:edit";
                }
            }

            public static class Photo
            {
                public const string View = "article:channel_2:view";
                public const string Add = "article:channel_2:add";
                public const string Edit = "article:channel_2:edit";
                public const string Delete = "article:channel_2:delete";
                public const string Audit = "article:channel_2:audit";
                
                public static class Category {
                     public const string View = "article:channel_2:cat:view";
                     public const string Edit = "article:channel_2:cat:edit";
                }
                public static class Label {
                     public const string View = "article:channel_2:label:view";
                     public const string Edit = "article:channel_2:label:edit";
                }
                public static class Comment {
                     public const string View = "article:channel_2:comment:view";
                }
                public static class Contribute {
                     public const string View = "article:channel_2:contribute:view";
                     public const string Edit = "article:channel_2:contribute:edit";
                }
            }

            public static class Video
            {
                public const string View = "article:channel_3:view";
                public const string Add = "article:channel_3:add";
                public const string Edit = "article:channel_3:edit";
                public const string Delete = "article:channel_3:delete";
                public const string Audit = "article:channel_3:audit";
                
                public static class Category {
                     public const string View = "article:channel_3:cat:view";
                     public const string Edit = "article:channel_3:cat:edit";
                }
                public static class Label {
                     public const string View = "article:channel_3:label:view";
                     public const string Edit = "article:channel_3:label:edit";
                }
                public static class Comment {
                     public const string View = "article:channel_3:comment:view";
                }
                public static class Contribute {
                     public const string View = "article:channel_3:contribute:view";
                     public const string Edit = "article:channel_3:contribute:edit";
                }
            }

            public static class Down
            {
                public const string View = "article:channel_4:view";
                public const string Add = "article:channel_4:add";
                public const string Edit = "article:channel_4:edit";
                public const string Delete = "article:channel_4:delete";
                public const string Audit = "article:channel_4:audit";
                
                public static class Category {
                     public const string View = "article:channel_4:cat:view";
                     public const string Edit = "article:channel_4:cat:edit";
                }
                public static class Label {
                     public const string View = "article:channel_4:label:view";
                     public const string Edit = "article:channel_4:label:edit";
                }
                public static class Comment {
                     public const string View = "article:channel_4:comment:view";
                }
                public static class Contribute {
                     public const string View = "article:channel_4:contribute:view";
                     public const string Edit = "article:channel_4:contribute:edit";
                }
            }

            // Legacy Base (kept for compatibility if needed, but discouraged)
            public static class Base
            {
                public const string View = "article:view";
                public const string Add = "article:add";
                public const string Edit = "article:edit";
                public const string Delete = "article:delete";
                public const string Audit = "article:audit";
            }
             
             public static class Category
             {
                 // Dynamic Template for Category
                 public const string View = "article:channel_{channelId}:cat:view";
                 public const string Add = "article:channel_{channelId}:cat:add";
                 public const string Edit = "article:channel_{channelId}:cat:edit";
                 public const string Delete = "article:channel_{channelId}:cat:delete";
             }
             
             public static class Label
             {
                 public const string View = "article:channel_{channelId}:label:view";
                 public const string Add = "article:channel_{channelId}:label:add";
                 public const string Edit = "article:channel_{channelId}:label:edit";
                 public const string Delete = "article:channel_{channelId}:label:delete";
             }
             
             public static class Comment
             {
                 public const string View = "article:channel_{channelId}:comment:view";
                 public const string Delete = "article:channel_{channelId}:comment:delete";
                 public const string Audit = "article:channel_{channelId}:comment:audit";
                 public const string Edit = "article:channel_{channelId}:comment:edit";
             }
             
             public static class Contribute
             {
                 public const string View = "article:channel_{channelId}:contribute:view";
                 public const string Audit = "article:channel_{channelId}:contribute:audit";
                 public const string Edit = "article:channel_{channelId}:contribute:edit";
                 public const string Add = "article:channel_{channelId}:contribute:add";
                 public const string Delete = "article:channel_{channelId}:contribute:delete";
             }
        }
        
        public static class Learning
        {
            public const string Root = "learning:root:view";

            public static class Course
            {
                 public const string View = "learning:course:view";
                 public const string Add = "learning:course:add";
                 public const string Edit = "learning:course:edit";
                 public const string Delete = "learning:course:delete";
            }
            
            public static class Category
            {
                 public const string View = "learning:category:view";
                 public const string Add = "learning:category:add";
                 public const string Edit = "learning:category:edit";
                 public const string Delete = "learning:category:delete";
            }
            
            public static class Chapter
            {
                 public const string View = "learning:chapter:view";
                 public const string Add = "learning:chapter:add";
                 public const string Edit = "learning:chapter:edit";
                 public const string Delete = "learning:chapter:delete";
            }
            
            public static class Resource
            {
                 public const string View = "learning:resource:view";
                 public const string Add = "learning:resource:add";
                 public const string Edit = "learning:resource:edit";
                 public const string Delete = "learning:resource:delete";
            }

            public static class Content
            {
                 public const string View = "learning:content:view";
                 public const string Add = "learning:content:add";
                 public const string Edit = "learning:content:edit";
                 public const string Delete = "learning:content:delete";
            }
        }
        
        public static class Testing
        {
            public const string Root = "testing:root:view";

            public static class Question
            {
                 public const string View = "testing:question:view";
                 public const string Add = "testing:question:add";
                 public const string Edit = "testing:question:edit";
                 public const string Delete = "testing:question:delete";
                 public const string Import = "testing:question:import";
            }
            
            public static class Category
            {
                 public const string View = "testing:category:view";
                 public const string Add = "testing:category:add";
                 public const string Edit = "testing:category:edit";
                 public const string Delete = "testing:category:delete";
            }
            
            public static class Paper
            {
                 public const string View = "testing:paper:view";
                 public const string Add = "testing:paper:add";
                 public const string Edit = "testing:paper:edit";
                 public const string Delete = "testing:paper:delete";
            }
            
            public static class Quiz
            {
                 public const string View = "testing:quiz:view";
                 public const string Add = "testing:quiz:add";
                 public const string Edit = "testing:quiz:edit";
                 public const string Delete = "testing:quiz:delete";
            }

            public static class AnswerSheet
            {
                 public const string View = "testing:answersheet:view";
                 public const string Delete = "testing:answersheet:delete";
            }
        }

        public static class DataOrg
        {
            public const string Root = "dataorg:root:view";

            public static class SmartRefine
            {
                public const string View = "dataorg:refine:view";
                public const string Add = "dataorg:refine:add";
                public const string Edit = "dataorg:refine:edit";
                public const string Delete = "dataorg:refine:delete";
            }

            public static class Template
            {
                public const string View = "dataorg:template:view";
                public const string Add = "dataorg:template:add";
                public const string Edit = "dataorg:template:edit";
                public const string Delete = "dataorg:template:delete";
            }

            public static class TemplateGroup
            {
                public const string View = "dataorg:group:view";
                public const string Add = "dataorg:group:add";
                public const string Edit = "dataorg:group:edit";
                public const string Delete = "dataorg:group:delete";
            }
        }
        
        public static class Apply
        {
            public const string Root = "app:root:view";

            public static class Advert
            {
                public const string View = "apply:advert:view";
                public const string Add = "apply:advert:add";
                public const string Edit = "apply:advert:edit";
                public const string Delete = "apply:advert:delete";
            }
            
            public static class AdvertBanner
            {
                public const string View = "apply:advertbanner:view";
                public const string Add = "apply:advertbanner:add";
                public const string Edit = "apply:advertbanner:edit";
                public const string Delete = "apply:advertbanner:delete";
            }
            
            public static class Feedback
            {
                public const string View = "apply:feedback:view";
                public const string Add = "apply:feedback:add";
                public const string Edit = "apply:feedback:edit";
                public const string Audit = "apply:feedback:audit";
                public const string Delete = "apply:feedback:delete";
            }
            
            public static class Link
            {
                public const string View = "apply:link:view";
                public const string Add = "apply:link:add";
                public const string Edit = "apply:link:edit";
                public const string Audit = "apply:link:audit";
                public const string Delete = "apply:link:delete";
            }
        }
        
        public static class Order
        {
            public static class Payment
            {
                public const string View = "order:payment:view";
                public const string Delete = "order:payment:delete";
            }
        }
        
        public static class Content
        {
            public const string Root = "content:root:view";

            public static class Article
            {
                public const string View = "content:article:view";
                public const string Add = "content:article:add";
                public const string Edit = "content:article:edit";
                public const string Delete = "content:article:delete";
                public const string Audit = "content:article:audit";
            }

            public static class News
            {
                public const string View = "content:news:view";
                public const string Add = "content:news:add";
                public const string Edit = "content:news:edit";
                public const string Delete = "content:news:delete";
                public const string Audit = "content:news:audit";
                public const string Category = "content:news:category";
                public const string Label = "content:news:label";
                public const string Comment = "content:news:comment";
                public const string Contribute = "content:news:contribute";
            }

            public static class Photo
            {
                public const string View = "content:photo:view";
                public const string Add = "content:photo:add";
                public const string Edit = "content:photo:edit";
                public const string Delete = "content:photo:delete";
                public const string Audit = "content:photo:audit";
                public const string Category = "content:photo:category";
                public const string Label = "content:photo:label";
                public const string Comment = "content:photo:comment";
                public const string Contribute = "content:photo:contribute";
            }

            public static class Video
            {
                public const string View = "content:video:view";
                public const string Add = "content:video:add";
                public const string Edit = "content:video:edit";
                public const string Delete = "content:video:delete";
                public const string Audit = "content:video:audit";
                public const string Category = "content:video:category";
                public const string Label = "content:video:label";
                public const string Comment = "content:video:comment";
                public const string Contribute = "content:video:contribute";
            }

            public static class Down
            {
                public const string View = "content:down:view";
                public const string Add = "content:down:add";
                public const string Edit = "content:down:edit";
                public const string Delete = "content:down:delete";
                public const string Audit = "content:down:audit";
                public const string Category = "content:down:category";
                public const string Label = "content:down:label";
                public const string Comment = "content:down:comment";
                public const string Contribute = "content:down:contribute";
            }
        }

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

        public static class Team
        {
            public const string Root = "team:root:view";

            public static class TeamInfo
            {
                 public const string View = "team:info:view";
                 public const string Add = "team:info:add";
                 public const string Edit = "team:info:edit";
                 public const string Delete = "team:info:delete";
            }

            public static class Member
            {
                 public const string View = "team:member:list";
                 public const string Add = "team:member:add";
                 public const string Edit = "team:member:edit";
                 public const string Delete = "team:member:delete";
            }
        }
        #endregion
    }
}
