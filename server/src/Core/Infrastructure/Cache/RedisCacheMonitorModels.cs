namespace Core.Infrastructure.Cache
{
    /// <summary>
    /// Redis 监控信息快照（由 INFO / SCAN 聚合，供上层监控服务映射为页面 DTO）。
    /// </summary>
    public class RedisCacheInfoSnapshot
    {
        /// <summary>
        /// 缓存实例名（如 Neat:）。
        /// </summary>
        public string InstanceName { get; set; } = string.Empty;

        /// <summary>
        /// 当前选中的逻辑数据库编号。
        /// </summary>
        public int CurrentDatabase { get; set; }

        /// <summary>
        /// Redis 版本号。
        /// </summary>
        public string RedisVersion { get; set; } = string.Empty;

        /// <summary>
        /// 运行模式（standalone / cluster）。
        /// </summary>
        public string Mode { get; set; } = string.Empty;

        /// <summary>
        /// 监听端口。
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// 运行天数。
        /// </summary>
        public long UptimeInDays { get; set; }

        /// <summary>
        /// 当前数据库键总数。
        /// </summary>
        public long KeyCount { get; set; }

        /// <summary>
        /// 当前数据库带过期时间的键数。
        /// </summary>
        public long ExpiringKeyCount { get; set; }

        /// <summary>
        /// 已用内存（字节）。
        /// </summary>
        public long UsedMemoryBytes { get; set; }

        /// <summary>
        /// 内存上限（字节，0 表示未限制）。
        /// </summary>
        public long MaxMemoryBytes { get; set; }

        /// <summary>
        /// 内存使用率（相对 maxmemory）。
        /// </summary>
        public double MemoryUsagePercent { get; set; }

        /// <summary>
        /// 已连接客户端数。
        /// </summary>
        public long ConnectedClients { get; set; }

        /// <summary>
        /// 实时网络输入速率（KB/s）。
        /// </summary>
        public double NetworkInputKbps { get; set; }

        /// <summary>
        /// 实时网络输出速率（KB/s）。
        /// </summary>
        public double NetworkOutputKbps { get; set; }

        /// <summary>
        /// AOF 是否开启。
        /// </summary>
        public bool AofEnabled { get; set; }

        /// <summary>
        /// AOF 状态文案。
        /// </summary>
        public string AofStatus { get; set; } = string.Empty;

        /// <summary>
        /// RDB 状态文案。
        /// </summary>
        public string RdbStatus { get; set; } = string.Empty;

        /// <summary>
        /// 最近一次 RDB 保存时间（UTC）。
        /// </summary>
        public DateTimeOffset? LastRdbSaveTime { get; set; }

        /// <summary>
        /// 可用逻辑数据库概览。
        /// </summary>
        public List<RedisDatabaseInfo> Databases { get; set; } = [];

        /// <summary>
        /// 命令统计 Top 列表。
        /// </summary>
        public List<RedisCommandStat> CommandStats { get; set; } = [];
    }

    /// <summary>
    /// Redis 逻辑数据库信息。
    /// </summary>
    public class RedisDatabaseInfo
    {
        /// <summary>
        /// 数据库编号。
        /// </summary>
        public int Db { get; set; }

        /// <summary>
        /// 键总数。
        /// </summary>
        public long Keys { get; set; }

        /// <summary>
        /// 过期键数量。
        /// </summary>
        public long Expires { get; set; }

        /// <summary>
        /// 平均 TTL（毫秒）。
        /// </summary>
        public long AvgTtlMilliseconds { get; set; }
    }

    /// <summary>
    /// Redis 命令统计项。
    /// </summary>
    public class RedisCommandStat
    {
        /// <summary>
        /// 命令名（如 get / set）。
        /// </summary>
        public string Command { get; set; } = string.Empty;

        /// <summary>
        /// 调用次数。
        /// </summary>
        public long Calls { get; set; }

        /// <summary>
        /// 平均单次耗时（微秒）。
        /// </summary>
        public double UsecPerCall { get; set; }
    }

    /// <summary>
    /// Redis 键扫描查询条件。
    /// </summary>
    public class RedisScanQuery
    {
        /// <summary>
        /// 逻辑数据库编号。
        /// </summary>
        public int Database { get; set; }

        /// <summary>
        /// 匹配模式（逻辑键空间，默认 *）。
        /// </summary>
        public string Pattern { get; set; } = "*";

        /// <summary>
        /// 类型过滤（string/hash/list/set/zset）。
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 键名包含关键词（逻辑键）。
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 键分组（如 v1:auth:*）。
        /// </summary>
        public string? Group { get; set; }

        /// <summary>
        /// 当前游标。
        /// </summary>
        public ulong Cursor { get; set; }

        /// <summary>
        /// 单次扫描希望返回的条数。
        /// </summary>
        public int Count { get; set; } = 100;
    }

    /// <summary>
    /// Redis 单键展示信息。
    /// </summary>
    public class RedisScannedKey
    {
        /// <summary>
        /// 逻辑键名（不含实例前缀）。
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Redis 键类型。
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// 剩余 TTL（毫秒，-1=永不过期，-2=已不存在）。
        /// </summary>
        public long TtlMilliseconds { get; set; }

        /// <summary>
        /// 键占用内存（字节，Redis 不支持时为空）。
        /// </summary>
        public long? SizeBytes { get; set; }

        /// <summary>
        /// 键值预览。
        /// </summary>
        public string? Value { get; set; }
    }

    /// <summary>
    /// Redis 键分组计数。
    /// </summary>
    public class RedisKeyGroupCount
    {
        /// <summary>
        /// 分组名（如 v1:auth:*）。
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分组下匹配键数量。
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// Redis 键扫描结果。
    /// </summary>
    public class RedisScanResult
    {
        /// <summary>
        /// 当前游标。
        /// </summary>
        public ulong Cursor { get; set; }

        /// <summary>
        /// 下一个游标（0 表示结束）。
        /// </summary>
        public ulong NextCursor { get; set; }

        /// <summary>
        /// 是否还有更多结果。
        /// </summary>
        public bool HasMore { get; set; }

        /// <summary>
        /// 已加载条数（累计口径）。
        /// </summary>
        public long LoadedCount { get; set; }

        /// <summary>
        /// 当前过滤条件下的总匹配数。
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 本次返回的键列表。
        /// </summary>
        public List<RedisScannedKey> Items { get; set; } = [];

        /// <summary>
        /// 当前过滤条件下的分组统计。
        /// </summary>
        public List<RedisKeyGroupCount> Groups { get; set; } = [];
    }
}
