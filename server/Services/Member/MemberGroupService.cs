using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;

using Services.System;

namespace Services.Member
{
    /// <summary>
    /// 会员组接口实现
    /// </summary>
    public class MemberGroupService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IMemberGroupService { }
}
