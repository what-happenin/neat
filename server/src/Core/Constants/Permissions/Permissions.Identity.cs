namespace Core.Constants
{
    public partial class Permissions
    {
        /// <summary>
        /// Identity 保留域：账号/角色/菜单/组织。前缀域段与实体所在域（Domain/Entities/Identity）对齐。
        /// </summary>
        public static partial class Identity
        {
            public static class User
            {
                public const string View = "identity:user:view";
                public const string Add = "identity:user:add";
                public const string Edit = "identity:user:edit";
                public const string Delete = "identity:user:delete";
                public const string Reset = "identity:user:reset";
            }

            public static class Role
            {
                public const string View = "identity:role:view";
                public const string Add = "identity:role:add";
                public const string Edit = "identity:role:edit";
                public const string Delete = "identity:role:delete";
                public const string Auth = "identity:role:auth";
            }

            public static class Menu
            {
                public const string View = "identity:menu:view";
                public const string Add = "identity:menu:add";
                public const string Edit = "identity:menu:edit";
                public const string Delete = "identity:menu:delete";
            }

            public static class Org
            {
                public const string View = "identity:org:view";
                public const string Add = "identity:org:add";
                public const string Edit = "identity:org:edit";
                public const string Delete = "identity:org:delete";
            }
        }
    }
}