using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DataAccess.Database;
using System.Linq;
using Domain.Entities.System;
using Microsoft.AspNetCore.Identity;
using Core.Enums;
using Domain.Entities.Manager;
using Core.Infrastructure.Cache;
using Domain.Dtos.Login;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System;
using DataAccess.Seeders.System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Domain.Enums.System;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 自定义 Web 应用程序工厂，用于集成测试
    /// 负责配置内存数据库和初始化测试数据
    /// </summary>
    public class CustomWebApplicationFactory<TProgram> 
        : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // 1. 移除真实的数据库上下文配置
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // 2. 添加内存数据库用于测试
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting")
                           .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                });

                // 3. 构建 ServiceProvider 以便初始化数据库
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.EnsureCreated();
                    
                    // 4. Seed 基础测试数据
                    SeedAdminUser(db, scope.ServiceProvider);
                    
                    // 5. Seed 组织架构数据 (Org)
                    // 手动 Seed 以避免 InMemory 数据库不支持事务和 Raw SQL 的问题
                    SeedSysOrg(db);
                    
                    // TODO: 待添加字典 (Dict) 数据 Seeding (目前系统中暂无字典实体)
                }
            });
        }

        private void SeedSysOrg(AppDbContext db)
        {
            if (db.Set<SysOrg>().IgnoreQueryFilters().Any()) return;

            var orgs = new List<SysOrg>();

            SysOrg Create(long id, string name, string code, long? parentId, OrgType type)
            {
                return new SysOrg
                {
                    Id = id,
                    Name = name,
                    Code = code,
                    ParentId = parentId,
                    Type = type,
                    IsActive = true,
                    SortOrder = (int)id,
                    CreatedTime = DateTime.UtcNow,
                    CreateId = 1 // Admin
                };
            }

            // 1. Neat 示范实验小学
            var school1 = Create(100, "Neat 示范实验小学", "SCH001", null, OrgType.School);
            orgs.Add(school1);
            orgs.Add(Create(110, "一年级", "SCH001_G1", 100, OrgType.Department));
            orgs.Add(Create(111, "一年级1班", "SCH001_G1_C1", 110, OrgType.Class));
            orgs.Add(Create(112, "一年级2班", "SCH001_G1_C2", 110, OrgType.Class));

            // 2. 未来科技大学
            var school2 = Create(200, "未来科技大学", "SCH002", null, OrgType.School);
            orgs.Add(school2);
            orgs.Add(Create(201, "电气1班", "SCH002_C1", 200, OrgType.Class));

            // 3. 简序科技
            var comp1 = Create(1000, "简序科技", "COMP001", null, OrgType.Company);
            orgs.Add(comp1);
            var comp1_tech = Create(1020, "技术中心", "COMP001_TECH", 1000, OrgType.Department);
            orgs.Add(comp1_tech);
            orgs.Add(Create(1021, "研发部", "COMP001_DEV", 1020, OrgType.Department));

            // Generate Paths
            var dict = orgs.ToDictionary(x => x.Id);
            foreach (var org in orgs)
            {
                if (!org.ParentId.HasValue)
                {
                    org.Level = 1;
                    org.Path = $",{org.Id},";
                }
                else if (dict.TryGetValue(org.ParentId.Value, out var parent))
                {
                    org.Level = parent.Level + 1;
                    org.Path = parent.Path + org.Id + ",";
                }
            }

            db.AddRange(orgs);
            db.SaveChanges();
        }

        private void SeedAdminUser(AppDbContext db, IServiceProvider sp)
        {
            if (!db.Users.Any(u => u.UserName == "admin"))
            {
                var hasher = sp.GetRequiredService<IPasswordHasher<ApplicationUser>>();
                
                // Create Role
                var role = new ApplicationRole
                {
                    Id = 1,
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN",
                    Title = "超级管理员",
                    DataScope = DataScopeMode.All,
                    IsActive = true,
                    IsSystem = 1,
                    CreatedTime = DateTime.UtcNow,
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                };
                
                if (!db.Roles.Any(r => r.Name == "SuperAdmin"))
                {
                    db.Roles.Add(role);
                }

                // Create User
                var user = new ApplicationUser
                {
                    Id = 1,
                    UserName = "admin",
                    NormalizedUserName = "ADMIN",
                    Email = "admin@neat.com",
                    NormalizedEmail = "ADMIN@NEAT.COM",
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    DataScope = DataScopeMode.All,
                    Status = 0,
                };
                user.PasswordHash = hasher.HashPassword(user, "123456");

                db.Users.Add(user);

                // User Role
                db.UserRoles.Add(new ApplicationUserRole { UserId = user.Id, RoleId = role.Id });

                // Manager Profile
                db.Managers.Add(new Managers 
                { 
                    Id = 1, 
                    UserId = user.Id, 
                    RealName = "Super Admin", 
                    IsSuperAdmin = true,
                    ManagerCode = "M0001",
                    CreatedTime = DateTime.UtcNow,
                    AddTime = DateTime.Now
                });

                db.SaveChanges();
            }
        }

        /// <summary>
        /// 一键登录辅助方法
        /// </summary>
        public async Task AuthenticateAsync(HttpClient client, string username = "admin", string password = "123456")
        {
            // 1. 设置验证码缓存
            var cache = Services.GetRequiredService<ICacheService>();
            var codeKey = Guid.NewGuid().ToString();
            var codeValue = "1234";
            await cache.SetAsync(codeKey, codeValue, TimeSpan.FromMinutes(5));

            // 2. 调用登录接口
            var loginDto = new LoginDto
            {
                UserName = username,
                Password = password,
                CodeKey = codeKey,
                CodeValue = codeValue
            };

            var response = await client.PostAsJsonAsync("/api/system/auth/login", loginDto);
            response.EnsureSuccessStatusCode();

            // 3. 解析 Token 并设置 Header
            var tokenResult = await response.Content.ReadFromJsonAsync<Tokens>();
            if (tokenResult != null && !string.IsNullOrEmpty(tokenResult.AccessToken))
            {
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", tokenResult.AccessToken);
            }
        }
    }
}
