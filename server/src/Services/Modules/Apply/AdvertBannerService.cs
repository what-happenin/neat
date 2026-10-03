using Core.Infrastructure.Cache;
using DataAccess.Database;
using Contracts;

namespace Services.Modules.Apply
{
    /// <summary>
    /// 广告内容接口实现
    /// </summary>
    public class AdvertBannerService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IAdvertBannerService
    { }
}
