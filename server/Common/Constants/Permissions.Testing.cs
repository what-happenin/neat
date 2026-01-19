using System;

namespace Common.Constants
{
    public partial class Permissions
    {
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
    }
}
