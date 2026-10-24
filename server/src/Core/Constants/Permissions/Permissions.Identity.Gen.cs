namespace Core.Constants
{
    public partial class Permissions
    {
        public static partial class Identity
        {
/// <summary>
        /// Identity 模块：??权限码（按动作分级）
        /// 权限码格式与手写常量对齐：模块名小写 + 功能名下划线（snake_case），如 identity:role:view
        /// </summary>
        public static class Position
        {
            public const string View = "identity:position:view";
            public const string Add = "identity:position:add";
            public const string Edit = "identity:position:edit";
            public const string Delete = "identity:position:delete";
        }
        }
    }
}
