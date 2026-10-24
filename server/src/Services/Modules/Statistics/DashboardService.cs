using Contracts.Modules.Statistics;
using Core.Constants;
using Core.Infrastructure;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Parsing;
using DataAccess.Repositories;
using Domain.Dtos.Statistics;
using Domain.Entities.Identity;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Services.Foundation.Base;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Services.Modules.Statistics
{
    /// <summary>
    /// 首页统计服务实现：从登录日志/审计日志/用户/组织等数据源聚合站点级统计，结果缓存 5 分钟
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 统计口径为"站点级汇总"：用户总数等字段绕过数据权限过滤器，保留软删除过滤
    /// 2. 统计查询一律 AsNoTracking，不追踪实体
    /// 3. 低变化数据（趋势/分布/健康度）缓存 5 分钟，写操作不做主动失效，靠 TTL 兜底
    /// </remarks>
    public class DashboardService(Repository repository, ICacheService cacheService, IConfiguration configuration, TimeProvider timeProvider)
        : BaseService(repository, cacheService), IDashboardService
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly TimeProvider _timeProvider = timeProvider;

        /// <summary>
        /// 顶部统计卡：今日活跃登录数 / 用户总数 / 组织数量 / 近 7 天操作数
        /// </summary>
        public async Task<DashboardOverviewDto> GetOverviewAsync()
        {
            return await _cacheService.GetOrSetAsync(DashboardCacheKeys.Overview, async () =>
            {
                var today = _timeProvider.GetLocalNow().Date;

                // 今日活跃登录数：今日成功登录去重后的用户数
                var activeUsers = await _repository.Query<LoginLog>(asNoTracking: true)
                    .Where(log => log.LoginTime >= today && log.IsSuccess)
                    .Select(log => log.UserId)
                    .Distinct()
                    .CountAsync();

                // 用户总数：绕过数据权限（站点级汇总），保留软删除过滤（只算非软删用户）
                _repository.BypassQueryFilters(true);
                int userTotal;
                try
                {
                    userTotal = await _repository.CountAsync<ApplicationUser>(_ => true);
                }
                finally
                {
                    // 请求级标志用完还原，避免影响同请求后续查询
                    _repository.BypassQueryFilters(false);
                }

                var orgTotal = await _repository.CountAsync<OrgUnit>(_ => true);
                var operation7d = await _repository.CountAsync<AuditLogs>(log => log.CreatedTime >= _timeProvider.GetLocalNow().AddDays(-7));

                return new DashboardOverviewDto
                {
                    TodayActiveUsers = activeUsers,
                    UserTotal = userTotal,
                    OrgTotal = orgTotal,
                    Operation7d = operation7d
                };
            }, DashboardDefaults.CacheTtl) ?? new DashboardOverviewDto();
        }

        /// <summary>
        /// 登录趋势：按日统计登录次数，缺失天数补 0，保证折线连续
        /// </summary>
        /// <param name="days">统计天数（7/30/365，非法值回落 30）</param>
        /// <param name="onlySuccess">是否只统计成功登录（false=全部，true=仅 IsSuccess）</param>
        public async Task<List<TrendPointDto>> GetTrendsAsync(int days, bool onlySuccess = false)
        {
            days = ValidateDays(days, DashboardDefaults.MaxTrendDays);
            var start = _timeProvider.GetLocalNow().AddDays(1 - days).Date;
            var cacheKey = DashboardCacheKeys.Trends(days, onlySuccess);

            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                // 按日分组在 SQL 端完成，只回传有数据的天
                var query = _repository.Query<LoginLog>(asNoTracking: true)
                    .Where(log => log.LoginTime >= start);

                if (onlySuccess)
                {
                    query = query.Where(log => log.IsSuccess);
                }

                var groups = await query
                    .GroupBy(log => log.LoginTime.Date)
                    .Select(group => new { Date = group.Key, Count = group.Count() })
                    .ToListAsync();

                var map = groups.ToDictionary(group => group.Date);
                var points = new List<TrendPointDto>(days);
                for (var i = 0; i < days; i++)
                {
                    var day = start.AddDays(i);
                    points.Add(map.TryGetValue(day, out var item)
                        ? new TrendPointDto { Date = day.ToString("yyyy-MM-dd"), LoginCount = item.Count }
                        : new TrendPointDto { Date = day.ToString("yyyy-MM-dd"), LoginCount = 0 });
                }

                return points;
            }, DashboardDefaults.CacheTtl) ?? [];
        }

        /// <summary>
        /// 浏览器 UA 分布：近 N 天登录日志按浏览器家族关键词分类，Top5 + 其余归"其他"
        /// </summary>
        public async Task<List<DistributionItemDto>> GetLoginUaAsync(int days)
        {
            days = ValidateDays(days, DashboardDefaults.MaxTrendDays);
            var start = _timeProvider.GetLocalNow().AddDays(1 - days).Date;
            var cacheKey = DashboardCacheKeys.LoginUa(days);

            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                // 只拉非空 UserAgent 列做内存分类（量级为登录次数，可控）
                var agents = await _repository.Query<LoginLog>(asNoTracking: true)
                    .Where(log => log.LoginTime >= start && log.UserAgent != null)
                    .Select(log => log.UserAgent)
                    .ToListAsync();

                var counts = new Dictionary<string, int>();
                foreach (var agent in agents)
                {
                    var name = UserAgentClassifier.ClassifyBrowser(agent);
                    counts[name] = counts.GetValueOrDefault(name) + 1;
                }

                var ordered = counts.OrderByDescending(pair => pair.Value).ToList();
                var result = ordered.Take(5)
                    .Select(pair => new DistributionItemDto { Name = pair.Key, Value = pair.Value })
                    .ToList();
                var rest = ordered.Skip(5).Sum(pair => pair.Value);
                if (rest > 0)
                {
                    result.Add(new DistributionItemDto { Name = "其他", Value = rest });
                }

                return result;
            }, DashboardDefaults.CacheTtl) ?? [];
        }

        /// <summary>
        /// 系统健康度：近 N 天审计日志中 2xx 为正常、其余为异常
        /// </summary>
        public async Task<SystemHealthDto> GetHealthAsync(int days)
        {
            days = ValidateDays(days, DashboardDefaults.MaxHealthDays);
            var start = _timeProvider.GetLocalNow().AddDays(1 - days).Date;
            var cacheKey = DashboardCacheKeys.Health(days);

            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                var normal = await _repository.CountAsync<AuditLogs>(
                    log => log.CreatedTime >= start && log.StatusCode != null && log.StatusCode.StartsWith("2"));
                var total = await _repository.CountAsync<AuditLogs>(log => log.CreatedTime >= start);

                return new SystemHealthDto { Normal = normal, Abnormal = total - normal };
            }, DashboardDefaults.CacheTtl) ?? new SystemHealthDto();
        }

        /// <summary>
        /// 运行环境信息：.NET 版本 / 操作系统 / 数据库类型 / 磁盘使用率
        /// </summary>
        public Task<SystemEnvironmentDto> GetEnvironmentAsync()
        {
            return Task.FromResult(new SystemEnvironmentDto
            {
                Runtime = RuntimeInformation.FrameworkDescription,
                OsDescription = RuntimeInformation.OSDescription,
                DatabaseType = _configuration.GetConnectionString("DBType") ?? "SqlServer",
                // 产品版本号读 appsettings.json 的 App:Version（如 v0.1.11），与 git tag 同步；
                // 程序集版本（10.0.0）是 .NET SDK 版本不是产品版本，不作为展示来源
                AppVersion = _configuration["App:Version"]
                            ?? Assembly.GetEntryAssembly()?.GetName().Version?.ToString()
                            ?? typeof(DashboardService).Assembly.GetName().Version?.ToString(),
                DiskName = TryGetDiskName(),
                DiskUsedPercent = TryGetDiskUsedPercent()
            });
        }

        /// <summary>
        /// 校验统计天数（非法值回落默认天数）
        /// </summary>
        private static int ValidateDays(int days, int maxDays)
            => days >= 1 && days <= maxDays ? days : DashboardDefaults.DefaultDays;

        /// <summary>
        /// 当前工作盘磁盘使用率（容器/受限环境取不到返回 null）
        /// </summary>
        private static int? TryGetDiskUsedPercent()
        {
            try
            {
                var root = Path.GetPathRoot(Environment.CurrentDirectory);
                if (string.IsNullOrEmpty(root))
                {
                    return null;
                }

                var drive = new DriveInfo(root);
                if (!drive.IsReady || drive.TotalSize <= 0)
                {
                    return null;
                }

                return (int)Math.Round((double)(drive.TotalSize - drive.AvailableFreeSpace) / drive.TotalSize * 100);
            }
            catch
            {
                // 容器或受限权限拿不到磁盘信息，前端显示 --
                return null;
            }
        }

        /// <summary>
        /// 当前工作盘盘符名称（如 "C:\\" / "/"），容器/受限环境取不到返回 null
        /// </summary>
        private static string? TryGetDiskName()
        {
            try
            {
                var root = Path.GetPathRoot(Environment.CurrentDirectory);
                if (string.IsNullOrEmpty(root))
                {
                    return null;
                }

                var drive = new DriveInfo(root);
                return drive.IsReady ? drive.Name : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
