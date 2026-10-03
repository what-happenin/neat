using Core.Infrastructure.Cache;
using Core.Extensions;
using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.Apply
{
    /// <summary>
    /// 广告位接口实现
    /// </summary>
    public class AdvertService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IAdvertService
    {
        /// <summary>
        /// 从缓存中查询一条记录
        /// </summary>
        public async Task<Adverts?> QueryAsync(string cacheKey, Expression<Func<Adverts, bool>> advertWhere, Func<AdvertBanners, bool> bannerWhere)
        {
            string className = nameof(Adverts); //获取类名的字符串
            string classKey = $"{className}:Show:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                //连接数据库
                var result = await _context.Set<Adverts>().Include(x => x.Banners).FirstOrDefaultAsync(advertWhere);
                if (result != null && result.Banners.Count > 0)
                {
                    result.Banners = result.Banners.Where(bannerWhere).OrderBy(x => x.SortId).ToList();
                }
                return result;
            });
        }
    }
}
