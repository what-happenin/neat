using DataAccess.Seeders;
using Serilog;

namespace Web.Hosting.Composition
{
    /// <summary>
    /// 数据种子初始化：按 Order 顺序执行匹配当前环境的 <see cref="IDataSeeder"/>。
    /// 失败策略（2026-12-13 加固）：不再「一个失败吞掉整条链」——每个 seeder 独立 try/catch，
    /// 单个失败记录完整堆栈、其余继续执行，最终汇总「成功数/失败数/失败名单」到日志，
    /// 让「菜单/权限等种子数据没种上」可一眼发现（历史教训：OrgSeeder 炸一次，全链静默跳过）。
    /// </summary>
    public static class DataSeedingExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var seeders = scope.ServiceProvider.GetServices<IDataSeeder>()
                .OrderBy(s => s.Order);

            var results = new List<(string Name, Exception? Error)>();
            foreach (var seeder in seeders)
            {
                // 检查环境匹配
                if (seeder.Environment != "All" && !seeder.Environment.Equals(app.Environment.EnvironmentName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var name = seeder.GetType().Name;
                try
                {
                    await seeder.SeedAsync();
                    results.Add((name, null));
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "数据种子初始化失败：{Seeder}", name);
                    results.Add((name, ex));
                }
            }

            var failed = results.Where(r => r.Error != null).ToList();
            if (failed.Count > 0)
            {
                Log.Error(
                    "数据种子初始化完成，共 {Total} 个，失败 {Failed} 个：{Names}。缺数据的菜单/权限请检查上面各 seeder 堆栈。",
                    results.Count, failed.Count, string.Join(", ", failed.Select(f => f.Name)));
            }
            else
            {
                Log.Information("数据种子初始化完成，共 {Count} 个全部成功", results.Count);
            }
        }
    }
}
