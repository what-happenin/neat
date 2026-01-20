using Core.Enums;
using DataAccess.Database;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Manager;
using Domain.Entities.System;
using Domain.Enums.System;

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
                CreateRole(1, "SuperAdmin", "超级管理员", 1, 1), // All
                CreateRole(2,"SystemAdmin","系统管理员", 1, 1), // All
                CreateRole(3, "SchoolAdmin", "校级管理员", 0, 2), // DeptAndChild
                CreateRole(4, "Teacher", "教师", 0, 4), // Self
                CreateRole(5, "DeptManager", "部门经理", 0, 3), // Dept
                CreateRole(6, "Employee", "普通员工", 0, 4), // Self
                CreateRole(7, "Member", "会员", 1, 4), // Self
            };
            await SeedHelper.InsertWithIdentityAsync(_context, roles);

            // 2. Users
            var users = new List<ApplicationUser>
            {
                // admin - SuperAdmin (No Org)
                CreateUser(1, "superadmin", "Qwe!23", null, DataScopeMode.All),
                // systemadmin - Org 100 (No Org)
                CreateUser(2, "admin", "Qwe!23", null, DataScopeMode.All),
                // schooladmin - Org 100 (Neat 示范实验小学)
                CreateUser(3, "schooladmin", "Qwe!23", 100, DataScopeMode.OrgAndChild),
                // teacher - Org 111 (一年级1班)
                CreateUser(4, "teacher", "Qwe!23", 111, DataScopeMode.Self),
                // deptleader - Org 1020 (技术中心)
                CreateUser(5, "deptleader", "Qwe!23", 1020, DataScopeMode.OrgOnly),
                // sales - Org 10311 (杭州分部)
                CreateUser(6, "sales", "Qwe!23", 10311, DataScopeMode.Self)
            };
            await SeedHelper.InsertWithIdentityAsync(_context, users);

            // 3. UserRoles
            var userRoles = new List<ApplicationUserRole>
            {
                new() { UserId = 1, RoleId = 1 }, // superadmin - SuperAdmin
                new() { UserId = 2, RoleId = 2 }, // admin - SystemAdmin
                new() { UserId = 3, RoleId = 3 }, // schooladmin - SchoolAdmin
                new() { UserId = 4, RoleId = 4 }, // teacher - Teacher
                new() { UserId = 5, RoleId = 5 }, // deptleader - DeptManager
                new() { UserId = 6, RoleId = 6 }  // sales - Employee
            };
            await _context.UserRoles.AddRangeAsync(userRoles);
            await _context.SaveChangesAsync();

            // 4. Managers
            var managers = new List<Managers>
            {
                CreateManager(1, 1, "超级管理员", true),
                CreateManager(2, 2, "系统管理员", false),
                CreateManager(3, 3, "校管理员", false),
                CreateManager(4, 4, "张老师", false),
                CreateManager(5, 5, "李经理", false),
                CreateManager(6, 6, "王销售", false)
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
