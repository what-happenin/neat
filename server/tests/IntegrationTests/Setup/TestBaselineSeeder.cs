using Core.Enums;
using DataAccess.Database;
using DataAccess.Seeders;
using Domain.Entities.Identity;
using IntegrationTests.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 测试专用基线账号种子器（Environment=Local，与测试宿主环境对齐）。
    /// <para>
    /// 背景：<c>SysUserSeeder</c> 为安全考虑只给 <c>Development</c> 环境播种弱口令基线账号，
    /// 而集成测试宿主固定运行在 <c>Local</c> 环境——全新迁移的测试库会因此缺失 superadmin 等账号，
    /// 导致所有依赖登录的用例在"用户不存在或已删除"处失效。
    /// 本种子器在测试宿主内幂等补齐同一套基线账号（不侵入生产代码），
    /// 已有账号（如手工预置过）时跳过，保证多次跑测试不脏基线。
    /// </para>
    /// </summary>
    public class TestBaselineSeeder(AppDbContext context, IPasswordHasher<ApplicationUser> passwordHasher) : IDataSeeder
    {
        /// <summary>
        /// 在 SysUserSeeder(Order 3) 之后执行，确保基线角色已存在。
        /// </summary>
        public int Order => 4;

        /// <summary>
        /// 只在测试宿主环境（Local）执行（NeatTestFactory 用 UseEnvironment("Local")）。
        /// </summary>
        public string Environment => "Local";

        public async Task SeedAsync()
        {
            // 幂等：已有 superadmin 账号即视为基线已就绪（可能来自手工预置或上次种子）。
            var existingUserId = await context.Set<ApplicationUser>()
                .Where(x => x.UserName == TestAuth.SuperAdminUser)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
            if (existingUserId != null)
            {
                return;
            }

            // 与 SysUserSeeder 对齐：同款弱口令基线账号，仅测试库使用
            var users = new List<ApplicationUser>
            {
                CreateUser(1, "superadmin", null, DataScopeMode.All, "NEAT 超级管理员"),
                CreateUser(2, "admin", 1000, DataScopeMode.All, "NEAT 系统管理员"),
                CreateUser(3, "operator", 1100, DataScopeMode.OrgAndChild, "NEAT 运维"),
                CreateUser(4, "auditor", 1200, DataScopeMode.OrgOnly, "NEAT 审计员")
            };
            // User 表主键为数据库标识列，必须走 InsertWithIdentityAsync（开启 IDENTITY_INSERT）显式插入主键 1~4，
            // 与 SysUserSeeder 的 Development 播种保持一致（TestAuth.UserName 依赖名称而非主键，但 UserCode 等字段含主键）。
            await SeedHelper.InsertWithIdentityAsync(context, users);

            // 绑定基线角色（按角色名查询，避免硬编码主键与既有库错位）
            var roleNames = new[] { "SuperAdmin", "SystemAdmin", "Operator", "Auditor" };
            var roles = new List<ApplicationUserRole>();
            for (var i = 0; i < users.Count; i++)
            {
                var roleId = await context.Set<ApplicationRole>()
                    .Where(r => r.Name == roleNames[i])
                    .Select(r => r.Id)
                    .FirstOrDefaultAsync();
                if (roleId > 0)
                {
                    roles.Add(new ApplicationUserRole { UserId = users[i].Id, RoleId = roleId });
                }
            }

            if (roles.Count > 0)
            {
                await context.Set<ApplicationUserRole>().AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
        }

        private ApplicationUser CreateUser(int id, string username, long? orgId, DataScopeMode dataScope, string realName)
        {
            var user = new ApplicationUser
            {
                Id = id,
                UserName = username,
                NormalizedUserName = username.ToUpperInvariant(),
                Email = $"{username}@demo.com",
                NormalizedEmail = $"{username}@demo.com".ToUpperInvariant(),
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
            user.PasswordHash = passwordHasher.HashPassword(user, TestAuth.DefaultPassword);
            return user;
        }
    }
}
