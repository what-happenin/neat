using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Infrastructure.Cache
{
    public interface ICacheService
    {
        Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> retrieveFunc, TimeSpan? expiry = null);
        Task SetAsync<T>(string cacheKey, T data, TimeSpan? expiry = null);
        Task RemoveAsync(string cacheKey);
        Task RemovePatternAsync(string pattern);
    }
}
