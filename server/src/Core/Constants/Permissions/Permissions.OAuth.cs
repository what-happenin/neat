namespace Core.Constants
{
    public partial class Permissions
    {
        /// <summary>
        /// OAuth 保留域：开放平台配置（Provider）与授权记录（Record）。
        /// 原同一常量类被两个控制器共用，按控制器/菜单一一对应拆开。
        /// </summary>
        public static partial class OAuth
        {
            public static class Provider
            {
                public const string View = "oauth:provider:view";
                public const string Add = "oauth:provider:add";
                public const string Edit = "oauth:provider:edit";
                public const string Delete = "oauth:provider:delete";
            }

            public static class Record
            {
                public const string View = "oauth:record:view";
                public const string Delete = "oauth:record:delete";
            }
        }
    }
}