using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 留言反馈接口实现
    /// </summary>
    public class FeedbackService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IFeedbackService { }
}
