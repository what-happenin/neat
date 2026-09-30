using Core.Enums;
using DataAccess.Database;
using Domain.Entities.Manager;
using Domain.Entities.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Data
{
    /// <summary>
    /// 测试数据工厂：在当前测试事务内造"额外"数据（走真实 SaveChanges，触发 AuditInterceptor 与雪花ID），
    /// 结束随事务回滚、无需手工清理。基线用户/组织/角色由生产 <c>IDataSeeder</c> 提供（账号常量见 <c>TestAuth</c>）。
    /// </summary>
    public static class TestDataFactory
    {
        /// <summary>基线账号统一密码（来自 SysUserSeeder）。</summary>
        public const string DefaultPassword = "Qwe!23";

        /// <summary>
        /// 造一个管理员（ApplicationUser + Managers + 角色绑定），用于数据权限/授权测试。
        /// 不显式设置主键，交给数据库标识列生成，避免与生产不一致。
        /// </summary>
        /// <param name="sp">DI 作用域（一般由 <c>WithScope</c> 提供）。</param>
        /// <param name="userName">登录名前缀（会自动追加唯一后缀）。</param>
        /// <param name="password">密码（默认与基线一致）。</param>
        /// <param name="orgId">所属组织（用于数据权限边界）。</param>
        /// <param name="superAdmin">是否超级管理员。</param>
        /// <param name="roleName">绑定的角色名（默认 SuperAdmin，须为已播种角色）。</param>
        /// <param name="dataScope">数据范围。</param>
        public static async Task<Managers> SeedManagerAsync(
            IServiceProvider sp,
            string? userName = null,
            string password = DefaultPassword,
            long? orgId = null,
            bool superAdmin = false,
            string roleName = "SuperAdmin",
            DataScopeMode dataScope = DataScopeMode.All)
        {
            var db = sp.GetRequiredService<AppDbContext>();
            var hasher = sp.GetRequiredService<IPasswordHasher<ApplicationUser>>();

            var suffix = TestId.UniqueSuffix();
            var name = (userName ?? "tm") + suffix;

            var user = new ApplicationUser
            {
                UserName = name,
                NormalizedUserName = name.ToUpperInvariant(),
                Email = name + "@neat.test",
                NormalizedEmail = (name + "@neat.test").ToUpperInvariant(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                OrgId = orgId,
                Status = 0,
                DataScope = dataScope
            };
            user.PasswordHash = hasher.HashPassword(user, password);

            db.Set<ApplicationUser>().Add(user);
            await db.SaveChangesAsync();

            var role = await db.Set<ApplicationRole>().FirstOrDefaultAsync(r => r.Name == roleName);
            if (role != null)
            {
                db.Set<ApplicationUserRole>().Add(new ApplicationUserRole { UserId = user.Id, RoleId = role.Id });
            }

            var manager = new Managers
            {
                UserId = user.Id,
                RealName = name,
                IsSuperAdmin = superAdmin,
                IsAudit = 0,
                ManagerCode = "T" + user.Id,
                AddTime = DateTime.Now,
                OrgId = orgId,
                CreateId = user.Id,
                CreatedBy = "test",
                CreatedTime = DateTime.UtcNow
            };
            db.Set<Managers>().Add(manager);
            await db.SaveChangesAsync();

            return manager;
        }
    }
}
