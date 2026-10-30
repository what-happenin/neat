using Core.Constants;
using Core.Infrastructure.Cache;
using Contracts.Modules.Auth;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Services.Foundation.Security
{
    /// <summary>
    /// 权限缓存服务实现：权限码从角色声明回源，落缓存 auth:perms:{userId}
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 令牌瘦身：权限不再写入 JWT，靠本服务在鉴权时按用户读取
    /// 2. 权限为空的用户也写空列表，避免每次请求都回源数据库（缓存穿透）
    /// 3. 归属 Auth 模块：权限读取与鉴权链路同属动态授权能力
    /// </remarks>
    public class PermissionService(
        Repository repository,
        ICacheService cacheService,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager) : BaseService(repository, cacheService), IPermissionService
    {
        /// <summary>
        /// 权限缓存时长（12 小时；角色/权限变更会主动清缓存，此处只做兜底）
        /// </summary>
        private static readonly TimeSpan CacheExpiry = TimeSpan.FromHours(12);

        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

        /// <summary>
        /// 获取用户权限码列表（缓存优先，未命中回源角色声明）
        /// </summary>
        public async Task<List<string>> GetPermissionsAsync(int userId)
        {
            if (userId <= 0)
            {
                return [];
            }

            var cached = await _cacheService.GetAsync<List<string>>(AuthCacheKeys.Permissions(userId));
            if (cached != null)
            {
                return cached;
            }

            var permissions = await LoadPermissionsAsync(userId);
            await _cacheService.SetAsync(AuthCacheKeys.Permissions(userId), permissions, CacheExpiry);
            return permissions;
        }

        /// <summary>
        /// 清除指定用户的权限缓存
        /// </summary>
        public async Task ClearAsync(int userId)
        {
            if (userId <= 0)
            {
                return;
            }

            await _cacheService.RemoveAsync(AuthCacheKeys.Permissions(userId));
        }

        /// <summary>
        /// 清除该角色下所有用户的权限缓存
        /// </summary>
        public async Task ClearByRoleAsync(int roleId)
        {
            if (roleId <= 0)
            {
                return;
            }

            var userIds = await _repository.Query<ApplicationUserRole>(asNoTracking: true)
                .Where(x => x.RoleId == roleId)
                .Select(x => x.UserId)
                .ToListAsync();

            foreach (var userId in userIds)
            {
                await ClearAsync(userId);
            }
        }

        /// <summary>
        /// 回源：用户角色 → 角色声明的取值集合（去重、忽略大小写）
        /// </summary>
        private async Task<List<string>> LoadPermissionsAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return [];
            }

            var roleNames = await _userManager.GetRolesAsync(user);
            if (roleNames.Count == 0)
            {
                return [];
            }

            var rolesWithClaims = await _roleManager.Roles
                .AsNoTracking()
                .Where(static role => role.Name != null)
                .Where(role => roleNames.Contains(role.Name!))
                .Include(static role => role.RoleClaims)
                .ToListAsync();

            return rolesWithClaims
                .SelectMany(static role => role.RoleClaims ?? [])
                .Select(static claim => claim.ClaimValue)
                .Where(static claimValue => !string.IsNullOrWhiteSpace(claimValue))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList()!;
        }
    }
}
