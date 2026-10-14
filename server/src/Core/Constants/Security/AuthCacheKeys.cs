namespace Core.Constants
{
    /// <summary>
    /// 认证与账号安全相关缓存键（统一前缀，便于排查与批量清理）
    /// </summary>
    /// <remarks>
    /// [L0 常量]
    /// 1. 踢出/会话/权限/防爆破四类键在此集中定义，禁止在业务代码里手拼字符串
    /// 2. 键前缀变更只需改动本文件
    /// </remarks>
    public static class AuthCacheKeys
    {
        /// <summary>
        /// 全局踢出时间戳（值：Unix 秒），键 = auth:kickout:user:{userId}
        /// </summary>
        public const string KickoutPrefix = "auth:kickout:user:";

        /// <summary>
        /// 会话级吊销标记（值：true），键 = auth:revoked:session:{sessionId}
        /// </summary>
        public const string RevokedSessionPrefix = "auth:revoked:session:";

        /// <summary>
        /// 用户在线会话集合（值：Dictionary&lt;sessionId, AuthSessionDto&gt;），键 = auth:sessions:{userId}
        /// </summary>
        public const string SessionsPrefix = "auth:sessions:";

        /// <summary>
        /// 用户权限码缓存（值：List&lt;string&gt;），键 = auth:perms:{userId}
        /// </summary>
        public const string PermissionsPrefix = "auth:perms:";

        /// <summary>
        /// 登录失败计数器（值：int），键 = auth:login:fail:{guardKey}
        /// </summary>
        public const string LoginFailPrefix = "auth:login:fail:";

        /// <summary>
        /// 注册间隔限制（值：DateTime），键 = auth:register:ip:{ip}
        /// </summary>
        public const string RegisterByIpPrefix = "auth:register:ip:";

        /// <summary>
        /// 按用户维度生成登录失败计数器键（已定位到账号时使用）
        /// </summary>
        public static string LoginFailByUser(int userId) => $"{LoginFailPrefix}u{userId}";

        /// <summary>
        /// 按输入标识生成登录失败计数器键（未定位到账号时使用）
        /// </summary>
        public static string LoginFailByIdentifier(string identifier) => $"{LoginFailPrefix}n{identifier}";

        /// <summary>
        /// 全局踢出时间戳键
        /// </summary>
        public static string Kickout(int userId) => $"{KickoutPrefix}{userId}";

        /// <summary>
        /// 会话级吊销标记键
        /// </summary>
        public static string RevokedSession(string sessionId) => $"{RevokedSessionPrefix}{sessionId}";

        /// <summary>
        /// 用户在线会话集合键
        /// </summary>
        public static string Sessions(int userId) => $"{SessionsPrefix}{userId}";

        /// <summary>
        /// 用户权限码缓存键
        /// </summary>
        public static string Permissions(int userId) => $"{PermissionsPrefix}{userId}";

        /// <summary>
        /// 按 IP 生成注册间隔限制键
        /// </summary>
        public static string RegisterByIp(string ip) => $"{RegisterByIpPrefix}{ip}";
    }
}
