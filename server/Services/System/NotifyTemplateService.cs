using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Services;

namespace Services.System
{
    /// <summary>
    /// 系统通知模板接口实现
    /// </summary>
    public class NotifyTemplateService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), INotifyTemplateService { }
}
