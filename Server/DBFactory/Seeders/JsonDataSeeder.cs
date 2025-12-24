using Common.Helpers;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using Model.Models.System;
using Model.Models.Manager;
using DBFactory.Database;

namespace DBFactory.Seeders
{
    public class JsonDataSeeder : IDataSeeder
    {
        private readonly AppDbContext _context;

        public JsonDataSeeder(AppDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // 确保数据库已创建
            // await _context.Database.EnsureCreatedAsync(); 
            // 注意：通常生产环境使用 Migration，不建议自动 EnsureCreated，这里仅做数据填充

            var seedPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
            if (!Directory.Exists(seedPath))
            {
                return;
            }

            // 按顺序填充，避免外键依赖问题
            await SeedEntityAsync<ApplicationRole>(seedPath, "roles.json");
            await SeedEntityAsync<ApplicationUser>(seedPath, "users.json");
            await SeedEntityAsync<ApplicationUserRole>(seedPath, "user_roles.json");
            await SeedEntityAsync<Managers>(seedPath, "managers.json");
            await SeedEntityAsync<SysConfig>(seedPath, "sysconfig.json");
            await SeedEntityAsync<Sites>(seedPath, "sites.json");
            await SeedEntityAsync<SiteChannels>(seedPath, "site_channels.json");
            await SeedEntityAsync<SiteMenus>(seedPath, "site_menus.json");
            await SeedEntityAsync<ManagerMenuModels>(seedPath, "manager_menu_models.json");
            await SeedEntityAsync<ManagerMenus>(seedPath, "manager_menus.json");
            await SeedEntityAsync<Payments>(seedPath, "payments.json");
            await SeedEntityAsync<NotifyTemplates>(seedPath, "notify_templates.json");
            await SeedEntityAsync<MemberGroups>(seedPath, "member_groups.json");
        }

        private async Task SeedEntityAsync<T>(string seedPath, string fileName) where T : class
        {
            // 如果表里已经有数据，则跳过
            if (await _context.Set<T>().AnyAsync())
            {
                return;
            }

            var filePath = Path.Combine(seedPath, fileName);
            if (!File.Exists(filePath))
            {
                return;
            }

            try
            {
                var content = await File.ReadAllTextAsync(filePath);
                var data = JsonHelper.ToJson<List<T>>(content);
                if (data != null && data.Any())
                {
                    // 对于自增主键，通常需要在插入前开启 IDENTITY_INSERT，或者依赖 EF Core 的处理
                    // EF Core AddRangeAsync 对于显式设置了主键值的实体，
                    // 如果数据库是 Identity 列，可能需要额外配置。
                    // 简单起见，这里假设 JSON 数据与数据库策略兼容，或者这是初始化数据。
                    
                    // 注意：对于 SqlServer，显式插入 Identity 列需要开启 IDENTITY_INSERT
                    // 但 EF Core 在 SaveChanges 时会自动处理（如果是显式值，它会尝试插入）
                    // 前提是 DatabaseGeneratedOption 设置正确。
                    
                    await _context.Set<T>().AddRangeAsync(data);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // 记录日志或忽略
                Console.WriteLine($"Seeding {fileName} failed: {ex.Message}");
            }
        }
    }
}
