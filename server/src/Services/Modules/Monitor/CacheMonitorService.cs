using Contracts.Modules.Monitor;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Domain.Dtos.Config;
using Domain.Dtos.Monitor;
using Microsoft.Extensions.Options;

namespace Services.Modules.Monitor
{
    /// <summary>
    /// 缓存监控服务实现：仅当当前缓存实例为 Redis 时提供概览、键扫描与删除能力。
    /// </summary>
    public class CacheMonitorService(
        ICacheService cacheService,
        IOptions<CacheSettingsDto> cacheOptions) : ICacheMonitorService
    {
        private const string InMemoryUnavailableMessage = "当前为内存缓存模式，缓存监控需 Redis 缓存提供程序，请将 CacheSettings:Provider 设为 Redis。";
        private const string RedisFallbackUnavailableMessage = "当前 Redis 不可用，应用已回退到内存缓存，缓存监控暂不可用。";

        private readonly ICacheService _cacheService = cacheService;
        private readonly CacheSettingsDto _cacheOptions = cacheOptions.Value;

        /// <summary>
        /// 获取缓存监控概览。
        /// </summary>
        public async Task<CacheMonitorDto> GetOverviewAsync(int database = 0)
        {
            if (!TryGetRedisMonitor(out var redisMonitor, out var unavailableReason))
            {
                return new CacheMonitorDto
                {
                    Available = false,
                    UnavailableReason = unavailableReason,
                    Overview = BuildUnavailableOverview(database),
                };
            }

            var snapshot = await redisMonitor.GetInfoSnapshotAsync(database);
            return new CacheMonitorDto
            {
                Available = true,
                Overview = new CacheOverviewDto
                {
                    InstanceName = snapshot.InstanceName,
                    CurrentDatabase = snapshot.CurrentDatabase,
                    Status = "running",
                    RedisVersion = snapshot.RedisVersion,
                    Mode = snapshot.Mode,
                    Port = snapshot.Port,
                    KeyCount = snapshot.KeyCount,
                    ExpiringKeyCount = snapshot.ExpiringKeyCount,
                    UsedMemoryBytes = snapshot.UsedMemoryBytes,
                    MaxMemoryBytes = snapshot.MaxMemoryBytes,
                    MemoryUsagePercent = snapshot.MemoryUsagePercent,
                    ConnectedClients = snapshot.ConnectedClients,
                    NetworkInputKbps = snapshot.NetworkInputKbps,
                    NetworkOutputKbps = snapshot.NetworkOutputKbps,
                    UptimeInDays = snapshot.UptimeInDays,
                    AofEnabled = snapshot.AofEnabled,
                    AofStatus = snapshot.AofStatus,
                    RdbStatus = snapshot.RdbStatus,
                    LastRdbSaveTime = snapshot.LastRdbSaveTime?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    Databases = snapshot.Databases
                        .Select(static x => new CacheDatabaseDto
                        {
                            Db = x.Db,
                            Name = $"db{x.Db}",
                            KeyCount = x.Keys,
                            ExpiringKeyCount = x.Expires,
                            AvgTtlMilliseconds = x.AvgTtlMilliseconds,
                        })
                        .ToList(),
                },
                CommandStats = snapshot.CommandStats
                    .Select(static x => new CacheCommandStatDto
                    {
                        Command = x.Command,
                        Calls = x.Calls,
                        UsecPerCall = x.UsecPerCall,
                    })
                    .ToList(),
            };
        }

        /// <summary>
        /// 获取缓存键列表。
        /// </summary>
        public async Task<CacheKeyListDto> GetKeysAsync(CacheKeyQueryParameter param)
        {
            ArgumentNullException.ThrowIfNull(param);

            var redisMonitor = RequireRedisMonitor();
            var result = await redisMonitor.ScanKeysAsync(new RedisScanQuery
            {
                Database = Math.Max(0, param.Db),
                Pattern = string.IsNullOrWhiteSpace(param.Pattern) ? "*" : param.Pattern.Trim(),
                Type = NormalizeType(param.Type),
                Keyword = param.Keyword?.Trim(),
                Group = param.Group?.Trim(),
                Cursor = param.Cursor,
                Count = Math.Clamp(param.Count, 20, 200),
            });

            return new CacheKeyListDto
            {
                Cursor = result.Cursor,
                NextCursor = result.NextCursor,
                HasMore = result.HasMore,
                TotalCount = result.TotalCount,
                LoadedCount = result.LoadedCount,
                Items = result.Items
                    .Select(static x => new CacheKeyItemDto
                    {
                        Key = x.Key,
                        Type = x.Type,
                        TtlMilliseconds = x.TtlMilliseconds,
                        SizeBytes = x.SizeBytes,
                        Value = x.Value,
                    })
                    .ToList(),
                Groups = result.Groups
                    .Select(static x => new CacheKeyGroupDto
                    {
                        Name = x.Name,
                        Count = x.Count,
                    })
                    .ToList(),
            };
        }

        /// <summary>
        /// 删除单个缓存键。
        /// </summary>
        public async Task<CacheKeyMutationResultDto> DeleteKeyAsync(int database, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ResponseException("缓存键不能为空", ErrorCode.ParamError);
            }

            var redisMonitor = RequireRedisMonitor();
            var removed = await redisMonitor.DeleteKeyAsync(Math.Max(0, database), key.Trim());
            return new CacheKeyMutationResultDto { RemovedCount = removed ? 1 : 0 };
        }

