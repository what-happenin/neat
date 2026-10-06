using DataAccess.Repositories;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 开放平台授权记录接口实现
    /// </summary>
    public class OAuthLoginRecordService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IOAuthLoginRecordService { }
}
