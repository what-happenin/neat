using DataAccess.Repositories;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 第三方开放平台接口实现
    /// </summary>
    public class OAuthProviderService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IOAuthProviderService { }
}
