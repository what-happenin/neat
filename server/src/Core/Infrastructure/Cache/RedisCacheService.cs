using Core.Infrastructure.Serialization;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Globalization;

namespace Core.Infrastructure.Cache
{
    /// <summary>
    /// Redis 分布式缓存实现（多实例部署下的统一缓存）
    /// - 读写由 <see cref="IDistributedCache"/>（StackExchange.Redis 提供程序）承载，Key 自动携带 InstanceName 前缀
    /// - 按模式删除基于 <see cref="IConnectionMultiplexer"/> 的 SCAN 游标扫描，避免 KEYS 命令阻塞 Redis
    /// - Redis 运行期不可用时按配置回退到内存实现，避免缓存故障扩散为业务故障
    /// </summary>
    public class RedisCacheService : ICacheService, IRedisCacheMonitorService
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
        /// 读取 Redis 监控快照（INFO 聚合 + commandstats Top）。
        /// </summary>
        public async Task<RedisCacheInfoSnapshot> GetInfoSnapshotAsync(int database = 0)
        {
            var (_, db, _) = GetMonitorHandles(database);
            var info = await ExecuteInfoAsync(db);
            var commandStatsInfo = await GetCommandStatsInfoAsync(db, info);

            var databases = ParseDatabaseInfos(info);
            var currentDb = databases.FirstOrDefault(x => x.Db == database) ?? new RedisDatabaseInfo { Db = database };

            return new RedisCacheInfoSnapshot
            {
                InstanceName = _keyPrefix,
                CurrentDatabase = database,
                RedisVersion = GetInfoValue(info, "redis_version"),
                Mode = GetInfoValue(info, "redis_mode"),
                Port = ParseInt(GetInfoValue(info, "tcp_port")),
                UptimeInDays = ParseLong(GetInfoValue(info, "uptime_in_days")),
                KeyCount = currentDb.Keys,
                ExpiringKeyCount = currentDb.Expires,
                UsedMemoryBytes = ParseLong(GetInfoValue(info, "used_memory")),
                MaxMemoryBytes = ParseLong(GetInfoValue(info, "maxmemory")),
                MemoryUsagePercent = ComputeMemoryUsagePercent(info),
                ConnectedClients = ParseLong(GetInfoValue(info, "connected_clients")),
                NetworkInputKbps = ParseDouble(GetInfoValue(info, "instantaneous_input_kbps")),
                NetworkOutputKbps = ParseDouble(GetInfoValue(info, "instantaneous_output_kbps")),
                AofEnabled = string.Equals(GetInfoValue(info, "aof_enabled"), "1", StringComparison.Ordinal),
                AofStatus = NormalizePersistenceStatus(
                    string.Equals(GetInfoValue(info, "aof_enabled"), "1", StringComparison.Ordinal),
                    GetInfoValue(info, "aof_last_bgrewrite_status")),
                RdbStatus = NormalizePersistenceStatus(true, GetInfoValue(info, "rdb_last_bgsave_status")),
                LastRdbSaveTime = ParseUnixTime(GetInfoValue(info, "rdb_last_save_time")),
                Databases = databases,
                CommandStats = ParseCommandStats(commandStatsInfo.Count > 0 ? commandStatsInfo : info).Take(8).ToList(),
            };
        }

        /// <summary>
        /// 按游标扫描键列表（逻辑键空间，不暴露实例前缀）。
        /// </summary>
        public async Task<RedisScanResult> ScanKeysAsync(RedisScanQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);

            var (_, db, _) = GetMonitorHandles(query.Database);
            var scanPage = await ScanPhysicalKeysAsync(db, query, query.Cursor, query.Count);
            var logicalKeys = scanPage.Keys.Select(ToLogicalKey).Where(static x => !string.IsNullOrWhiteSpace(x)).ToList();
            var keyDetails = await LoadKeyDetailsAsync(db, scanPage.Keys, logicalKeys);
            var summary = query.Cursor == 0
                ? await CollectSummaryAsync(db, query)
                : (TotalCount: 0L, Groups: new List<RedisKeyGroupCount>());

