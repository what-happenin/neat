using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.System
{
    /// <summary>
    /// 支付方式接口实现
    /// </summary>
    public class PaymentService(AppDbContext context, ICacheService cacheService) : BaseService(context, cacheService), IPaymentService
    {
        /// <summary>
        /// 批量删除支付方式
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Payments, bool>> funcWhere)
        {
            var list = await _context.Set<Payments>().Where(funcWhere).ToListAsync()
                ?? throw new ResponseException("数据不存在或已删除");

            #region (Site)
            //删除站点支付方式
            foreach (var model in list)
            {
                var removeList = _context.Set<SitePayments>().Where(x => x.SiteId == model.Id);
                _context.Set<SitePayments>().RemoveRange(removeList);
            }
            #endregion
            //删除支付商
            _context.Set<Payments>().RemoveRange(list);
            var result = await SaveAsync();

            //删除缓存
            if (result)
            {
                #region (Site)
                await RemoveCacheAsync<SitePayments>(true);
                #endregion
                await RemoveCacheAsync<Payments>(true);
            }

            return result;
        }
    }
}
