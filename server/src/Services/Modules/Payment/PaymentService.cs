using Core.Infrastructure.Cache;
using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.Payment
{
    /// <summary>
    /// 支付方式服务 - 维护支付方式字典，删除时连带清理其下挂的接入配置
    /// </summary>
    public class PaymentService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IPaymentService
    {
        /// <inheritdoc />
        public async Task<bool> DeleteAsync(Expression<Func<Payments, bool>> funcWhere)
        {
            var targets = await _context.Set<Payments>().Where(funcWhere).ToListAsync();
            if (targets.Count == 0)
            {
                return false;
            }

            #region (Site)
            DetachSiteBindings(targets);
            #endregion

            _context.Set<Payments>().RemoveRange(targets);
            var saved = await SaveAsync();
            if (saved)
            {
                await InvalidateCachesAsync();
            }
            return saved;
        }

        #region (Site)
        /// <summary>删除支付方式前先摘掉站点侧的接入配置，避免留下悬空引用</summary>
        private void DetachSiteBindings(IEnumerable<Payments> targets)
        {
            foreach (var target in targets)
            {
                var bindings = _context.Set<SitePayments>().Where(x => x.SiteId == target.Id);
                _context.Set<SitePayments>().RemoveRange(bindings);
            }
        }
        #endregion

        private async Task InvalidateCachesAsync()
        {
            #region (Site)
            await RemoveCacheAsync<SitePayments>(true);
            #endregion
            await RemoveCacheAsync<Payments>(true);
        }
    }
}
