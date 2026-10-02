using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.System
{
    public class SiteOAuthLoginService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ISiteOAuthLoginService { }
}
