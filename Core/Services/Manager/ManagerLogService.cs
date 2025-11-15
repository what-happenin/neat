using DBFactory.Database;
using IServices;

namespace Services
{
    /// <summary>
    /// 管理日志实现
    /// </summary>
    public class ManagerLogService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IManagerLogService { }
}
