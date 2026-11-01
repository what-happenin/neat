using System.Collections.Concurrent;

namespace Core.Infrastructure.Security.OpenApi
{
    /// <summary>
    /// 开放平台客户端限流额度内存缓存（进程内短 TTL）
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 缓存 <see cref="Domain.Entities.System.OpenApiClient.RateLimitPerMinute"/> 的解析结果，
    ///    限流中间件同步读取（限流策略回调是同步委托，无法直接 await EF 查询，因此走内存缓存）。
    /// 2. TTL 固定 60 秒；写路径（新增/编辑/重置）主动移除该键，保证额度调整最迟 1 分钟内生效。
    /// 3. 未命中（从未登录过/额度为 null）由调用方回落全局默认值，符合"缺省用默认"语义。
    /// </remarks>
    public static class OpenApiRateLimitCache
    {
        private static readonly ConcurrentDictionary<string, (int? Limit, DateTime ExpireAt)> Cache = new(StringComparer.Ordinal);

        /// <summary>
        /// 缓存有效时长（秒）
        /// </summary>
        private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(60);

        /// <summary>
        /// 读取客户端限流额度
        /// </summary>
        /// <param name="appKey">客户端 AppKey</param>
        /// <param name="limit">命中且未过期时输出额度；可能为 null（表示走默认）</param>
        /// <returns>缓存命中返回 true；未命中/已过期返回 false（并顺带移除过期键）</returns>
        public static bool TryGet(string appKey, out int? limit)
        {
            if (Cache.TryGetValue(appKey, out var entry))
            {
                if (entry.ExpireAt > DateTime.UtcNow)
                {
                    limit = entry.Limit;
                    return true;
                }

                Cache.TryRemove(appKey, out _);
            }

            limit = null;
            return false;
        }

        /// <summary>
        /// 写入客户端限流额度（额度为 null 时同样写入，避免每次验签都回源查库）
        /// </summary>
        /// <param name="appKey">客户端 AppKey</param>
        /// <param name="limit">限流额度（null 表示走默认）</param>
        public static void Set(string appKey, int? limit)
        {
            Cache[appKey] = (limit, DateTime.UtcNow.Add(Ttl));
        }

        /// <summary>
        /// 移除客户端限流额度缓存（编辑/重置额度后调用，强制回源）
        /// </summary>
        /// <param name="appKey">客户端 AppKey</param>
        public static void Remove(string appKey)
        {
            Cache.TryRemove(appKey, out _);
        }
    }
}
