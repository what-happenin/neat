using System.Collections.Concurrent;

namespace Web.Hosting.OpenApi
{
    /// <summary>
    /// 内存版一次性 nonce 存储（进程内 ConcurrentDictionary）
    /// </summary>
    /// <remarks>
    /// 适合单实例/单容器部署；多实例负载均衡时各实例内存不互通，需改用 <see cref="RedisNonceStore"/>。
    /// 键超过 10000 条时惰性清理已过期项，避免无限膨胀。
    /// </remarks>
    public sealed class MemoryNonceStore : INonceStore
    {
        private readonly ConcurrentDictionary<string, DateTime> _nonces = new(StringComparer.Ordinal);

        /// <inheritdoc />
        public bool TryConsume(string nonce, TimeSpan ttl)
        {
            var now = DateTime.UtcNow;

            // 惰性清理过期键（仅在积压较多时触发，摊薄开销）
            if (_nonces.Count > 10000)
            {
                foreach (var pair in _nonces)
                {
                    if (pair.Value < now)
                    {
                        _nonces.TryRemove(pair.Key, out _);
                    }
                }
            }

            return _nonces.TryAdd(nonce, now.Add(ttl));
        }
    }
}