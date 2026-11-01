namespace Web.Hosting.OpenApi
{
    /// <summary>
    /// 一次性防重放随机数（nonce）存储
    /// </summary>
    /// <remarks>
    /// 用于 V3 签名请求防重放：同一 nonce 在有效期内只允许消费一次。
    /// 后端跟随统一开关 <c>CacheSettings:Provider</c>（Redis → RedisNonceStore，其余 → MemoryNonceStore）。
    /// </remarks>
    public interface INonceStore
    {
        /// <summary>
        /// 尝试消费一次性 nonce
        /// </summary>
        /// <param name="nonce">请求携带的随机数</param>
        /// <param name="ttl">有效时长（超过即视为过期，可重新使用）</param>
        /// <returns>首次出现并成功登记返回 true；重复使用返回 false</returns>
        bool TryConsume(string nonce, TimeSpan ttl);
    }
}