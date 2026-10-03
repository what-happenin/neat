using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 第三方开放平台接口实现
    /// </summary>
    public class OAuthProviderService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IOAuthProviderService { }
}
