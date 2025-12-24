using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Infrastructure.Cache
{
    /// <summary>
    /// 统一缓存接口（基础设施层）
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="cacheKey">缓存键</param>
        Task<T?> GetAsync<T>(string cacheKey);

        /// <summary>
        /// 读取或写入缓存（Cache-Aside 模式）
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="cacheKey">缓存键</param>
        /// <param name="retrieveFunc">数据获取函数（当缓存不存在时调用）</param>
        /// <param name="expiry">过期时间；null 表示使用实现默认策略</param>
        Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> retrieveFunc, TimeSpan? expiry = null);
        /// <summary>
        /// 写入缓存
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="cacheKey">缓存键</param>
        /// <param name="data">写入的数据</param>
        /// <param name="expiry">过期时间；null 表示使用实现默认策略</param>
        Task SetAsync<T>(string cacheKey, T data, TimeSpan? expiry = null);
        /// <summary>
        /// 删除缓存项
        /// </summary>
        /// <param name="cacheKey">缓存键</param>
        Task RemoveAsync(string cacheKey);
        /// <summary>
        /// 根据模式删除缓存项（实现可基于命名空间或正则）
        /// </summary>
        /// <param name="pattern">例如：Article:List:*</param>
        Task RemovePatternAsync(string pattern);
    }
}
