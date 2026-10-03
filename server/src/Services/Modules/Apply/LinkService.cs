using DataAccess.Database;
using Core.Infrastructure.Cache;
using Contracts;

namespace Services.Modules.Apply
{
    /// <summary>
    /// 友情链接接口实现
    /// </summary>
    public class LinkService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ILinkService { }
}
