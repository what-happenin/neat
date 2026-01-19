using System;

namespace Common.Constants
{
    public partial class Permissions
    {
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
    }
}
