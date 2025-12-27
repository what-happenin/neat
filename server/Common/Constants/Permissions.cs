namespace Common.Constants
{
    /// <summary>
    /// 权限资源常量定义
    /// </summary>
    public static class Permissions
    {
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
    }
}
