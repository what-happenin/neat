namespace Core.Constants
{
    /// <summary>
    /// API 路由版本常量：统一维护路径版本号，禁止散写在控制器路由字符串中。
    /// 1007 控制器分域调整后，Client / OpenApi 使用路径版本（当前为 v1），Admin / Callback 不带版本。
    /// </summary>
    public static class ApiRouteVersions
    {
        public const string V1 = "v1";
    }
}
