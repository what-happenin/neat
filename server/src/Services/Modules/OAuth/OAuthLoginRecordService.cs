using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.OAuth
{
    /// <summary>
    /// 开放平台授权记录接口实现
    /// </summary>
    public class OAuthLoginRecordService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IOAuthLoginRecordService { }
}
