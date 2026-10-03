using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;

namespace Services.Modules.System
{
    public class SitePaymentService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), ISitePaymentService { }
}
