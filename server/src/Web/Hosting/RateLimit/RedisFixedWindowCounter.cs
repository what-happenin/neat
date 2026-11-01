using StackExchange.Redis;

namespace Web.Hosting.RateLimit;

/// <summary>
/// Redis 固定窗口计数器：把限流计数承载在 Redis（单机也可用 Redis，进程重启计数不丢；多实例为附带收益）
/// Key 结构：{prefix}{策略}:{分区}:{窗口起点}；INCR 原子计数 + 首个请求设置完整窗口过期
/// </summary>
public sealed class RedisFixedWindowCounter
{
    private const string KeyPrefix = "Neat:rate:";
    private readonly IDatabase _db;

    /// <summary>
    /// 构造函数：绑定 Redis 数据库
    /// </summary>
    /// <param name="multiplexer">复用缓存的 Redis 连接（避免第二连接）</param>
    public RedisFixedWindowCounter(IConnectionMultiplexer multiplexer)
    {
        _db = multiplexer.GetDatabase();
    }

    /// <summary>
    /// 尝试消费一次配额：窗口内累计未超限返回 true，超限返回 false（同步版，供中间件同步路径使用）
    /// </summary>
    /// <param name="policy">策略名（Global / StrictPolicy / SmsPolicy ...）</param>
    /// <param name="partitionKey">分区键（sub / IP / IP:mobile / client:xx ...）</param>
    /// <param name="permitLimit">窗口内允许次数</param>
    /// <param name="window">窗口长度</param>
    /// <returns>true=放行；false=超限应返回 429</returns>
    public bool TryConsume(string policy, string partitionKey, int permitLimit, TimeSpan window)
    {
        if (permitLimit <= 0)
        {
            return false;
        }

        var windowStart = GetWindowStart(window);
        var key = $"{KeyPrefix}{policy}:{partitionKey}:{windowStart}";
        var count = _db.StringIncrement(key);
        if (count == 1)
        {
            // 第一个请求设置整窗过期，窗口到期自动清理
            _db.KeyExpire(key, window);
        }

        return count <= permitLimit;
    }

    /// <summary>
    /// 计算当前固定窗口起点（Unix 秒，与窗口长度对齐：windowStart = now / seconds * seconds）
    /// </summary>
    /// <param name="window">窗口长度（秒）</param>
    /// <returns>窗口起点（Unix 秒）</returns>
    private static long GetWindowStart(TimeSpan window)
    {
        var seconds = Math.Max(1, (long)window.TotalSeconds);
        return (DateTimeOffset.UtcNow.ToUnixTimeSeconds() / seconds) * seconds;
    }
}
