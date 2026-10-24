namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 角色权限写入管理器。
    /// </summary>
    public interface IRolePermissionManager
    {
        /// <summary>
        /// 覆盖写入角色权限声明。
        /// </summary>
        /// <param name="roleId">角色ID。</param>
        /// <param name="permissions">前端提交的权限列表。</param>
        Task ReplaceRolePermissionsAsync(int roleId, IEnumerable<string>? permissions);
    }
}
