using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Services;

namespace Services.System
{
    public class SiteOAuthLoginService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), ISiteOAuthLoginService { }
}
