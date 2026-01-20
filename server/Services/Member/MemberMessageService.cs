using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;

using Services.System;

namespace Services.Member
{
    /// <summary>
    /// 站内消息接口实现
    /// </summary>
    public class MemberMessageService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IMemberMessageService { }
}
