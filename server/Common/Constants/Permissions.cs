namespace Common.Constants
{
    /// <summary>
    /// 权限资源常量定义
    /// </summary>
    public static class Permissions
    {
        #region Legacy Permissions (To be deprecated)
        // Testing Module
        public const string Question = "TestingQuestion";
        public const string QuestionCategory = "TestingQuestionCategory";
        public const string TestingPaper = "TestingPaper";
        public const string TestingPaperCategory = "TestingPaperCategory";
        public const string TestingQuiz = "TestingQuiz";

        // Member Module
        public const string Member = "Member";
        public const string MemberGroup = "MemberGroup";
        public const string MemberMessage = "MemberMessage";
        public const string MemberRecharge = "MemberRecharge";
        public const string MemberBalance = "MemberBalance";
        public const string MemberPoint = "MemberPoint";
        public const string NotifyTemplate = "NotifyTemplate";

        // System/Manager Module
        public const string Manager = "Manager";
        public const string ManagerRole = "ManagerRole";
        public const string ManagerLog = "ManagerLog";
        public const string Site = "Site";
        public const string Channel = "Channel";
        public const string SiteMenu = "SiteMenu";
        public const string ManagerMenu = "ManagerMenu";
        public const string Area = "Area";
        public const string Payment = "Payment";
        public const string OAuth = "OAuth";

        // Learning Module
        public const string Course = "Course";
        public const string CourseCategory = "CourseCategory";
        public const string Chapter = "Chapter";

        // Article Module
        // Note: Article resources often use dynamic names like "Article@1", handling these might need specific logic or constants for base types
        public const string Article = "Article";
        public const string ArticleCategory = "ArticleCategory";
        public const string ArticleLabel = "ArticleLabel";
        public const string ArticleComment = "ArticleComment";
        public const string ArticleContribute = "ArticleContribute";
        #endregion

        #region New RBAC Permission Keys
        public static class System
        {
            public const string Root = "system:root";
            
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
        }
        
        public static class Content
        {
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
        #endregion
    }
}
