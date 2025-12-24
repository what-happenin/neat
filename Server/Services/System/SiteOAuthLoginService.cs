using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;

namespace Services
{
    public class SiteOAuthLoginService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ISiteOAuthLoginService { }
}
