using Core.Infrastructure.BackgroundJobs;
using DataAccess.Database;
using DataAccess.Repositories;
using Domain.Entities.System;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Services.BackgroundJobs.Scheduling;

namespace Web.Hosting.Composition.Infrastructure
{
    /// <summary>
    /// 周期任务启动初始化：DB 优先 + appsettings 一次性导入兜底。
    /// 调用时机：Program.cs 中 <c>SeedDataAsync</c> 之后、<see cref="WebApplication.Run"/> 之前。
    /// </summary>
    /// <remarks>
    /// 1. 首次启动（无 <c>RecurringJobSeedDone</c> 标记）时，把 appsettings RecurringJobs 中 DB 不存在的 JobId
    ///    一次性导入 <see cref="SysRecurringJob"/> 并写标记；此后再启动不再导入，删除 DB 记录重启不复活。
    /// 2. 周期任务注册以 DB 记录为唯一事实源（HangFire 原生表零改动）。
    /// </remarks>
    public static class RecurringJobStartupExtensions
    {
        /// <summary>一次性导入标记（SystemConfig 表 Type 值）</summary>
        private const string SeedDoneConfigKey = "RecurringJobSeedDone";

        /// <summary>
        /// 初始化周期任务：一次性种子导入（appsettings → DB，仅首次）+ 按 DB 注册调度器
        /// </summary>
        public static async Task InitializeHangfireRecurringJobsAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<Repository>();
            var recurring = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            var options = scope.ServiceProvider.GetRequiredService<IOptions<RecurringJobsOptions>>().Value;
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RecurringJobStartup");

            // 1) 一次性种子导入：仅当无标记时执行（幂等）；之后以 DB 为准，删除不复活
            var seedDone = await repository.QueryAsync<SystemConfig>(x => x.Type == SeedDoneConfigKey);
            if (seedDone == null)
            {
                var existingJobIds = await repository.Query<SysRecurringJob>(asNoTracking: true)
                    .Select(x => x.JobId)
                    .ToListAsync();

                var toSeed = options.Jobs
                    .Where(j => !string.IsNullOrWhiteSpace(j.Id) && !existingJobIds.Contains(j.Id))
                    .ToList();

                if (toSeed.Count > 0)
                {
                    var sort = 0;
                    foreach (var item in toSeed)
                    {
                        // 显示名/分组/描述在 appsettings 没有，注册器侧维护 JobId → 中文名映射兜底，其余留空待前端补全
                        var catalog = RecurringJobCatalog.Get(item.Id!);
                        await repository.AddAsync(new SysRecurringJob
                        {
                            JobId = item.Id!,
                            DisplayName = catalog?.DisplayName,
                            Tag = catalog?.Tag,
                            Description = catalog?.Description,
                            Cron = item.Cron ?? string.Empty,
                            Enabled = item.Enabled,
                            ArgsJson = item.Args is { Count: > 0 }
                                ? Core.Infrastructure.Serialization.JsonSerialization.SerializeJson(item.Args)
                                : null,
                            SortOrder = sort++,
                        }, autoSave: false);
                    }

                    await repository.SaveAsync();
                    logger.LogInformation("周期任务首次种子导入完成：共 {Count} 个", toSeed.Count);
                }

                // 无论是否有可导入项，均写一次性标记（防止后续启动反复扫描/复活已删除任务）
                await repository.AddAsync(new SystemConfig { Type = SeedDoneConfigKey, JsonData = "1" });
                logger.LogInformation("周期任务种子导入完成（一次性），后续以数据库配置为准");
            }

            // 2) 以 DB 为准注册调度器
            var jobs = await repository.Query<SysRecurringJob>(asNoTracking: true)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
                .ToListAsync();
            HangfireJobRegistrar.RegisterRecurringJobs(recurring, jobs, logger);
            logger.LogInformation("周期任务调度注册完成：共 {Count} 条 DB 配置", jobs.Count);
        }
    }
}