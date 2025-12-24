using DBFactory.Database;
using IServices;
using Common.Infrastructure.Cache;
using Common.Exceptions;

namespace Services
{
    public class SitePaymentService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory,cacheService), ISitePaymentService{ }
}
