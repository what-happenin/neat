using Core.Infrastructure.Serialization;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Core.Infrastructure.Cache
{
    /// <summary>
    /// Redis 分布式缓存实现（多实例部署下的统一缓存）
    /// - 读写由 <see cref="IDistributedCache"/>（StackExchange.Redis 提供程序）承载，Key 自动携带 InstanceName 前缀
    /// - 按模式删除基于 <see cref="IConnectionMultiplexer"/> 的 SCAN 游标扫描，避免 KEYS 命令阻塞 Redis
    /// - Redis 运行期不可用时按配置回退到内存实现，避免缓存故障扩散为业务故障
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IConnectionMultiplexer? _connection;
        private readonly ILogger<RedisCacheService>? _logger;
        private readonly ICacheService? _fallback;
        private readonly string _keyPrefix;
        private readonly TimeSpan? _defaultExpiry;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cache">分布式缓存（Redis 提供程序）</param>
        /// <param name="connection">Redis 连接句柄，用于按模式扫描 Key；为空时降级为精确删除</param>
        /// <param name="keyPrefix">与 IDistributedCache 的 InstanceName 保持一致的前缀，用于防止误删共享实例中其他应用的 Key</param>
        /// <param name="defaultExpiry">未显式指定过期时间时使用的默认过期时间；为空表示不过期</param>
        /// <param name="fallback">Redis 故障时的回退实现；为空表示故障时直接抛出</param>
        /// <param name="logger">日志</param>
        public RedisCacheService(
            IDistributedCache cache,
            IConnectionMultiplexer? connection = null,
            string? keyPrefix = null,
            TimeSpan? defaultExpiry = null,
            ICacheService? fallback = null,
            ILogger<RedisCacheService>? logger = null)
        {
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _connection = connection;
            _keyPrefix = keyPrefix ?? string.Empty;
            _defaultExpiry = defaultExpiry;
            _fallback = fallback;
            _logger = logger;
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        public async Task<T?> GetAsync<T>(string cacheKey)
        {
            try
            {
                var json = await _cache.GetStringAsync(cacheKey);
                if (string.IsNullOrEmpty(json))
                {
                    return default;
                }

                return json.DeserializeJson<T>();
            }
            catch (Exception ex)
            {
                LogFailure(ex, nameof(GetAsync), cacheKey);
                if (_fallback != null)
                {
                    return await _fallback.GetAsync<T>(cacheKey);
                }

                throw;
            }
        }

        /// <summary>
        /// 读取或写入缓存（Cache-Aside）
        /// Redis 为跨实例共享缓存，未命中时直接回源，无需内存实现的 Key 级别本地锁
        /// </summary>
        public async Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> retrieveFunc, TimeSpan? expiry = null)
        {
            // GetAsync/SetAsync 内部已消化 Redis 故障（回退或抛出），此处保持 Cache-Aside 主流程
            var cached = await GetAsync<T>(cacheKey);
            if (cached != null)
            {
                return cached;
            }

            var data = await retrieveFunc();
            if (data == null)
            {
                return default;
            }

            await SetAsync(cacheKey, data, expiry);
            return data;
        }

        /// <summary>
        /// 写入缓存
        /// </summary>
        public async Task SetAsync<T>(string cacheKey, T data, TimeSpan? expiry = null)
        {
            if (data == null)
            {
                return;
            }

            try
            {
                var options = new DistributedCacheEntryOptions();
                var ttl = expiry ?? _defaultExpiry;
                if (ttl.HasValue && ttl.Value > TimeSpan.Zero)
                {
                    options.AbsoluteExpirationRelativeToNow = ttl;
                }

                await _cache.SetStringAsync(cacheKey, data.SerializeJson(), options);
            }
            catch (Exception ex)
            {
                LogFailure(ex, nameof(SetAsync), cacheKey);
                if (_fallback != null)
                {
                    await _fallback.SetAsync(cacheKey, data, expiry);
                    return;
                }
                throw;
            }
        }

        /// <summary>
        /// 删除缓存项
        /// </summary>
        public async Task RemoveAsync(string cacheKey)
        {
            try
            {
                await _cache.RemoveAsync(cacheKey);
            }
            catch (Exception ex)
            {
                LogFailure(ex, nameof(RemoveAsync), cacheKey);
                if (_fallback != null)
                {
                    await _fallback.RemoveAsync(cacheKey);
                    return;
                }
                throw;
            }
        }

        /// <summary>
        /// 根据模式删除缓存项
        /// 使用 SCAN 游标逐批扫描（KEYS 命令会阻塞 Redis，禁止在生产使用）
        /// </summary>
        public async Task RemovePatternAsync(string pattern)
        {
            try
            {
                if (_connection == null || !_connection.IsConnected)
                {
                    // 无可用连接句柄时无法扫描，降级为按精确 Key 删除
                    await _cache.RemoveAsync(pattern);
                    return;
                }

                var database = _connection.GetDatabase();
                var server = _connection.GetServer(_connection.GetEndPoints().First());

                // 与 IDistributedCache 的 Key 前缀对齐，并按「包含」语义匹配（与内存实现的 Regex 行为保持一致）
                var matchPattern = $"{_keyPrefix}*{pattern}*";
                var removed = 0;

                await foreach (var key in server.KeysAsync(database: database.Database, pattern: matchPattern, pageSize: 500))
                {
                    // 共享实例中可能存在同名前缀的其他应用数据，仅删除本实例命名空间内的 Key
                    if (!string.IsNullOrEmpty(_keyPrefix)
                        && !key.ToString().StartsWith(_keyPrefix, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    if (await database.KeyDeleteAsync(key))
                    {
                        removed++;
                    }
                }

                _logger?.LogInformation("Redis 缓存按模式清理完成：{Pattern}，命中 {Count} 个 Key", pattern, removed);
            }
            catch (Exception ex)
            {
                LogFailure(ex, nameof(RemovePatternAsync), pattern);
                if (_fallback != null)
                {
                    await _fallback.RemovePatternAsync(pattern);
                    return;
                }
                throw;
            }
        }

        /// <summary>
        /// 按模式枚举缓存键（包含语义，逻辑键不含实例前缀）
        /// 使用 SCAN 游标逐批扫描（KEYS 命令会阻塞 Redis，禁止在生产使用）
        /// </summary>
        public async Task<IReadOnlyList<string>> GetKeysByPatternAsync(string pattern)
        {
            try
            {
                if (_connection == null || !_connection.IsConnected)
                {
                    // 无可用连接句柄时无法扫描：回退内存实现（与 GetAsync/RemovePatternAsync 的故障语义一致），
                    // 避免"在线会话统计在 Redis 掉线时静默归零"。
                    if (_fallback != null)
                    {
                        return await _fallback.GetKeysByPatternAsync(pattern);
                    }

                    return [];
                }

                var database = _connection.GetDatabase();
                var server = _connection.GetServer(_connection.GetEndPoints().First());

                // 与 IDistributedCache 的 Key 前缀对齐，按「包含」语义匹配（与内存实现的 Regex 行为保持一致）
                var matchPattern = $"{_keyPrefix}*{pattern}*";
                var keys = new List<string>();

                await foreach (var key in server.KeysAsync(database: database.Database, pattern: matchPattern, pageSize: 500))
                {
                    // 共享实例中可能存在同名前缀的其他应用数据，仅返回本实例命名空间内的 Key
                    if (!string.IsNullOrEmpty(_keyPrefix)
                        && !key.ToString().StartsWith(_keyPrefix, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    // 返回逻辑键（剥掉实例前缀），与 GetAsync/SetAsync 使用的键一致
                    keys.Add(string.IsNullOrEmpty(_keyPrefix)
                        ? key.ToString()
                        : key.ToString()[_keyPrefix.Length..]);
                }

                return keys;
            }
            catch (Exception ex)
            {
                LogFailure(ex, nameof(GetKeysByPatternAsync), pattern);
                if (_fallback != null)
                {
                    return await _fallback.GetKeysByPatternAsync(pattern);
                }

                throw;
            }
        }

        /// <summary>
        /// 记录 Redis 故障日志（含处置结论）
        /// </summary>
        private void LogFailure(Exception ex, string operation, string detail)
        {
            _logger?.LogError(ex,
                "Redis 缓存操作失败：{Operation}({Detail})；处置策略：{Strategy}",
                operation, detail, _fallback != null ? "回退到内存缓存" : "向上抛出");
        }
    }
}
