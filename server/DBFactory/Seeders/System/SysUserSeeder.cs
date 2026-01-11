using DBFactory.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Model.Entities.Manager;
using Model.Entities.System;
using Model.Enums.System;

namespace DBFactory.Seeders.System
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
                CreateRole(1, "SuperAdmin", "超级管理员"),
                CreateRole(2, "SchoolAdmin", "校级管理员"),
                CreateRole(3, "Teacher", "教师"),
                CreateRole(4, "DeptManager", "部门经理"),
                CreateRole(5, "Employee", "普通员工")
            };
            await SeedHelper.InsertWithIdentityAsync(_context, roles);

            // 2. Users
            var users = new List<ApplicationUser>
            {
                // admin - SuperAdmin (No Org)
                CreateUser(1, "admin", "admin", null),
                // schooladmin - Org 100 (Neat 示范实验小学)
                CreateUser(2, "schooladmin", "123456", 100),
                // teacher - Org 111 (一年级1班)
                CreateUser(3, "teacher", "123456", 111),
                // deptleader - Org 1020 (技术中心)
                CreateUser(4, "deptleader", "123456", 1020),
                // sales - Org 10311 (杭州分部)
                CreateUser(5, "sales", "123456", 10311)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, users);

            // 3. UserRoles
            var userRoles = new List<ApplicationUserRole>
            {
                new() { UserId = 1, RoleId = 1 },
                new() { UserId = 2, RoleId = 2 },
                new() { UserId = 3, RoleId = 3 },
                new() { UserId = 4, RoleId = 4 },
                new() { UserId = 5, RoleId = 5 }
            };
            await _context.UserRoles.AddRangeAsync(userRoles);
            await _context.SaveChangesAsync();

            // 4. Managers
            var managers = new List<Managers>
            {
                CreateManager(1, 1, "超级管理员", true),
                CreateManager(2, 2, "校管理员", false),
                CreateManager(3, 3, "张老师", false),
                CreateManager(4, 4, "李经理", false),
                CreateManager(5, 5, "王销售", false)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, managers);
        }

        private ApplicationRole CreateRole(int id, string name, string description)
        {
            return new ApplicationRole
            {
                Id = id,
                Name = name,
                NormalizedName = name.ToUpper(),
                Title = description,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
        }

        private ApplicationUser CreateUser(int id, string username, string password, long? orgId)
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
                Status = 0 // Normal
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return user;
        }

        private Managers CreateManager(int id, int userId, string realName, bool isSuper)
        {
            return new Managers
            {
                Id = id,
                UserId = userId,
                RealName = realName,
                IsSuperAdmin = isSuper,
                IsAudit = 0,
                ManagerCode = $"M{id:D4}",
                AddTime = DateTime.Now,
                CreateId = 1,
                CreatedBy = "system",
                CreatedTime = DateTime.UtcNow
            };
        }
    }
}
