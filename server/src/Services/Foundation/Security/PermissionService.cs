using System.Reflection;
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
    /// 4. 超级管理员：直接返回全量权限码（与 PermissionAuthorizationHandler 的角色直通口径一致），
    ///    保证前端 v-permission 按钮级权限对超管全亮——超管不种 Claims，否则按钮会被前端删掉。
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

        /// <summary>
        /// 全量权限码（静态缓存）：反射 Permissions 常量类一次，供超管直通使用
        /// </summary>
        private static readonly List<string> AllPermissionCodes = CollectAllPermissionCodes();

        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private const string SeedSuperAdminUserName = "superadmin";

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
        /// 回源：用户角色 → 角色声明的取值集合（去重、忽略大小写）；
        /// 超级管理员按角色名直通，返回全量权限码（与后端鉴权口径一致，保证前端按钮全亮）。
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

            // 超级管理员直通：不种 Claims，直接返回全量权限码
            if (IsSuperAdminUser(user.UserName, roleNames))
            {
                return AllPermissionCodes;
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

        /// <summary>
        /// 兼容历史种子账号的超级管理员判定：
        /// 既支持正式角色名，也兼容旧库里仍使用 superadmin 用户名但未绑定 SuperAdmin 角色的情况。
        /// </summary>
        private static bool IsSuperAdminUser(string? userName, IEnumerable<string> roleNames)
        {
            return roleNames.Any(static r => string.Equals(r, RoleNames.SuperAdmin, StringComparison.OrdinalIgnoreCase))
                || string.Equals(userName, SeedSuperAdminUserName, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 反射收集 Permissions 常量类下所有权限码（静态缓存，进程内仅执行一次）。
        /// 覆盖 Permissions 及其 partial 分部类（Identity/System/Notification/OAuth/OpenApi 等）。
        /// </summary>
        private static List<string> CollectAllPermissionCodes()
        {
            var result = new List<string>();
            var flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy;

            // 递归遍历嵌套类（模块静态类 → 功能类）：收集 `public const string` 字段值
            var rootTypes = typeof(Permissions).GetNestedTypes(BindingFlags.Public);
            foreach (var moduleType in rootTypes)
            {
                CollectFromType(moduleType, result, flags);
            }

            return result
                .Where(static v => !string.IsNullOrWhiteSpace(v))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// 递归收集某个类型及其嵌套类型中的字符串常量权限码
        /// </summary>
        private static void CollectFromType(Type type, List<string> acc, BindingFlags flags)
        {
            foreach (var field in type.GetFields(flags))
            {
                if (field.FieldType == typeof(string) && field.IsLiteral)
                {
                    var value = field.GetRawConstantValue() as string;
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        acc.Add(value!);
                    }
                }
            }

            foreach (var nested in type.GetNestedTypes(BindingFlags.Public))
            {
                CollectFromType(nested, acc, flags);
            }
        }
    }
}
