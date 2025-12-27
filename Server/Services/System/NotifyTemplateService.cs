using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Services;

namespace Services.System
{
    /// <summary>
    /// 系统通知模板接口实现
    /// </summary>
    public class NotifyTemplateService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), INotifyTemplateService { }
}
