using System;

namespace Common.Constants
{
    public partial class Permissions
    {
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
    }
}
