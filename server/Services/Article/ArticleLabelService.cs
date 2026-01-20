using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;

using Services.System;

namespace Services.Article
{
    /// <summary>
    /// 文章标签接口实现
    /// </summary>
    public class ArticleLabelService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IArticleLabelService { }
}
