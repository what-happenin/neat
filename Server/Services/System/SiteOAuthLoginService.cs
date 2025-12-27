using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Services;

namespace Services.System
{
    public class SiteOAuthLoginService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ISiteOAuthLoginService { }
}
