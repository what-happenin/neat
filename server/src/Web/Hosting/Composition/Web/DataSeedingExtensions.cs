using DataAccess.Seeders;
using Serilog;

namespace Web.Hosting.Composition
{
    /// <summary>
    /// 数据种子初始化：按 Order 顺序执行匹配当前环境的 <see cref="IDataSeeder"/>。
    /// </summary>
    public static class DataSeedingExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            try
            {
                var seeders = scope.ServiceProvider.GetServices<IDataSeeder>()
                    .OrderBy(s => s.Order);

                foreach (var seeder in seeders)
                {
                    // 检查环境匹配
                    if (seeder.Environment == "All" || seeder.Environment.Equals(app.Environment.EnvironmentName, StringComparison.OrdinalIgnoreCase))
                    {
                        await seeder.SeedAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "数据种子初始化失败");
            }
        }
    }
}
