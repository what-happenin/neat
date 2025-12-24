using DBFactory.Database;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;

namespace Services
{
    /// <summary>
    /// 管理日志实现
    /// </summary>
    public class ManagerLogService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IManagerLogService { }
}
