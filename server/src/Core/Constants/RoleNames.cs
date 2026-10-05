namespace Core.Constants
{
    /// <summary>
    /// 角色名称常量
    /// </summary>
    /// <remarks>
    /// 仅收录"代码里有明确引用"的基线角色；新增常量前请确认已有种子角色与之对应
    /// </remarks>
    public static class RoleNames
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";

        /// <summary>普通用户（公开注册的默认角色）</summary>
        public const string Member = "Member";
    }
}
