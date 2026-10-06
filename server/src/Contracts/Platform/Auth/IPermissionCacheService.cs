namespace Contracts.Platform.Auth
{
    /// <summary>
    /// 权限缓存服务接口：为鉴权过滤器提供"按用户从缓存读权限码"的能力
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 令牌只承载身份与角色，权限列表统一走缓存（auth:perms:{userId}）
    /// 2. 角色/权限变更后必须清缓存，保证下次请求立即生效
    /// </remarks>
    public interface IPermissionCacheService : IBaseService
    {
        /// <summary>
        /// 获取用户权限码列表（未命中时回源角色声明并写缓存）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>去重后的权限码集合</returns>
        Task<List<string>> GetPermissionsAsync(int userId);

        /// <summary>
        /// 清除指定用户的权限缓存
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task ClearAsync(int userId);

        /// <summary>
        /// 清除该角色下所有用户的权限缓存（角色授权变更后调用）
        /// </summary>
        /// <param name="roleId">角色ID</param>
        Task ClearByRoleAsync(int roleId);
    }
}
