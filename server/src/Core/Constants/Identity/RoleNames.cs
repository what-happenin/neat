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

        /// <summary>
        /// 系统管理员（种子角色名，M9：对齐种子实际命名，删除无引用的 Admin 常量）
        /// </summary>
        public const string SystemAdmin = "SystemAdmin";

        /// <summary>
        /// 普通用户（公开注册的默认角色）
        /// </summary>
        public const string Member = "Member";

        /// <summary>
        /// 演示人员（neatu.cn 开源演示站专用：全菜单只读，见 DemoRoleClaimSeeder）
        /// </summary>
        public const string Demo = "Demo";
    }
}
