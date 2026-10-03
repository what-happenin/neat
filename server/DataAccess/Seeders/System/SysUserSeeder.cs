using Core.Enums;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.System
{
    public class SysUserSeeder(AppDbContext context, IPasswordHasher<ApplicationUser> passwordHasher) : IDataSeeder
    {
        private readonly AppDbContext _context = context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher = passwordHasher;

        public int Order => 3; // Run after SysOrgSeeder (Order 2)
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<ApplicationUser>().AnyAsync())
            {
                return;
            }

            // 1. Roles
            var roles = new List<ApplicationRole>
            {
                CreateRole(1, "SuperAdmin", "平台超级管理员", 1, (int)DataScopeMode.All),
                CreateRole(2, "SystemAdmin", "系统管理员", 1, (int)DataScopeMode.All),
                CreateRole(3, "Operator", "运维人员", 0, (int)DataScopeMode.OrgAndChild),
                CreateRole(4, "Auditor", "审计人员", 0, (int)DataScopeMode.OrgOnly)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, roles);

            // 2. Users
            var users = new List<ApplicationUser>
            {
                CreateUser(1, "superadmin", "Qwe!23", null, DataScopeMode.All),
                CreateUser(2, "admin", "Qwe!23", 1000, DataScopeMode.All),
                CreateUser(3, "operator", "Qwe!23", 1100, DataScopeMode.OrgAndChild),
                CreateUser(4, "auditor", "Qwe!23", 1200, DataScopeMode.OrgOnly)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, users);

            // 3. UserRoles
            var userRoles = new List<ApplicationUserRole>
            {
                new() { UserId = 1, RoleId = 1 },
                new() { UserId = 2, RoleId = 2 },
                new() { UserId = 3, RoleId = 3 },
                new() { UserId = 4, RoleId = 4 }
            };
            await _context.UserRoles.AddRangeAsync(userRoles);
            await _context.SaveChangesAsync();

            // 4. Managers
            var managers = new List<Managers>
            {
                CreateManager(1, 1, "NEAT 超级管理员", true),
                CreateManager(2, 2, "NEAT 系统管理员", false),
                CreateManager(3, 3, "NEAT 运维", false),
                CreateManager(4, 4, "NEAT 审计员", false)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, managers);
        }

        private ApplicationRole CreateRole(int id, string name, string description, byte isSystem = 0, int dataScope = 5)
        {
            return new ApplicationRole
            {
                Id = id,
                Name = name,
                NormalizedName = name.ToUpper(),
                Title = description,
                IsSystem = isSystem,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                CreatedTime = DateTime.UtcNow,
                SortOrder = id,
                DataScope = (DataScopeMode)dataScope,
                IsActive = true
            };
        }

        private ApplicationUser CreateUser(int id, string username, string password, long? orgId, DataScopeMode dataScope)
        {
            var user = new ApplicationUser
            {
                Id = id,
                UserName = username,
                NormalizedUserName = username.ToUpper(),
                Email = $"{username}@neat.com",
                NormalizedEmail = $"{username}@NEAT.COM".ToUpper(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                OrgId = orgId,
                Status = 0, // Normal
                DataScope = dataScope
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return user;
        }

        private Managers CreateManager(int id, int userId, string realName, bool isSuper)
        {
            var orgId = _context.Set<ApplicationUser>()
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.OrgId)
                .FirstOrDefault();

            return new Managers
            {
                Id = id,
                UserId = userId,
                RealName = realName,
                IsSuperAdmin = isSuper,
                IsAudit = 0,
                ManagerCode = $"M{id:D4}",
                AddTime = DateTime.Now,
                OrgId = orgId,
                CreateId = userId,
                CreatedBy = "system",
                CreatedTime = DateTime.UtcNow
            };
        }
    }
}
