using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Services;

namespace Services.System
{
    public class SiteOAuthLoginService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ISiteOAuthLoginService { }
}
