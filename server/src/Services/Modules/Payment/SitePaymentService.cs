using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.Payment
{
    public class SitePaymentService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ISitePaymentService { }
}
