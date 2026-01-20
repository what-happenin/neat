using Core.Enums;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 广告内容接口实现
    /// </summary>
    public class AdvertBannerService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IAdvertBannerService { }
}
