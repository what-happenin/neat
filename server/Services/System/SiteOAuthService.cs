using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Services;

namespace Services.System
{
    /// <summary>
    /// 开放平台接口实现
    /// </summary>
    public class SiteOAuthService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ISiteOAuthService { }
}
