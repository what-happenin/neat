using Core.Enums;
using DataAccess.Database;
using Domain.Entities.Identity;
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
        /// <summary>
        /// 基线账号统一密码（来自 SysUserSeeder）。
        /// </summary>
        public const string DefaultPassword = "Qwe!23";

        /// <summary>
        /// 造一个用户（ApplicationUser + 角色绑定），用于数据权限/授权测试。
        /// 表合并后用户档案字段（RealName/IsAudit/UserCode）直接落在 User 表，不再有独立档案表。
        /// 不显式设置主键，交给数据库标识列生成，避免与生产不一致。
        /// </summary>
        /// <param name="sp">DI 作用域（一般由 <c>WithScope</c> 提供）。</param>
        /// <param name="userName">登录名前缀（会自动追加唯一后缀）。</param>
        /// <param name="password">密码（默认与基线一致）。</param>
        /// <param name="orgId">所属组织（用于数据权限边界）。</param>
        /// <param name="superAdmin">是否超级管理员。</param>
        /// <param name="roleName">绑定的角色名（默认 SuperAdmin，须为已播种角色）。</param>
        /// <param name="dataScope">数据范围。</param>
        public static async Task<ApplicationUser> SeedManagerAsync(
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
                DataScope = dataScope,
                // RealName / UserCode 列宽均为 30，而登录名带唯一后缀后可达 35，必须截断（否则写库直接报 truncated）
                RealName = Truncate(name, 30),
                IsAudit = 0,
                UserCode = Truncate("T" + suffix, 30)
            };
            user.PasswordHash = hasher.HashPassword(user, password);

            db.Set<ApplicationUser>().Add(user);
            await db.SaveChangesAsync();

            var role = await db.Set<ApplicationRole>().FirstOrDefaultAsync(r => r.Name == roleName);
            if (role != null)
            {
                db.Set<ApplicationUserRole>().Add(new ApplicationUserRole { UserId = user.Id, RoleId = role.Id });
                await db.SaveChangesAsync();
            }

            return user;
        }

        /// <summary>
        /// 按列宽截断，避免测试造数触发 nvarchar 截断异常。
        /// </summary>
        private static string Truncate(string value, int maxLength)
            => value.Length <= maxLength ? value : value[..maxLength];
    }
}


