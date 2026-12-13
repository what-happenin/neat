using Microsoft.Extensions.Caching.Memory;
using Core.Infrastructure.Serialization;
using System.Text.RegularExpressions;
using System.Collections.Concurrent;

namespace Core.Infrastructure.Cache
{
    /// <summary>
    /// 内存缓存实现（轻量适配，便于个人/小团队维护）
    /// - 单机内存缓存，默认使用 MemoryCache
    /// - 提供与 ICacheService 一致的接口方法
    /// - 维护 Key 集合以支持按模式删除，避免使用反射
    /// </summary>
    public class InMemoryCacheService : ICacheService
    {
        private static readonly MemoryCache _cache = new(new MemoryCacheOptions());
        private static readonly ConcurrentDictionary<string, byte> _allKeys = new();
        // 使用 ConcurrentDictionary 管理 Key 级别的锁，减少锁竞争
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        /// <summary>
        /// 获取缓存
        /// </summary>
        public Task<T?> GetAsync<T>(string cacheKey)
        {
            if (_cache.TryGetValue(cacheKey, out var cached) && cached is string s && !string.IsNullOrEmpty(s))
            {
                try
                {
                    return Task.FromResult(s.DeserializeJson<T>());
                }
                catch
                {
                    // 兼容旧数据非JSON格式
                    if (typeof(T) == typeof(string))
                    {
                        return Task.FromResult((T?)(object)s);
                    }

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
            // 1. 快速读取（无锁）
            var val = await GetAsync<T>(cacheKey);
            if (val != null)
            {
                return val;
            }

            // 2. 获取 Key 级别的锁
            var myLock = _locks.GetOrAdd(cacheKey, static _ => new SemaphoreSlim(1, 1));
            await myLock.WaitAsync();
            try
            {
                // Double-Check
                val = await GetAsync<T>(cacheKey);
                if (val != null)
                {
                    return val;
                }

                var data = await retrieveFunc();
                if (data == null)
                {
                    return default;
                }

                await SetAsync(cacheKey, data, expiry);
                return data;
            }
            finally
            {
                myLock.Release();
                // 注意：这里不移除锁，为了避免并发下的 Race Condition（A线程移除锁时，B线程刚获取到同一个锁对象）
                // 长期运行可能导致 _locks 膨胀，但在有限 Key 数量（如配置、字典）的系统中可接受。
                // 若 Key 数量巨大，建议引入过期清理机制或使用更复杂的 Striped Lock。
                // 考虑到 InMemoryCache 通常用于配置/字典等少量热点数据，此处暂不做复杂清理。
            }
        }

        /// <summary>
        /// 写入缓存
        /// </summary>
        public Task SetAsync<T>(string cacheKey, T data, TimeSpan? expiry = null)
        {
            if (data == null)
            {
                return Task.CompletedTask;
            }

            var json = data.SerializeJson();
            var opt = new MemoryCacheEntryOptions();
            if (expiry.HasValue)
            {
                opt.AbsoluteExpirationRelativeToNow = expiry;
            }

            // 注册回调，当缓存过期或被删除时，从 Key 集合中移除
            opt.RegisterPostEvictionCallback(static (key, value, reason, state) =>
            {
                if (key is string k)
                {
                    _allKeys.TryRemove(k, out _);
                }
            });

            _cache.Set(cacheKey, json, opt);
            _allKeys.TryAdd(cacheKey, 1); // 记录 Key

            return Task.CompletedTask;
        }

        /// <summary>
        /// 删除缓存
        /// </summary>
        public Task RemoveAsync(string cacheKey)
        {
            _cache.Remove(cacheKey);
            // PostEvictionCallback 会负责从 _allKeys 中移除，这里不需要手动移除
            // 但为了保险起见（例如 MemoryCache 内部移除可能不立即触发回调？通常是同步的），也可以尝试移除
            // _allKeys.TryRemove(cacheKey, out _);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 根据模式删除缓存
        /// </summary>
        public Task RemovePatternAsync(string pattern)
        {
            // 简单通配符转正则: "User:*" -> "^User:.*"
            // 但这里直接假设 pattern 就是 Regex 或者简单的包含关系
            // 为了兼容性，如果 pattern 不包含特殊正则字符，可以视为 Contains ?
            // 通常用法是 "User:List" 匹配 "User:List:1", "User:List:All"
            // 原有代码使用的是 Regex.IsMatch(k, pattern)

            // 遍历所有 Key
            var keys = _allKeys.Keys.Where(k => Regex.IsMatch(k, pattern)).ToList();
            foreach (var key in keys)
            {
                _cache.Remove(key);
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 按模式枚举缓存键（包含语义，与 Redis 实现行为一致）
        /// 直接遍历 Key 集合按「包含」过滤（Redis 实现为 SCAN 包含匹配，两边对齐）
        /// </summary>
        public Task<IReadOnlyList<string>> GetKeysByPatternAsync(string pattern)
        {
            if (string.IsNullOrEmpty(pattern))
            {
                return Task.FromResult<IReadOnlyList<string>>(_allKeys.Keys.ToList());
            }

            var keys = _allKeys.Keys.Where(k => k.Contains(pattern, StringComparison.Ordinal)).ToList();
            return Task.FromResult<IReadOnlyList<string>>(keys);
        }
    }
}

