using Common.Emums;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using DBFactory.Database;
using IServices;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 广告内容接口实现
    /// </summary>
    public class AdvertBannerService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IAdvertBannerService { }
}
