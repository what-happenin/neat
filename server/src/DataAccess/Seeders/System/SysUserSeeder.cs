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

            // 2. 账号播种：按环境拆分
            //    - 基线账号（superadmin/admin/operator/auditor）与批量测试账号：弱口令 + 数据范围全局，仅开发环境灌入，生产一律跳过
            //      （生产环境部署后需自行创建管理员账号或走注册流程，见 SECURITY.md）
            //    - demo 演示账号：全环境创建——公开演示站定位（生产即演示），密码独立（Demo!23）、
            //      数据范围 Self 且全菜单只读（Demo 角色，无权增删改），无安全风险，生产必需
            var testUsers = CreateTestUsers();
            var isDev = _env.IsDevelopment();
            var usersToCreate = isDev
                ? testUsers
                : testUsers
                    .Where(x => string.Equals(x.UserName, RoleNames.Demo, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            // 3. 按用户名幂等补缺（已存在跳过，缺失创建），不整体跳过
            var existingNames = await _context.Set<ApplicationUser>()
                .AsNoTracking()
                .Select(x => x.UserName)
                .ToListAsync();

            var toCreate = usersToCreate
                .Where(x => !existingNames.Contains(x.UserName, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (toCreate.Count > 0)
            {
                // 演示账号与基线账号拆分插入：
                //  - 基线账号沿用显式 Id（IDENTITY_INSERT 批量插入，幂等补缺）；
                //  - demo 账号数据库自增（不设固定 Id），避免与既有库 Id 冲突、UserCode 唯一键冲突。
                var demoUser = toCreate.FirstOrDefault(x => string.Equals(x.UserName, RoleNames.Demo, StringComparison.OrdinalIgnoreCase));
                var identityUsers = toCreate.Where(x => !ReferenceEquals(x, demoUser)).ToList();

                if (identityUsers.Count > 0)
                {
                    await SeedHelper.InsertWithIdentityAsync(_context, identityUsers);
                }

                if (demoUser != null)
                {
                    await SeedHelper.CreateAsync(_context, demoUser);
                }

                // 3. 为新创建的账号绑定角色：基线账号默认给 Member，
                //    演示账号 demo 绑 Demo 角色（全菜单只读，权限由 DemoRoleClaimSeeder 补），其余账号按用户名字典特判
                var roles = await _context.Set<ApplicationRole>()
                    .AsNoTracking()
                    .Select(x => new { x.Id, x.Name })
                    .ToListAsync();
                var memberRoleId = roles.FirstOrDefault(x => x.Name == RoleNames.Member)?.Id
                    ?? throw new InvalidOperationException("基线角色 Member 未播种");
                var roleIdByName = roles.ToDictionary(x => x.Name!, x => x.Id, StringComparer.OrdinalIgnoreCase);

                // 特殊账号 → 绑定角色名（未列出的账号一律 Member）
                var specialRoleOfUser = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [RoleNames.Demo.ToLowerInvariant()] = RoleNames.Demo,
                };

                var userRoles = toCreate.Select(x =>
                {
                    var roleName = specialRoleOfUser.GetValueOrDefault(x.UserName ?? string.Empty, RoleNames.Member);
                    return new ApplicationUserRole
                    {
                        UserId = x.Id,
                        RoleId = roleIdByName.GetValueOrDefault(roleName, memberRoleId)
                    };
                }).ToList();
                await _context.UserRoles.AddRangeAsync(userRoles);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 生成基线账号 + 批量测试账号（neat0000 ~ neat0099 共 100 个，不按部门分配）。
        /// 测试账号均为普通用户角色，方便各业务角色权限验证时作为普通态使用。
        /// </summary>
        private List<ApplicationUser> CreateTestUsers()
        {
            var users = new List<ApplicationUser>
            {
                CreateUser(1, "superadmin", "Qwe!23", null, DataScopeMode.All, "NEAT 超级管理员"),
                CreateUser(2, "admin", "Qwe!23", 1000, DataScopeMode.All, "NEAT 系统管理员"),
                CreateUser(3, "operator", "Qwe!23", 1100, DataScopeMode.OrgAndChild, "NEAT 运维"),
                CreateUser(4, "auditor", "Qwe!23", 1200, DataScopeMode.OrgOnly, "NEAT 审计员"),
                // 演示账号：公开演示站专用（全菜单只读 Demo 角色），密码独立于种子默认 Qwe!23；
                // Id 保持 0 由数据库自增（避免与既有库固定 Id/UserCode 冲突，见 SeedAsync 拆分插入）
                CreateUser(0, "demo", "Demo!23", null, DataScopeMode.Self, "NEAT 演示")
            };

            // neat0000 ~ neat0099：100 个普通测试账号，OrgId 不指派（不按部门分配），数据范围仅本人
            var surname = "测试";
            for (var i = 0; i < 100; i++)
            {
                var id = 1000 + i;
                var userName = $"neat{i:D4}";
                users.Add(CreateUser(id, userName, "Qwe!23", null, DataScopeMode.Self, $"{surname}用户{i:D3}"));
            }

            return users;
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
            CreateRole(RoleNames.Member, "普通用户", 1, (int)DataScopeMode.Self, 5),
            // 演示角色（全菜单只读权限由 DemoRoleClaimSeeder 补齐；仅演示站场景使用）
            CreateRole(RoleNames.Demo, "演示人员", 0, (int)DataScopeMode.Self, 10),
            // 业务角色（最小可用权限由 BusinessRoleClaimSeeder 按角色补齐；仅开发/演示场景使用）
            CreateRole("Dev", "技术研发", 0, (int)DataScopeMode.OrgAndChild, 6),
            CreateRole("Finance", "财务人员", 0, (int)DataScopeMode.OrgOnly, 7),
            CreateRole("Support", "客服人员", 0, (int)DataScopeMode.OrgOnly, 8),
            CreateRole("Sales", "销售人员", 0, (int)DataScopeMode.OrgOnly, 9)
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
