using Common.Helpers;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.Entities.System;
using Model.Entities.Manager;
using DBFactory.Database;

namespace DBFactory.Seeders
{
    public class JsonDataSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        // JSON 数据通常作为基础数据，优先级较低（先执行）或作为默认数据
        // 这里设定为 1，确保最先执行
        public int Order => 1;
        public string Environment => "All";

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
                    // 检测是否存在自增主键
                    var entityType = _context.Model.FindEntityType(typeof(T));
                    var tableName = entityType?.GetTableName();
                    var schema = entityType?.GetSchema() ?? "dbo";
                    
                    bool hasIdentity = false;
                    var pk = entityType?.FindPrimaryKey();
                    if (pk != null && pk.Properties.Count == 1)
                    {
                        var pkProp = pk.Properties[0];
                        // 判断是否为自增: int/long 且 ValueGenerated.OnAdd
                        if (pkProp.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd && 
                            (pkProp.ClrType == typeof(int) || pkProp.ClrType == typeof(long)))
                        {
                            hasIdentity = true;
                        }
                    }

                    // 使用显式事务确保 IDENTITY_INSERT 在同一个会话/事务中生效
                    var strategy = _context.Database.CreateExecutionStrategy();
                    await strategy.ExecuteAsync(async () =>
                    {
                        using var transaction = await _context.Database.BeginTransactionAsync();
                        try
                        {
                            // 开启 IDENTITY_INSERT
                            if (hasIdentity && !string.IsNullOrEmpty(tableName))
                            {
                                try
                                {
                                    // 针对 SQL Server
#pragma warning disable EF1002
                                    await _context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] ON");
#pragma warning restore EF1002
                                }
                                catch
                                {
                                    // 忽略错误（可能是权限不足或非 SQL Server）
                                }
                            }

                            await _context.Set<T>().AddRangeAsync(data);
                            await _context.SaveChangesAsync();

                            // 关闭 IDENTITY_INSERT
                            if (hasIdentity && !string.IsNullOrEmpty(tableName))
                            {
                                try
                                {
                                    //抑制 EF Core SQL 注入警告 由于这是一个 Seeder（数据种子），表名来自代码配置而非用户输入
#pragma warning disable EF1002
                                    await _context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] OFF");
#pragma warning restore EF1002
                                }
                                catch
                                {
                                    // 忽略
                                }
                            }
                            
                            await transaction.CommitAsync();
                        }
                        catch
                        {
                            // 回滚事务
                            await transaction.RollbackAsync();
                            throw; // 重新抛出异常以便外部捕获
                        }
                    });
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
