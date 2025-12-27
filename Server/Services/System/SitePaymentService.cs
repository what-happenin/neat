using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Services;

namespace Services.System
{
    public class SitePaymentService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory,cacheService), ISitePaymentService{ }
}
