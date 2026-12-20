using Core.Constants;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 审计角色( Auditor )只读权限种子：为「审计人员」角色补齐全菜单 View 权限，
    /// 使其可浏览全部后台功能页面，但无任何增/删/改/授权操作权限。
    /// </summary>
    /// <remarks>
    /// 1. 使用场景：neatu.cn 生产站点即演示站，公开 auditor 账号供访客体验框架功能；
    ///    只读权限保证「能看全功能、改不了数据」，也改不了超管/其它用户。
    /// 2. 权限来源：动态读取 Menu 表全部非空 Permission（即各菜单 View 权限码），
    ///    新增菜单后重启即自动补齐，无需手工维护权限清单。
    /// 3. 幂等：按 (RoleId, ClaimType, ClaimValue) 去重，已存在的跳过，不重复插入，不删用户后续新增的 Claims。
    /// 4. 权限码格式：冒号拼接 {域}:{资源}:{动作}，如 identity:user:view；只种 View 码，不种 Add/Edit/Delete。
    /// 5. Order=12：排在 MenuSeeder(Order=10) 与 RoleClaimSeeder(Order=11，admin 权限) 之后，确保菜单与角色就位。
    /// </remarks>
    public class AuditorRoleClaimSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 12;
        public string Environment => "All";

        /// <summary>
        /// 权限声明统一类型（与 RoleClaimSeeder / RoleService.SaveAuthorizeAsync 保持一致）
        /// </summary>
        private const string PermissionClaimType = "Permission";

        /// <summary>
        /// 额外授予的「只读页面」权限码：这些菜单的 Permission 不以 :view 结尾（动作名即页面本身），
        /// 会被 <see cref="IsValidViewPermission"/> 过滤掉，但对审计角色属于安全的只读能力。
        /// 注意：不包含 <c>system:devtool:codegen:execute</c>（执行生成会写文件，属写操作）。
        /// </summary>
        private static readonly string[] ReadOnlyPagePermissions =
        [
            Permissions.System.DevTool.CodeGen,
            Permissions.System.DevTool.Components
        ];

        public async Task SeedAsync()
        {
            await SeedRoleReadOnlyPermissionsAsync(_context, "Auditor");
        }

        /// <summary>
        /// 为指定角色补齐「全菜单只读」权限：动态收集 Menu 全部规范 View 权限码 + 只读页码，
        /// 幂等插入（(RoleId, ClaimType, ClaimValue) 去重；不删用户已配置的 Claims）。
        /// 审计角色与演示角色共用此实现（见 DemoRoleClaimSeeder）。
        /// </summary>
        /// <param name="context">数据库上下文。</param>
        /// <param name="roleName">目标角色名（Auditor / Demo）。</param>
        internal static async Task SeedRoleReadOnlyPermissionsAsync(AppDbContext context, string roleName)
        {
            // 1. 定位角色（按名称，避免依赖主键）
            var role = await context.Set<ApplicationRole>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == roleName);
            if (role == null)
            {
                // 角色尚未播种（SysUserSeeder 未跑或被跳过），本次不种
                return;
            }

            var roleId = role.Id;

            // 2. 收集菜单表的全部 View 权限码（非空、去重）
            var menuPermissions = await context.Set<Menus>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(m => !string.IsNullOrWhiteSpace(m.Permission) && m.IsActive && !m.IsDeleted)
                .Select(m => m.Permission!)
                .Distinct()
                .ToListAsync();

            // 仅保留规范权限码（如 identity:user:view），剔除含占位符/非权限串的杂质行；
            // 再合并“动作名不是 view 但语义只读”的页码（代码生成 / 组件库）。
            var viewPermissions = menuPermissions
                .Where(IsValidViewPermission)
                .Concat(ReadOnlyPagePermissions)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (viewPermissions.Count == 0)
            {
                return;
            }

            // 3. 读取该角色已存在权限（幂等基础）
            var existingValues = await context.Set<ApplicationRoleClaim>()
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

            // 4. 批量插入缺失项
            var newClaims = toAdd.Select(value => new ApplicationRoleClaim
            {
                RoleId = roleId,
                ClaimType = PermissionClaimType,
                ClaimValue = value
            }).ToList();

            await context.Set<ApplicationRoleClaim>().AddRangeAsync(newClaims);
            await context.SaveChangesAsync();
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
            // 剔除含占位符的动态权限（channelId 场景）
            if (value.Contains(":channelId", StringComparison.OrdinalIgnoreCase)
                || value.Contains('{')
                || value.Contains('}'))
            {
                return false;
            }
            // 只种 View 动作权限：形如 xxx:view 或以 .view 结尾的复合动作（保持与前端 v-permission 一致：仅 view）
            var lowered = value.ToLowerInvariant();
            return lowered.EndsWith(":view", StringComparison.Ordinal)
                || lowered.EndsWith(".view", StringComparison.Ordinal);
        }
    }
}
