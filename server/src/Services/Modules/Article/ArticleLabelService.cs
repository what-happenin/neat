using DataAccess.Database;
using Core.Infrastructure.Cache;
using Contracts;

namespace Services.Modules.Article
{
    /// <summary>
    /// 文章标签接口实现
    /// </summary>
    public class ArticleLabelService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IArticleLabelService
    { }
}
