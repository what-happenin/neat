using DBFactory.Database;
using IServices;

namespace Services
{
    /// <summary>
    /// 站内消息接口实现
    /// </summary>
    public class MemberMessageService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IMemberMessageService { }
}
