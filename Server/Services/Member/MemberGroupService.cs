using DBFactory.Database;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;

using Services.System;

namespace Services.Member
{
    /// <summary>
    /// 会员组接口实现
    /// </summary>
    public class MemberGroupService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IMemberGroupService { }
}
