using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Services;

namespace Services.System
{
    /// <summary>
    /// 开放平台接口实现
    /// </summary>
    public class SiteOAuthService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ISiteOAuthService { }
}
