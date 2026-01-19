using System;

namespace Common.Constants
{
    public partial class Permissions
    {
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
    }
}
