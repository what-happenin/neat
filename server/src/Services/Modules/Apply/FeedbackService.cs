using DataAccess.Database;
using Core.Infrastructure.Cache;
using Contracts;

namespace Services.Modules.Apply
{
    /// <summary>
    /// 留言反馈接口实现
    /// </summary>
    public class FeedbackService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IFeedbackService
    { }
}
