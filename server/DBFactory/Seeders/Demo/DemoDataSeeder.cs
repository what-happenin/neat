using DBFactory.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Common.Enums;

namespace DBFactory.Seeders.Demo
{
    public partial class DemoDataSeeder : IDataSeeder
    {
        private readonly IDbContextFactory _contextFactory;

        public DemoDataSeeder(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public int Order => 100; // 放在较后执行

        public string Environment => "Development"; // 仅开发环境执行

        public async Task SeedAsync()
        {
            using var context = _contextFactory.CreateContext(Common.Enums.WriteRoRead.Write);
            
            // 1. 课程数据
            if (!await context.Set<Course>().AnyAsync())
            {
                await SeedTableAsync(context, Courses);
            }

            // 2. 题库数据
            if (!await context.Set<QuestionBank>().AnyAsync())
            {
                await SeedTableAsync(context, QuestionBanks);
            }

            // 3. 题目分类
            if (!await context.Set<QuestionCategory>().AnyAsync())
            {
                // 确保父子关系顺序：先插入Level=1的，再插入Level=2的...
                // 或者只要保存时 FK 约束不报错即可。
                // EF Core AddRange 通常能处理，但为了安全，我们可以按ID排序（假设ID体现了层级）
                // 我们的数据ID是手动指定的，且ParentId指向较小的ID，所以按ID排序是安全的。
                var sortedCats = QuestionCategories.OrderBy(c => c.Id).ToList();
                await SeedTableAsync(context, sortedCats);
            }

            // 4. 题目数据
            if (!await context.Set<Question>().AnyAsync())
            {
                await SeedTableAsync(context, Questions);
            }
        }

        private async Task SeedTableAsync<T>(AppDbContext context, List<T> data) where T : class
        {
            if (data == null || data.Count == 0) return;

            var entityType = context.Model.FindEntityType(typeof(T));
            if (entityType == null) return;

            var tableName = entityType.GetTableName();
            var schema = entityType.GetSchema() ?? "dbo";

            // 检查是否有自增主键
            var pk = entityType.FindPrimaryKey();
            bool hasIdentity = false;
            if (pk != null && pk.Properties.Count == 1)
            {
                var pkProp = pk.Properties[0];
                if (pkProp.ValueGenerated == ValueGenerated.OnAdd &&
                    (pkProp.ClrType == typeof(int) || pkProp.ClrType == typeof(long)))
                {
                    hasIdentity = true;
                }
            }

            var strategy = context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    // 开启 IDENTITY_INSERT
                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
                        try
                        {
                            // 针对 SQL Server
#pragma warning disable EF1002
                            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] ON");
#pragma warning restore EF1002
                        }
                        catch
                        {
                            // 忽略非 SQL Server 或权限问题
                        }
                    }

                    await context.Set<T>().AddRangeAsync(data);
                    await context.SaveChangesAsync();

                    // 关闭 IDENTITY_INSERT
                    if (hasIdentity && !string.IsNullOrEmpty(tableName))
                    {
                        try
                        {
#pragma warning disable EF1002
                            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] OFF");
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
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
