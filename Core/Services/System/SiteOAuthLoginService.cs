using DBFactory.Database;
using IServices;

namespace Services
{
    public class SiteOAuthLoginService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ISiteOAuthLoginService { }
}
