namespace Core.Constants
{
    /// <summary>
    /// 认证与账号安全相关缓存键（统一前缀，便于排查与批量清理）
    /// </summary>
    /// <remarks>
    /// [L0 常量]
    /// 1. 踢出/会话/权限/防爆破四类键在此集中定义，禁止在业务代码里手拼字符串
    /// 2. 键前缀变更只需改动本文件（含版本号，升版本即全局生效）
    /// 3. 键格式升级（v1 → vN）：旧键无法按新模式过滤，需按 <c>auth:*</c> 模式清理；
    ///    生产环境用 SCAN 而非 KEYS 遍历删除，本地 InMemory 重启即自然清空
    /// </remarks>
    public static class AuthCacheKeys
    {
        /// <summary>
        /// 缓存键版本标识：升版本时旧键整体失配，配合模式清理（见类注释）
        /// </summary>
        private const string Version = "v1";

        /// <summary>
        /// 权限码集版本：权限码声明变更（新增/删除权限码）时必须升此版本，
        /// 否则权限缓存（12h）中的旧列表会继续下发，导致新增按钮权限不生效
        /// （典型：超管看不到新加的「缓存键管理」入口）。
        /// 键 = {Version}:auth:perms:{PermissionsSchemaVersion}:{userId}
        /// </summary>
        public const string PermissionsSchemaVersion = "v2";

        /// <summary>
        /// 全局踢出时间戳（值：Unix 秒），键 = v1:auth:kickout:user:{userId}
        /// </summary>
        public const string KickoutPrefix = Version + ":auth:kickout:user:";

        /// <summary>
        /// 会话级吊销标记（值：true），键 = v1:auth:revoked:session:{sessionId}
        /// </summary>
        public const string RevokedSessionPrefix = Version + ":auth:revoked:session:";

        /// <summary>
        /// 用户在线会话集合（值：Dictionary&lt;sessionId, AuthSessionDto&gt;），键 = v1:auth:sessions:{userId}
        /// </summary>
        public const string SessionsPrefix = Version + ":auth:sessions:";

        /// <summary>
        /// 用户权限码缓存（值：List&lt;string&gt;），键 = v1:auth:perms:v2:{userId}
        /// （v2 为权限码集版本，权限码新增/删除时升版本，使旧缓存自动失配）
        /// </summary>
        public const string PermissionsPrefix = Version + ":auth:perms:" + PermissionsSchemaVersion + ":";

        /// <summary>
        /// 登录失败计数器（值：int），键 = v1:auth:login:fail:{guardKey}
        /// </summary>
        public const string LoginFailPrefix = Version + ":auth:login:fail:";

        /// <summary>
        /// 注册间隔限制（值：DateTime），键 = v1:auth:register:ip:{ip}
        /// </summary>
        public const string RegisterByIpPrefix = Version + ":auth:register:ip:";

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
