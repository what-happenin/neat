using DBFactory.Database;
using IServices;

namespace Services
{
    public class SitePaymentService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory,cacheService), ISitePaymentService{ }
}
