using DBFactory.Database;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 留言反馈接口实现
    /// </summary>
    public class FeedbackService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IFeedbackService { }
}
