using Core.Constants;
using Core.Enums;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace DataAccess.Seeders.System
{
    /// <summary>
    /// 基线角色与基线账号种子
    /// </summary>
    /// <remarks>
    /// 1. 角色部分幂等：已有库也会补齐缺失的基线角色（如公开注册依赖的普通用户 Member）——全环境执行，生产必需
    /// 2. 账号部分仅在"无任何账号"时创建，避免覆盖线上数据；且**仅 Development 环境**创建，
    ///    因为基线账号是弱口令（Qwe!23）且数据权限为全局，灌入生产环境属安全风险
    /// 3. 生产环境部署后需自行创建管理员账号（或通过注册流程），详见 SECURITY.md
    /// </remarks>
    public class SysUserSeeder(AppDbContext context, IPasswordHasher<ApplicationUser> passwordHasher, IHostEnvironment env) : IDataSeeder
    {
        private readonly AppDbContext _context = context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher = passwordHasher;
        private readonly IHostEnvironment _env = env;

        public int Order => 3; // Run after OrgSeeder (Order 2)
        public string Environment => "All";

        public async Task SeedAsync()
        {
            // 1. 基线角色：幂等补齐（全环境，生产也必需——否则无法登录与授权）
            await SeedBaselineRolesAsync();

            // 基线账号是弱口令 + 全局数据权限，仅在开发环境灌入；生产环境一律跳过
            if (!_env.IsDevelopment())
            {
                return;
            }

            // 已有账号数据时只补角色，不重建账号
            if (await _context.Set<ApplicationUser>().AnyAsync())
            {
                return;
            }

            // 2. 基线账号
            var users = new List<ApplicationUser>
            {
                CreateUser(1, "superadmin", "Qwe!23", null, DataScopeMode.All, "NEAT 超级管理员"),
                CreateUser(2, "admin", "Qwe!23", 1000, DataScopeMode.All, "NEAT 系统管理员"),
                CreateUser(3, "operator", "Qwe!23", 1100, DataScopeMode.OrgAndChild, "NEAT 运维"),
                CreateUser(4, "auditor", "Qwe!23", 1200, DataScopeMode.OrgOnly, "NEAT 审计员")
            };
            await SeedHelper.InsertWithIdentityAsync(_context, users);

            // 3. UserRoles（按基线角色的创建顺序对应主键 1~4）
            var userRoles = new List<ApplicationUserRole>
            {
                new() { UserId = 1, RoleId = 1 },
                new() { UserId = 2, RoleId = 2 },
                new() { UserId = 3, RoleId = 3 },
                new() { UserId = 4, RoleId = 4 }
            };
            await _context.UserRoles.AddRangeAsync(userRoles);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 按角色名补齐缺失的基线角色（幂等：已存在的角色跳过，仅插入缺失项）
        /// </summary>
        private async Task SeedBaselineRolesAsync()
        {
            var existingNames = await _context.Set<ApplicationRole>()
                .AsNoTracking()
                .Select(x => x.Name)
                .ToListAsync();

            var missingRoles = CreateBaselineRoles()
                .Where(x => !existingNames.Contains(x.Name))
                .ToList();

            if (missingRoles.Count == 0)
            {
                return;
            }

            // 缺失角色统一排在既有主键之后，避免与现存角色撞主键
            var maxId = await _context.Set<ApplicationRole>().AsNoTracking().MaxAsync(x => (int?)x.Id) ?? 0;
            foreach (var role in missingRoles)
            {
                role.Id = ++maxId;
            }

            await SeedHelper.InsertWithIdentityAsync(_context, missingRoles);
        }

        /// <summary>
        /// 基线角色定义（顺序即全新库的主键分配顺序）
        /// </summary>
        private static List<ApplicationRole> CreateBaselineRoles() => new()
        {
            CreateRole(RoleNames.SuperAdmin, "平台超级管理员", 1, (int)DataScopeMode.All, 1),
            CreateRole(RoleNames.SystemAdmin, "系统管理员", 1, (int)DataScopeMode.All, 2),
            CreateRole("Operator", "运维人员", 0, (int)DataScopeMode.OrgAndChild, 3),
            CreateRole("Auditor", "审计人员", 0, (int)DataScopeMode.OrgOnly, 4),
            CreateRole(RoleNames.Member, "普通用户", 1, (int)DataScopeMode.Self, 5)
        };

        private static ApplicationRole CreateRole(string name, string title, byte isSystem, int dataScope, int sortOrder)
        {
            return new ApplicationRole
            {
                Name = name,
                NormalizedName = name.ToUpper(),
                Title = title,
                IsSystem = isSystem,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                CreatedTime = DateTime.UtcNow,
                SortOrder = sortOrder,
                DataScope = (DataScopeMode)dataScope,
                IsActive = true
            };
        }

        private ApplicationUser CreateUser(int id, string username, string password, long? orgId, DataScopeMode dataScope, string realName)
        {
            var user = new ApplicationUser
            {
                Id = id,
                UserName = username,
                NormalizedUserName = username.ToUpper(),
                Email = $"{username}@demo.com",
                NormalizedEmail = $"{username}@DEMO.COM".ToUpper(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                OrgId = orgId,
                Status = 0, // Normal
                DataScope = dataScope,
                RealName = realName,
                IsAudit = 0,
                UserCode = $"U{id:D4}",
                CreatedBy = "system",
                CreatedTime = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return user;
        }
    }
}
