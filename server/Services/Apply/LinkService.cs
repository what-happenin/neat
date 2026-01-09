using DBFactory.Database;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 友情链接接口实现
    /// </summary>
    public class LinkService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ILinkService { }
}
