using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;

using Services.System;

namespace Services.Apply
{
    /// <summary>
    /// 友情链接接口实现
    /// </summary>
    public class LinkService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ILinkService { }
}