            return new RedisScanResult
            {
                Cursor = query.Cursor,
                NextCursor = scanPage.NextCursor,
                HasMore = scanPage.NextCursor != 0,
                LoadedCount = keyDetails.Count,
                TotalCount = summary.TotalCount,
                Items = keyDetails,
                Groups = summary.Groups,
            };
        }

        /// <summary>
        /// 删除单个逻辑键。
        /// </summary>
        public async Task<bool> DeleteKeyAsync(int database, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return false;
            }

            var (_, db, _) = GetMonitorHandles(database);
            return await db.KeyDeleteAsync(ToPhysicalKey(key));
        }

        /// <summary>
        /// 批量删除逻辑键。
        /// </summary>
        public async Task<long> DeleteKeysAsync(int database, IEnumerable<string> keys)
        {
            ArgumentNullException.ThrowIfNull(keys);

            var targetKeys = keys
                .Where(static x => !string.IsNullOrWhiteSpace(x))
                .Select(ToPhysicalKey)
                .Distinct()
                .ToArray();

            if (targetKeys.Length == 0)
            {
                return 0;
            }

            var (_, db, _) = GetMonitorHandles(database);
            return await db.KeyDeleteAsync(targetKeys);
        }

        /// <summary>
        /// 按当前筛选条件清空逻辑键。
        /// </summary>
        public async Task<long> FlushKeysAsync(RedisScanQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);

            var (_, db, _) = GetMonitorHandles(query.Database);
            var removed = 0L;
            var cursor = 0UL;

            do
            {
                var page = await ScanPhysicalKeysAsync(db, query, cursor, 500);
                if (page.Keys.Count > 0)
                {
                    removed += await db.KeyDeleteAsync(page.Keys.ToArray());
                }
                cursor = page.NextCursor;
            }
            while (cursor != 0);

            return removed;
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

        /// <summary>
        /// 获取监控所需的连接句柄。
        /// </summary>
        private (IConnectionMultiplexer connection, IDatabase database, IServer server) GetMonitorHandles(int database)
        {
            if (_connection == null || !_connection.IsConnected)
            {
                throw new NotSupportedException("当前缓存实例未连接 Redis，无法提供缓存监控能力。");
            }

            var endpoint = _connection.GetEndPoints().FirstOrDefault()
                ?? throw new NotSupportedException("当前 Redis 连接未暴露可用端点，无法提供缓存监控能力。");

            return (_connection, _connection.GetDatabase(database), _connection.GetServer(endpoint));
        }

        /// <summary>
        /// 执行 INFO 命令并解析为键值字典。
        /// </summary>
        private static async Task<Dictionary<string, string>> ExecuteInfoAsync(IDatabase database, string? section = null)
        {
            var result = string.IsNullOrWhiteSpace(section)
                ? await database.ExecuteAsync("INFO")
                : await database.ExecuteAsync("INFO", section);
            return ParseInfo(result.ToString());
        }

        /// <summary>
        /// 防御性获取命令统计：
        /// 1. 优先走显式 <c>INFO commandstats</c> 分段；
        /// 2. 该分段为空或取数异常时，回退到全量 INFO 中解析 cmdstat_*；
        /// 保证 Redis 已产生命令统计时概览图始终有数据，而不让单段异常拖垮整体概览。
        /// </summary>
        /// <remarks>
        /// 注意：必须走 <see cref="IDatabase.ExecuteAsync(string, object)"/>（数据库连接）而非
        /// <see cref="IServer.InfoRawAsync(string)"/>——后者要求 connect 开启 AllowAdmin，否则抛
        /// RedisCommandException（实测 Redis 5.0 Windows 环境），导致命令统计永远为空。
        /// </remarks>
        private static async Task<IReadOnlyDictionary<string, string>> GetCommandStatsInfoAsync(IDatabase database, IReadOnlyDictionary<string, string> allInfo)
        {
            try
            {
                var section = await ExecuteInfoAsync(database, "commandstats");
                if (section.Count > 0)
                {
                    return section;
                }
            }
            catch
            {
                // 单段 INFO 异常不阻断概览：回退全量解析（全量 INFO 内含 Commandstats 段）
            }

            return allInfo;
        }

        /// <summary>
        /// 解析 Redis INFO 原始文本。
        /// </summary>
        private static Dictionary<string, string> ParseInfo(string? raw)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return map;
            }

            foreach (var line in raw.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.Length > 0 && line[0] == '#')
                {
                    continue;
                }

                var index = line.IndexOf(':');
                if (index <= 0 || index >= line.Length - 1)
                {
                    continue;
                }

                map[line[..index]] = line[(index + 1)..];
            }

            return map;
        }

        /// <summary>
        /// 解析 keyspace 段为数据库列表。
        /// </summary>
        private static List<RedisDatabaseInfo> ParseDatabaseInfos(IReadOnlyDictionary<string, string> info)
        {
            return info
                .Where(static x => x.Key.StartsWith("db", StringComparison.OrdinalIgnoreCase))
                .Select(static x =>
                {
                    var db = ParseInt(x.Key[2..]);
                    var dict = x.Value
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(part => part.Split('=', 2))
                        .Where(static part => part.Length == 2)
                        .ToDictionary(static part => part[0], static part => part[1], StringComparer.OrdinalIgnoreCase);

                    return new RedisDatabaseInfo
                    {
                        Db = db,
                        Keys = ParseLong(dict.TryGetValue("keys", out var keys) ? keys : null),
                        Expires = ParseLong(dict.TryGetValue("expires", out var expires) ? expires : null),
                        AvgTtlMilliseconds = ParseLong(dict.TryGetValue("avg_ttl", out var avgTtl) ? avgTtl : null),
                    };
                })
                .OrderBy(static x => x.Db)
                .ToList();
        }

        /// <summary>
        /// 解析命令统计并按调用量倒序返回。
        /// </summary>
        private static List<RedisCommandStat> ParseCommandStats(IReadOnlyDictionary<string, string> info)
        {
            return info
                .Where(static x => x.Key.StartsWith("cmdstat_", StringComparison.OrdinalIgnoreCase))
                .Select(static x =>
                {
                    var metrics = x.Value
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(part => part.Split('=', 2))
                        .Where(static part => part.Length == 2)
                        .ToDictionary(static part => part[0], static part => part[1], StringComparer.OrdinalIgnoreCase);

                    return new RedisCommandStat
                    {
                        Command = x.Key["cmdstat_".Length..],
                        Calls = ParseLong(metrics.TryGetValue("calls", out var calls) ? calls : null),
                        UsecPerCall = ParseDouble(metrics.TryGetValue("usec_per_call", out var usecPerCall) ? usecPerCall : null),
                    };
                })
                .OrderByDescending(static x => x.Calls)
                .ToList();
        }

        /// <summary>
        /// 扫描物理键名。
        /// </summary>
        private async Task<(ulong NextCursor, List<RedisKey> Keys)> ScanPhysicalKeysAsync(
            IDatabase database,
            RedisScanQuery query,
            ulong cursor,
            int count)
        {
            var args = new List<object>
            {
                cursor.ToString(CultureInfo.InvariantCulture),
                "MATCH",
                BuildMatchPattern(query),
                "COUNT",
                Math.Clamp(count, 20, 500).ToString(CultureInfo.InvariantCulture),
            };

            if (!string.IsNullOrWhiteSpace(query.Type))
            {
                args.Add("TYPE");
                args.Add(query.Type!.Trim().ToLowerInvariant());
            }

            var result = await database.ExecuteAsync("SCAN", args.ToArray());
            var rows = result.IsNull
                ? Array.Empty<RedisResult>()
                : (RedisResult[])result!;
            var nextCursor = ulong.Parse(rows[0].ToString() ?? "0", CultureInfo.InvariantCulture);
            var keyRows = rows[1].IsNull
                ? Array.Empty<RedisResult>()
                : (RedisResult[])rows[1]!;
            var keys = keyRows
                .Select(static x => x.ToString())
                .Where(static x => !string.IsNullOrWhiteSpace(x))
                .Select(static x => (RedisKey)x!)
                .ToList();

            if (string.IsNullOrWhiteSpace(query.Keyword))
            {
                return (nextCursor, keys);
            }

            var keyword = query.Keyword.Trim();
            var filtered = keys
                .Where(key => ToLogicalKey(key).Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return (nextCursor, filtered);
        }

        /// <summary>
        /// 收集当前筛选条件下的总数与分组统计。
        /// </summary>
        private async Task<(long TotalCount, List<RedisKeyGroupCount> Groups)> CollectSummaryAsync(
            IDatabase database,
            RedisScanQuery query)
        {
            var total = 0L;
            var groups = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            var cursor = 0UL;

            do
            {
                var page = await ScanPhysicalKeysAsync(database, query, cursor, 500);
                cursor = page.NextCursor;

                foreach (var key in page.Keys)
                {
                    total++;
                    var group = BuildGroupName(ToLogicalKey(key));
                    groups[group] = groups.TryGetValue(group, out var count) ? count + 1 : 1;
                }
            }
            while (cursor != 0);

            return (total, groups
                .Select(static x => new RedisKeyGroupCount { Name = x.Key, Count = x.Value })
                .OrderByDescending(static x => x.Count)
                .ThenBy(static x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }

        /// <summary>
        /// 加载键详情（TTL / 类型 / 内存占用）。
        /// </summary>
        private static async Task<List<RedisScannedKey>> LoadKeyDetailsAsync(
            IDatabase database,
            IReadOnlyList<RedisKey> physicalKeys,
            IReadOnlyList<string> logicalKeys)
        {
            var detailTasks = physicalKeys.Select(async (physicalKey, index) =>
            {
                var typeTask = database.KeyTypeAsync(physicalKey);
                var ttlTask = database.KeyTimeToLiveAsync(physicalKey);
                var sizeTask = TryGetMemoryUsageAsync(database, physicalKey);

                await Task.WhenAll(typeTask, ttlTask, sizeTask);

                var type = typeTask.Result.ToString().ToLowerInvariant();
                var value = await TryGetValuePreviewAsync(database, physicalKey, type);

                return new RedisScannedKey
                {
                    Key = logicalKeys[index],
                    Type = type,
                    TtlMilliseconds = ttlTask.Result.HasValue
                        ? (long)Math.Max(-1, ttlTask.Result.Value.TotalMilliseconds)
                        : -1,
                    SizeBytes = sizeTask.Result,
                    Value = value,
                };
            });

            return (await Task.WhenAll(detailTasks)).ToList();
        }

        /// <summary>
        /// 按类型读取键值的预览片段（string→原文；hash→前几对字段值；list/set/zset→前几个成员）。
        /// 一律走小批量读取命令（HSCAN/LRANGE/SRANDMEMBER/ZRANGE），绝不对大键全量拉取；失败静默返回 null。
        /// </summary>
        private static async Task<string?> TryGetValuePreviewAsync(IDatabase database, RedisKey key, string type)
        {
            try
            {
                const int maxLength = 256;
                var preview = type switch
                {
                    "string" => (await database.StringGetAsync(key)).ToString(),
                    "hash" => await PreviewHashAsync(database, key),
                    "list" => string.Join("  ", (await database.ListRangeAsync(key, 0, 4)).Select(static v => v.ToString())),
                    "set" => await PreviewSetAsync(database, key),
                    "zset" => string.Join("  ", (await database.SortedSetRangeByRankAsync(key, 0, 4)).Select(static v => v.ToString())),
                    _ => null,
                };

                if (string.IsNullOrEmpty(preview))
                {
                    return null;
                }

                return preview.Length <= maxLength ? preview : preview[..maxLength] + "...";
            }
            catch
            {
                // 预览失败不影响列表展示
                return null;
            }
        }

        /// <summary>
        /// 读取 Hash 前几对字段值（HSCAN COUNT 5，不阻塞、不整键拉取）。
        /// </summary>
        private static async Task<string?> PreviewHashAsync(IDatabase database, RedisKey key)
        {
            var result = await database.ExecuteAsync("HSCAN", key, 0, "COUNT", 5);
            if (result.IsNull)
            {
                return null;
            }

            var rows = (RedisResult[])result!;
            var fields = rows[1].IsNull ? Array.Empty<RedisResult>() : (RedisResult[])rows[1]!;
            var parts = new List<string>();
            for (var i = 0; i + 1 < fields.Length && parts.Count < 5; i += 2)
            {
                parts.Add($"{fields[i].ToString()}={fields[i + 1].ToString()}");
            }

            return parts.Count > 0 ? string.Join("  ", parts) : null;
        }

        /// <summary>
        /// 读取 Set 前几个成员（SRANDMEMBER 5；成员不足时返回全部）。
        /// </summary>
        private static async Task<string?> PreviewSetAsync(IDatabase database, RedisKey key)
        {
            var result = await database.ExecuteAsync("SRANDMEMBER", key, 5);
            if (result.IsNull)
            {
                return null;
            }

            var members = (RedisResult[])result!;
            return members.Length > 0 ? string.Join("  ", members.Select(static v => v.ToString())) : null;
        }

        /// <summary>
        /// 读取单键内存占用；不支持时返回 null。
        /// </summary>
        private static async Task<long?> TryGetMemoryUsageAsync(IDatabase database, RedisKey key)
        {
            try
            {
                var result = await database.ExecuteAsync("MEMORY", "USAGE", key);
                return result.IsNull ? null : ParseLong(result.ToString());
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 逻辑键模式 → 物理 SCAN MATCH 模式。
        /// </summary>
        private string BuildMatchPattern(string? pattern)
        {
            var logicalPattern = string.IsNullOrWhiteSpace(pattern) ? "*" : pattern.Trim();
            if (string.IsNullOrWhiteSpace(logicalPattern) || logicalPattern == "*")
            {
                logicalPattern = "*";
            }

            return $"{_keyPrefix}{logicalPattern}";
        }

        /// <summary>
        /// 由查询条件构造最终的逻辑匹配模式。
        /// </summary>
        private string BuildMatchPattern(RedisScanQuery query)
        {
            var logicalPattern = !string.IsNullOrWhiteSpace(query.Group)
                ? query.Group!.Trim()
                : query.Pattern;

            logicalPattern = logicalPattern.StartsWith(_keyPrefix, StringComparison.Ordinal)
                ? logicalPattern[_keyPrefix.Length..]
                : logicalPattern;

            return BuildMatchPattern(logicalPattern);
        }

        /// <summary>
        /// 逻辑键 → 物理键。
        /// </summary>
        private RedisKey ToPhysicalKey(string key)
        {
            var logicalKey = key.StartsWith(_keyPrefix, StringComparison.Ordinal)
                ? key[_keyPrefix.Length..]
                : key;

            return string.IsNullOrEmpty(_keyPrefix)
                ? logicalKey
                : $"{_keyPrefix}{logicalKey}";
        }

        /// <summary>
        /// 物理键 → 逻辑键。
        /// </summary>
        private string ToLogicalKey(RedisKey key)
        {
            var raw = key.ToString();
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            return !string.IsNullOrEmpty(_keyPrefix) && raw.StartsWith(_keyPrefix, StringComparison.Ordinal)
                ? raw[_keyPrefix.Length..]
                : raw;
        }

        /// <summary>
        /// 构造左侧分组名称。
        /// </summary>
        private static string BuildGroupName(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return "unknown";
            }

            var parts = key.Split(':', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => key,
                1 => key,
                2 => $"{parts[0]}:*",
                _ => $"{parts[0]}:{parts[1]}:*",
            };
        }

        /// <summary>
        /// 计算内存使用率。
        /// </summary>
        private static double ComputeMemoryUsagePercent(IReadOnlyDictionary<string, string> info)
        {
            var used = ParseDouble(GetInfoValue(info, "used_memory"));
            var max = ParseDouble(GetInfoValue(info, "maxmemory"));
            if (used <= 0 || max <= 0)
            {
                return 0;
            }

            return Math.Round(used / max * 100, 2);
        }

        /// <summary>
        /// 标准化 AOF/RDB 状态文案。
        /// </summary>
        private static string NormalizePersistenceStatus(bool enabled, string status)
        {
            if (!enabled)
            {
                return "Disabled";
            }

            return string.IsNullOrWhiteSpace(status) ? "Unknown" : status;
        }

        /// <summary>
        /// 读取 INFO 键值。
        /// </summary>
        private static string GetInfoValue(IReadOnlyDictionary<string, string> info, string key)
            => info.TryGetValue(key, out var value) ? value : string.Empty;

        /// <summary>
        /// 解析整数。
        /// </summary>
        private static int ParseInt(string? value)
            => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0;

        /// <summary>
        /// 解析长整数。
        /// </summary>
        private static long ParseLong(string? value)
            => long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0L;

        /// <summary>
        /// 解析浮点数。
        /// </summary>
        private static double ParseDouble(string? value)
            => double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : 0D;

        /// <summary>
        /// 解析 Unix 时间戳。
        /// </summary>
        private static DateTimeOffset? ParseUnixTime(string? value)
        {
            if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds) || seconds <= 0)
            {
                return null;
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
    }
}
