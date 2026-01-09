using Microsoft.Extensions.Caching.Memory;
using Common.Helpers;
using System.Reflection;
using System.Collections;
using System.Text.RegularExpressions;

namespace Common.Infrastructure.Cache
{
    /// <summary>
    /// 内存缓存实现（轻量适配，便于个人/小团队维护）
    /// - 单机内存缓存，默认使用 MemoryCache
    /// - 提供与 ICacheService 一致的接口方法
    /// </summary>
    public class InMemoryCacheService : ICacheService
    {
        private static readonly MemoryCache _cache = new(new MemoryCacheOptions());
        private readonly SemaphoreSlim _lock = new(1, 1);

        /// <summary>
        /// 获取缓存
        /// </summary>
        public Task<T?> GetAsync<T>(string cacheKey)
        {
            if (_cache.TryGetValue(cacheKey, out var cached) && cached is string s && !string.IsNullOrEmpty(s))
            {
                try
                {
                    return Task.FromResult(JsonHelper.ToObject<T>(s));
                }
                catch
                {
                    // 兼容旧数据非JSON格式
                    if (typeof(T) == typeof(string)) return Task.FromResult((T?)(object)s);
                    return Task.FromResult<T?>(default);
                }
            }
            return Task.FromResult<T?>(default);
        }

        /// <summary>
        /// 读取或写入缓存（Cache-Aside）
        /// </summary>
        public async Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> retrieveFunc, TimeSpan? expiry = null)
        {
            var val = await GetAsync<T>(cacheKey);
            if (val != null) return val;

            await _lock.WaitAsync();
            try
            {
                val = await GetAsync<T>(cacheKey);
                if (val != null) return val;

                var data = await retrieveFunc();
                if (data == null) return default;

                await SetAsync(cacheKey, data, expiry);
                return data;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <summary>
        /// 写入缓存
        /// </summary>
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

        /// <summary>
        /// 删除缓存
        /// </summary>
        public Task RemoveAsync(string cacheKey)
        {
            _cache.Remove(cacheKey);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 根据模式删除缓存（基于反射获取Keys）
        /// </summary>
        public Task RemovePatternAsync(string pattern)
        {
            var keys = GetCacheKeys();
            var matchedKeys = keys.Where(k => Regex.IsMatch(k, pattern)).ToList();
            foreach (var key in matchedKeys)
            {
                _cache.Remove(key);
            }
            return Task.CompletedTask;
        }

        private List<string> GetCacheKeys()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            // Note: This relies on MemoryCache internal implementation details which may change
            var entries = _cache.GetType()?.GetField("_entries", flags)?.GetValue(_cache);
            // Fallback for newer .NET versions if needed, but keeping original logic for now
            // If _entries is null, we might need to look for CoherentState
            if (entries == null) 
            {
                 var coherentState = _cache.GetType()?.GetField("_coherentState", flags)?.GetValue(_cache);
                 if (coherentState != null)
                 {
                     entries = coherentState.GetType()?.GetField("_entries", flags)?.GetValue(coherentState);
                 }
            }

            var cacheItems = entries as IDictionary;
            var keys = new List<string>();
            if (cacheItems == null) return keys;
            foreach (DictionaryEntry item in cacheItems)
            {
                var key = item.Key.ToString();
                if (key != null)
                {
                    keys.Add(key);
                }
            }
            return keys;
        }
    }
}
