using Contracts.Modules.Identity;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 角色权限写入管理器。
    /// </summary>
    public partial class RolePermissionManagerService(Repository repository) : IRolePermissionManager
    {
        private readonly Repository _repository = repository;

        /// <summary>
        /// 覆盖写入角色权限声明。
        /// </summary>
        /// <param name="roleId">角色ID。</param>
        /// <param name="permissions">前端提交的权限列表。</param>
        public async Task ReplaceRolePermissionsAsync(int roleId, IEnumerable<string>? permissions)
        {
            var oldClaims = await _repository.Query<ApplicationRoleClaim>()
                .Where(rc => rc.RoleId == roleId)
                .ToListAsync();

            if (oldClaims.Any())
            {
                await _repository.DeleteRangeAsync(oldClaims, autoSave: false);
            }

            var newClaims = BuildClaims(roleId, permissions);
            if (newClaims.Count > 0)
            {
                await _repository.AddRangeAsync(newClaims, autoSave: false);
            }
        }

        /// <summary>
        /// 规范化前端提交的权限列表。
        /// </summary>
        /// <param name="roleId">角色ID。</param>
        /// <param name="permissions">权限列表。</param>
        /// <returns>角色权限声明集合。</returns>
        private static List<ApplicationRoleClaim> BuildClaims(int roleId, IEnumerable<string>? permissions)
        {
            var distinctPerms = permissions?.Distinct().ToList() ?? [];
            var claims = new List<ApplicationRoleClaim>();

            foreach (var perm in distinctPerms)
            {
                if (string.IsNullOrWhiteSpace(perm))
                {
                    continue;
                }

                var parts = perm.Split('|');
                var value = parts.Length > 1 ? parts[1] : parts[0];
                if (string.IsNullOrWhiteSpace(value) || !PermissionRegex().IsMatch(value))
                {
                    continue;
                }

                claims.Add(new ApplicationRoleClaim
                {
                    RoleId = roleId,
                    ClaimType = "Permission",
                    ClaimValue = value
                });
            }

            return claims;
        }

        [GeneratedRegex("^[a-z0-9_:]+$")]
        private static partial Regex PermissionRegex();
    }
}
