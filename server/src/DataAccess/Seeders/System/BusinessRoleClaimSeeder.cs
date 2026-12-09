using Core.Constants;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 业务角色（Dev 技术研发 / Finance 财务 / Support 客服 / Sales 销售）最小可用权限种子。
    /// </summary>
    /// <remarks>
    /// 1. 用途：为新增的业务测试角色补齐「可浏览页面」的最小权限集，保证登录后能看到框架、方便功能测试；
    ///    与 Auditor 的「全菜单只读」逻辑同源，动态读取 Menu 表 View 权限码，无需手工维护权限清单。
    /// 2. 差异：Dev 额外授予少量技术域编辑权限（用户增改/重置、任务增改），其余业务角色仅只读。
    /// 3. 幂等：按 (RoleId, ClaimType, ClaimValue) 去重，已存在的跳过；不删除用户后续手工配置的 Claims。
    /// 4. 权限码格式：{域}:{资源}:{动作}；业务角色不含系统管理（SystemAdmin）全量权限，避免越权。
    /// 5. Order=13：排在 MenuSeeder(10) / RoleClaimSeeder(11) / AuditorRoleClaimSeeder(12) 之后，确保菜单与角色就位。
    /// </remarks>
    public class BusinessRoleClaimSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 13;
        public string Environment => "All";

        private const string PermissionClaimType = "Permission";

        /// <summary>
        /// 业务角色名（全部授予全菜单 View；其中 Dev 额外授予技术域少量编辑权限）。
        /// </summary>
        private static readonly string[] BusinessRoleNames =
            ["Dev", "Finance", "Support", "Sales"];

        /// <summary>
        /// 业务角色名 → 额外授予的编辑权限（Dev 技术域少量写权限；其余角色仅只读，不额外授写）。
        /// </summary>
        private static readonly Dictionary<string, string[]> RoleExtraPermissions = new()
        {
            ["Dev"] =
            [
                Permissions.Identity.User.Add,
                Permissions.Identity.User.Edit,
                Permissions.Identity.User.Reset,
                Permissions.System.Job.Add,
                Permissions.System.Job.Edit
            ]
        };

        public async Task SeedAsync()
        {
            foreach (var roleName in BusinessRoleNames)
            {
                await SeedRoleAsync(roleName);
            }
        }

        private async Task SeedRoleAsync(string roleName)
        {
            var role = await _context.Set<ApplicationRole>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == roleName);
            if (role == null)
            {
                // 角色尚未播种（SysUserSeeder 未跑或被跳过），本次不种
                return;
            }

            var roleId = role.Id;

            // 全菜单 View 权限（动态读取，同 AuditorRoleClaimSeeder）
            var menuPermissions = await _context.Set<Menus>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(m => !string.IsNullOrWhiteSpace(m.Permission) && m.IsActive && !m.IsDeleted)
                .Select(m => m.Permission!)
                .Distinct()
                .ToListAsync();

            var viewPermissions = menuPermissions
                .Where(IsValidViewPermission)
                .Concat(new[] { Permissions.System.DevTool.CodeGen, Permissions.System.DevTool.Components })
                .Concat(RoleExtraPermissions.TryGetValue(roleName, out var extras) ? extras : [])
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (viewPermissions.Count == 0)
            {
                return;
            }

            var existingValues = await _context.Set<ApplicationRoleClaim>()
                .AsNoTracking()
                .Where(x => x.RoleId == roleId && x.ClaimType == PermissionClaimType)
                .Select(x => x.ClaimValue)
                .ToListAsync();

            var toAdd = viewPermissions
                .Where(p => !existingValues.Contains(p, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (toAdd.Count == 0)
            {
                return;
            }

            var newClaims = toAdd.Select(value => new ApplicationRoleClaim
            {
                RoleId = roleId,
                ClaimType = PermissionClaimType,
                ClaimValue = value
            }).ToList();

            await _context.Set<ApplicationRoleClaim>().AddRangeAsync(newClaims);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 校验是否为规范 View 权限码：{域}:{资源}:{actions 含 view}，不含占位符( :channelId / { } )
        /// </summary>
        private static bool IsValidViewPermission(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            if (value.Contains(":channelId", StringComparison.OrdinalIgnoreCase)
                || value.Contains('{')
                || value.Contains('}'))
            {
                return false;
            }
            var lowered = value.ToLowerInvariant();
            return lowered.EndsWith(":view", StringComparison.Ordinal)
                || lowered.EndsWith(".view", StringComparison.Ordinal);
        }
    }
}