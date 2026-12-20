namespace Domain.Dtos.Monitor
{
    /// <summary>
    /// 缓存监控聚合数据（GET api/admin/monitor/cache）。
    /// </summary>
    public class CacheMonitorDto
    {
        /// <summary>
        /// 当前缓存监控是否可用（仅 Redis 可用）。
        /// </summary>
        public bool Available { get; set; } = true;

        /// <summary>
        /// 不可用原因（如当前为 InMemory）。
        /// </summary>
        public string? UnavailableReason { get; set; }

        /// <summary>
        /// 缓存概览。
        /// </summary>
        public CacheOverviewDto Overview { get; set; } = new();

        /// <summary>
        /// 命令统计 Top 列表。
        /// </summary>
        public List<CacheCommandStatDto> CommandStats { get; set; } = [];
    }

    /// <summary>
    /// 缓存概览信息。
    /// </summary>
    public class CacheOverviewDto
    {
        /// <summary>
        /// 缓存实例名称。
        /// </summary>
        public string InstanceName { get; set; } = string.Empty;

        /// <summary>
        /// 当前选中的逻辑数据库。
        /// </summary>
        public int CurrentDatabase { get; set; }

        /// <summary>
        /// Redis 运行状态文案。
        /// </summary>
        public string Status { get; set; } = "running";

        /// <summary>
        /// Redis 版本。
        /// </summary>
        public string RedisVersion { get; set; } = string.Empty;

        /// <summary>
        /// 运行模式。
        /// </summary>
        public string Mode { get; set; } = string.Empty;

        /// <summary>
        /// 监听端口。
        /// </summary>
        public int Port { get; set; }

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
        /// 内存上限（字节，0 表示未设置）。
        /// </summary>
        public long MaxMemoryBytes { get; set; }

        /// <summary>
        /// 内存使用率（0-100）。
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
        /// 运行天数。
        /// </summary>
        public long UptimeInDays { get; set; }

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
        /// 最近一次 RDB 保存时间（本地时间字符串）。
        /// </summary>
        public string? LastRdbSaveTime { get; set; }

        /// <summary>
        /// 可用数据库列表。
        /// </summary>
        public List<CacheDatabaseDto> Databases { get; set; } = [];
    }

    /// <summary>
    /// 缓存命令统计。
    /// </summary>
    public class CacheCommandStatDto
    {
        /// <summary>
        /// 命令名。
        /// </summary>
        public string Command { get; set; } = string.Empty;

        /// <summary>
        /// 调用次数。
        /// </summary>
        public long Calls { get; set; }

        /// <summary>
        /// 单次平均耗时（微秒）。
        /// </summary>
        public double UsecPerCall { get; set; }
    }

    /// <summary>
    /// 缓存数据库概要。
    /// </summary>
    public class CacheDatabaseDto
    {
        /// <summary>
        /// 数据库编号。
        /// </summary>
        public int Db { get; set; }

        /// <summary>
        /// 数据库显示名。
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 键数量。
        /// </summary>
        public long KeyCount { get; set; }

        /// <summary>
        /// 过期键数量。
        /// </summary>
        public long ExpiringKeyCount { get; set; }

        /// <summary>
        /// 平均 TTL（毫秒）。
        /// </summary>
        public long AvgTtlMilliseconds { get; set; }
    }

    /// <summary>
    /// 缓存键扫描查询参数。
    /// </summary>
    public class CacheKeyQueryParameter
    {
        /// <summary>
        /// 逻辑数据库。
        /// </summary>
        public int Db { get; set; }

        /// <summary>
        /// 匹配模式（默认 *）。
        /// </summary>
        public string Pattern { get; set; } = "*";

        /// <summary>
        /// 键类型过滤。
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 键名包含关键词。
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 选中的键分组。
        /// </summary>
        public string? Group { get; set; }

        /// <summary>
        /// 游标（默认 0）。
        /// </summary>
        public ulong Cursor { get; set; }

        /// <summary>
        /// 单次返回数量（默认 100）。
        /// </summary>
        public int Count { get; set; } = 100;
    }

    /// <summary>
    /// 缓存键列表结果。
    /// </summary>
    public class CacheKeyListDto
    {
        /// <summary>
        /// 当前游标。
        /// </summary>
        public ulong Cursor { get; set; }

        /// <summary>
        /// 下一游标（0=无更多）。
        /// </summary>
        public ulong NextCursor { get; set; }

        /// <summary>
        /// 是否还有更多结果。
        /// </summary>
        public bool HasMore { get; set; }

        /// <summary>
        /// 当前过滤条件下的总匹配数。
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 本次扫描返回数量。
        /// </summary>
        public long LoadedCount { get; set; }

        /// <summary>
        /// 匹配到的键列表。
        /// </summary>
        public List<CacheKeyItemDto> Items { get; set; } = [];

        /// <summary>
        /// 键分组统计。
        /// </summary>
        public List<CacheKeyGroupDto> Groups { get; set; } = [];
    }

    /// <summary>
    /// 缓存单键展示项。
    /// </summary>
    public class CacheKeyItemDto
    {
        /// <summary>
        /// 键名（逻辑键，不含实例前缀）。
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// 键类型。
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// TTL（毫秒，-1=永不过期）。
        /// </summary>
        public long TtlMilliseconds { get; set; }

        /// <summary>
        /// 内存占用（字节）。
        /// </summary>
        public long? SizeBytes { get; set; }

        /// <summary>
        /// 键值预览（脱敏/截断）。
        /// </summary>
        public string? Value { get; set; }
    }

    /// <summary>
    /// 键分组统计。
    /// </summary>
    public class CacheKeyGroupDto
    {
        /// <summary>
        /// 分组名。
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分组键数量。
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// 批量删除缓存键请求。
    /// </summary>
    public class CacheKeyBatchDeleteRequest
    {
        /// <summary>
        /// 逻辑数据库。
        /// </summary>
        public int Db { get; set; }

        /// <summary>
        /// 待删除键集合。
        /// </summary>
        public List<string> Keys { get; set; } = [];
    }

    /// <summary>
    /// 按匹配条件清空缓存键请求。
    /// </summary>
    public class CacheKeyFlushRequest
    {
        /// <summary>
        /// 逻辑数据库。
        /// </summary>
        public int Db { get; set; }

        /// <summary>
        /// 匹配模式。
        /// </summary>
        public string Pattern { get; set; } = "*";

        /// <summary>
        /// 键类型过滤。
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 键名关键词。
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 选中的键分组。
        /// </summary>
        public string? Group { get; set; }
    }

    /// <summary>
    /// 删除结果。
    /// </summary>
    public class CacheKeyMutationResultDto
    {
        /// <summary>
        /// 成功删除数量。
        /// </summary>
        public long RemovedCount { get; set; }
    }
}
