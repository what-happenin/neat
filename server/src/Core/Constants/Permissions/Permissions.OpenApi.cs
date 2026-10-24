namespace Core.Constants
{
    public partial class Permissions
    {
        /// <summary>
        /// OpenApi 保留域（开放平台）
        /// 对应 SysApp→OpenApiClient 改名：权限码域段与实体去向对齐。
        /// </summary>
        public static partial class OpenApi
        {
            public static class Client
            {
                public const string View = "openapi:client:view";
                public const string Add = "openapi:client:add";
                public const string Edit = "openapi:client:edit";
                public const string Delete = "openapi:client:delete";
            }
        }
    }
}