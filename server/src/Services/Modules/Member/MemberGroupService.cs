using DataAccess.Database;
using Core.Infrastructure.Cache;
using Contracts;

namespace Services.Modules.Member
{
    /// <summary>
    /// 会员组接口实现
    /// </summary>
    public class MemberGroupService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IMemberGroupService
    { }
}
