using Common.Emums;
using DBFactory.Database;
using IServices;

namespace Services
{
    /// <summary>
    /// 广告内容接口实现
    /// </summary>
    public class AdvertBannerService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IAdvertBannerService { }
}
