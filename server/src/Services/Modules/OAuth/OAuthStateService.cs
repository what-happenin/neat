using System.Security.Cryptography;
using Contracts.Modules.OAuth;
using Core.Infrastructure.Cache;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 授权 state 会话缓存实现（Cache-Aside，一次性消费）
    /// </summary>
    public class OAuthStateService(ICacheService cacheService) : IOAuthStateService
    {
        private const string KeyPrefix = "OAuth:State:";
        private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(10);

        private readonly ICacheService _cache = cacheService;

        /// <inheritdoc />
        public async Task<string> CreateAsync(string provider, string redirectUri, string? codeVerifier = null)
        {
            var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
            await _cache.SetAsync(KeyPrefix + state, new OAuthStateSession(provider, redirectUri, codeVerifier), DefaultTtl);
            return state;
        }

        /// <inheritdoc />
        public async Task<OAuthStateSession?> ConsumeAsync(string? state)
        {
            if (string.IsNullOrWhiteSpace(state))
            {
                return null;
            }

            var key = KeyPrefix + state;
            var session = await _cache.GetAsync<OAuthStateSession>(key);
            if (session == null)
            {
                return null;
            }

            // 一次性：无论后续校验是否通过，都先失效，避免同一 state 重放
            await _cache.RemoveAsync(key);
            return session;
        }
    }
}
