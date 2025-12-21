using DBFactory.Database;
using IServices;

namespace Services
{
    /// <summary>
    /// 系统通知模板接口实现
    /// </summary>
    public class NotifyTemplateService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), INotifyTemplateService { }
}
