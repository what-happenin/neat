namespace Core.Constants
{
    public partial class Permissions
    {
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

                public static class Category
                {
                    public const string View = "article:channel_1:cat:view";
                    public const string Edit = "article:channel_1:cat:edit";
                }
                public static class Label
                {
                    public const string View = "article:channel_1:label:view";
                    public const string Edit = "article:channel_1:label:edit";
                }
                public static class Comment
                {
                    public const string View = "article:channel_1:comment:view";
                }
                public static class Contribute
                {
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

                public static class Category
                {
                    public const string View = "article:channel_2:cat:view";
                    public const string Edit = "article:channel_2:cat:edit";
                }
                public static class Label
                {
                    public const string View = "article:channel_2:label:view";
                    public const string Edit = "article:channel_2:label:edit";
                }
                public static class Comment
                {
                    public const string View = "article:channel_2:comment:view";
                }
                public static class Contribute
                {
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

                public static class Category
                {
                    public const string View = "article:channel_3:cat:view";
                    public const string Edit = "article:channel_3:cat:edit";
                }
                public static class Label
                {
                    public const string View = "article:channel_3:label:view";
                    public const string Edit = "article:channel_3:label:edit";
                }
                public static class Comment
                {
                    public const string View = "article:channel_3:comment:view";
                }
                public static class Contribute
                {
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

                public static class Category
                {
                    public const string View = "article:channel_4:cat:view";
                    public const string Edit = "article:channel_4:cat:edit";
                }
                public static class Label
                {
                    public const string View = "article:channel_4:label:view";
                    public const string Edit = "article:channel_4:label:edit";
                }
                public static class Comment
                {
                    public const string View = "article:channel_4:comment:view";
                }
                public static class Contribute
                {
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
    }
}