        /// <summary>
        /// 批量删除缓存键。
        /// </summary>
        public async Task<CacheKeyMutationResultDto> DeleteKeysAsync(CacheKeyBatchDeleteRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (request.Keys.Count == 0)
            {
                throw new ResponseException("请选择至少一个缓存键", ErrorCode.ParamError);
            }

            var redisMonitor = RequireRedisMonitor();
            var removed = await redisMonitor.DeleteKeysAsync(Math.Max(0, request.Db), request.Keys);
            return new CacheKeyMutationResultDto { RemovedCount = removed };
        }

        /// <summary>
        /// 按筛选条件清空缓存键。
        /// </summary>
        public async Task<CacheKeyMutationResultDto> FlushKeysAsync(CacheKeyFlushRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            var redisMonitor = RequireRedisMonitor();
            var removed = await redisMonitor.FlushKeysAsync(new RedisScanQuery
            {
                Database = Math.Max(0, request.Db),
                Pattern = string.IsNullOrWhiteSpace(request.Pattern) ? "*" : request.Pattern.Trim(),
                Type = NormalizeType(request.Type),
                Keyword = request.Keyword?.Trim(),
                Group = request.Group?.Trim(),
                Cursor = 0,
                Count = 200,
            });

            return new CacheKeyMutationResultDto { RemovedCount = removed };
        }

        /// <summary>
        /// 必须获取 Redis 监控实现，否则抛不支持异常，由控制器映射为 409。
        /// </summary>
        private IRedisCacheMonitorService RequireRedisMonitor()
        {
            if (TryGetRedisMonitor(out var redisMonitor, out var unavailableReason))
            {
                return redisMonitor;
            }

            throw new NotSupportedException(unavailableReason);
        }

        /// <summary>
        /// 检测当前缓存实例是否具备 Redis 监控能力。
        /// </summary>
        private bool TryGetRedisMonitor(out IRedisCacheMonitorService redisMonitor, out string unavailableReason)
        {
            if (_cacheService is IRedisCacheMonitorService supportedMonitor)
            {
                redisMonitor = supportedMonitor;
                unavailableReason = string.Empty;
                return true;
            }

            redisMonitor = null!;
            unavailableReason = string.Equals(_cacheOptions.Provider, "Redis", StringComparison.OrdinalIgnoreCase)
                ? RedisFallbackUnavailableMessage
                : InMemoryUnavailableMessage;
            return false;
        }

        /// <summary>
        /// 构造不可用态概览。
        /// </summary>
        private CacheOverviewDto BuildUnavailableOverview(int database)
        {
            var instanceName = string.IsNullOrWhiteSpace(_cacheOptions.InstanceName) ? "Neat:" : _cacheOptions.InstanceName!;
            return new CacheOverviewDto
            {
                InstanceName = instanceName.EndsWith(':') ? instanceName : $"{instanceName}:",
                CurrentDatabase = Math.Max(0, database),
                Status = "unavailable",
            };
        }

        /// <summary>
        /// 规范化 Redis 类型过滤值。
        /// </summary>
        private static string? NormalizeType(string? type)
        {
            if (string.IsNullOrWhiteSpace(type))
            {
                return null;
            }

            var normalized = type.Trim().ToLowerInvariant();
            return normalized is "string" or "hash" or "list" or "set" or "zset" ? normalized : null;
        }
    }
}
