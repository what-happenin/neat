using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.Member
{
    /// <summary>
    /// 站内消息接口实现
    /// </summary>
    public class MemberMessageService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IMemberMessageService
    { }
}
