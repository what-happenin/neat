using Microsoft.Extensions.Caching.Memory;
using Common.Helpers;

namespace Common.Infrastructure.Cache
{
    public class InMemoryCacheService : ICacheService
    {
        private static readonly MemoryCache _cache = new(new MemoryCacheOptions());
        private readonly SemaphoreSlim _lock = new(1, 1);

        public async Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> retrieveFunc, TimeSpan? expiry = null)
        {
            if (_cache.TryGetValue(cacheKey, out var cached) && cached is string s && !string.IsNullOrEmpty(s))
            {
                return JsonHelper.ToJson<T>(s);
            }

            await _lock.WaitAsync();
            try
            {
                if (_cache.TryGetValue(cacheKey, out var cached2) && cached2 is string s2 && !string.IsNullOrEmpty(s2))
                {
                    return JsonHelper.ToJson<T>(s2);
                }

                var data = await retrieveFunc();
                if (data == null) return default;

                var json = JsonHelper.ToJson(data);
                var opt = new MemoryCacheEntryOptions();
                if (expiry.HasValue)
                {
                    opt.AbsoluteExpirationRelativeToNow = expiry;
                }
                _cache.Set(cacheKey, json, opt);
                return data;
            }
            finally
            {
                _lock.Release();
            }
        }

        public Task SetAsync<T>(string cacheKey, T data, TimeSpan? expiry = null)
        {
            if (data == null) return Task.CompletedTask;
            var json = JsonHelper.ToJson(data);
            var opt = new MemoryCacheEntryOptions();
            if (expiry.HasValue)
            {
                opt.AbsoluteExpirationRelativeToNow = expiry;
            }
            _cache.Set(cacheKey, json, opt);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string cacheKey)
        {
            _cache.Remove(cacheKey);
            return Task.CompletedTask;
        }

        public Task RemovePatternAsync(string pattern)
        {
            MemoryHelper.RemoveCacheRegex(pattern);
            return Task.CompletedTask;
        }
    }
}
