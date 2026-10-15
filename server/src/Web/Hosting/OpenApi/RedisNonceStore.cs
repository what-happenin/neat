using Microsoft.Extensions.Caching.Distributed;

namespace Web.Hosting.OpenApi
{
    /// <summary>
    /// Redis 版一次性 nonce 存储（基于项目既有 IDistributedCache）
    /// </summary>
    /// <remarks>
    /// 用于多实例部署时防重放全局一致。说明：当前用「先 Get 后 Set」实现，
    /// 极高并发下同一 nonce 可能被两个实例同时通过（概率极低）；如需严格原子可换 Lua 脚本，本阶段不做。
    /// </remarks>
    public sealed class RedisNonceStore : INonceStore
    {
        private const string KeyPrefix = "openapi:nonce:";
        private static readonly byte[] Marker = { 1 };
        private readonly IDistributedCache _cache;

        /// <summary>
        /// 构造 Redis nonce 存储
        /// </summary>
        /// <param name="cache">分布式缓存实例</param>
        public RedisNonceStore(IDistributedCache cache)
        {
            _cache = cache;
        }

        /// <inheritdoc />
        public bool TryConsume(string nonce, TimeSpan ttl)
        {
            var key = KeyPrefix + nonce;
            if (_cache.Get(key) != null)
            {
                return false;
            }

            _cache.Set(key, Marker, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl });
            return true;
        }
    }
}