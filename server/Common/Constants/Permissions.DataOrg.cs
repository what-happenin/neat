using System;

namespace Common.Constants
{
    public partial class Permissions
    {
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
    }
}
