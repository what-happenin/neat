using Core.Extensions;
using Core.Infrastructure.Cache;
using System.Diagnostics.CodeAnalysis;
using Core.Exceptions;
using DataAccess.Abstractions;
using DataAccess.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Core.Models;

namespace DataAccess.Repositories
{
    /// <summary>
    /// 泛型仓储实现
    /// </summary>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields",
        Justification = "仓储基类以 protected readonly 字段形式向派生仓储暴露 DbContext/缓存，避免无谓的属性包装。")]
    public class Repository(AppDbContext context, ICacheService cacheService)
    {
        protected readonly AppDbContext _context = context;
        protected readonly ICacheService _cacheService = cacheService;

        /// <summary>
        /// 获取可组合查询（供复杂组合、投影、多表联接等语义化方法无法覆盖的场景使用）。
        /// </summary>
        /// <remarks>
        /// 业务层应优先使用 <see cref="QueryAsync{T}"/> / <see cref="QueryPageAsync{T}"/> 等语义化方法；
        /// 仅在需要动态拼接、投影或 <c>Include</c> 树时使用本方法，以保证不直接依赖 <c>AppDbContext</c>。
        /// </remarks>
        /// <param name="asNoTracking">是否禁用变更跟踪（只读查询建议开启）</param>
        public virtual IQueryable<T> Query<T>(bool asNoTracking = false) where T : class
        {
            IQueryable<T> query = _context.Set<T>().AsQueryable();
            return asNoTracking ? query.AsNoTracking() : query;
        }

        /// <summary>
        /// 按主键查找实体（优先命中变更跟踪缓存，未命中则回源数据库）。
        /// </summary>
        public virtual async Task<T?> FindAsync<T>(object? id) where T : class
        {
            return id == null ? null : await _context.Set<T>().FindAsync(id);
        }

        /// <summary>
        /// 批量更新（EF Core <c>ExecuteUpdate</c>，直接下发 UPDATE 语句，不经过变更跟踪与拦截器）。
        /// </summary>
        /// <remarks>注意：批量更新不会触发审计拦截器，调用方如需更新审计字段须在 <paramref name="setPropertyCalls"/> 中显式设置。</remarks>
        public virtual async Task<int> ExecuteUpdateAsync<T>(Expression<Func<T, bool>> funcWhere,
            Action<UpdateSettersBuilder<T>> setPropertyCalls) where T : class
        {
            return await _context.Set<T>().Where(funcWhere).ExecuteUpdateAsync(setPropertyCalls);
        }

        /// <summary>
        /// 批量物理删除（EF Core <c>ExecuteDelete</c>，直接下发 DELETE 语句，不经过变更跟踪与拦截器）。
        /// </summary>
        /// <remarks>
        /// 注意：批量删除不会触发审计拦截器；对软删实体（ISoftDeletable）本方法绕开软删逻辑直接物理删除，
        /// 仅用于明确声明"无审计追溯"的历史数据清理场景（如超期站内信清理）。
        /// </remarks>
        public virtual async Task<int> ExecuteDeleteAsync<T>(Expression<Func<T, bool>> funcWhere) where T : class
        {
            return await _context.Set<T>().Where(funcWhere).ExecuteDeleteAsync();
        }

        /// <summary>
        /// 请求级绕过数据权限全局查询过滤器（幂等，等价于在 DbContext 上设置 BypassQueryFilters）。
        /// </summary>
        /// <remarks>
        /// 与 <c>IgnoreQueryFilters()</c> 不同：本方法只放开数据权限维度，保留软删除等其它过滤条件。
        /// </remarks>
        public virtual void BypassQueryFilters(bool bypass = true)
        {
            if (_context is IDataPermissionContext dataPermissionContext)
            {
                dataPermissionContext.BypassQueryFilters = bypass;
            }
        }

        /// <summary>
        /// 检查记录是否存在
        /// </summary>
        public virtual async Task<bool> ExistsAsync<T>(Expression<Func<T, bool>> funcWhere) where T : class
        {
            return await _context.Set<T>().AnyAsync(funcWhere);
        }

        /// <summary>
        /// 查询记录总数
        /// </summary>
        public virtual async Task<int> CountAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.Where(funcWhere).CountAsync();
        }

        /// <summary>
        /// 查询一条记录
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        public virtual async Task<T?> QueryAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(funcWhere);
        }

        /// <summary>
        /// 查询返回指定数据列表
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="top">显示条数</param>
        /// <param name="funcWhere">查询表达式</param>
        /// <param name="include">子集合</param>
        /// <param name="orderBy">排序</param>
        public virtual async Task<IEnumerable<T>> QueryListAsync<T>(int top, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>().Where(funcWhere);

            if (top > 0)
            {
                query = query.Take(top);
            }

            if (include != null)
            {
                query = include(query);
            }

            if (orderBy != null)
            {
                query = LinqExtensions.OrderByBatch(query, orderBy);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// 返回分页记录，带排序
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="pageSize">每页数量</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="funcWhere">查询表达式</param>
        /// <param name="include">子集合</param>
        /// <param name="orderBy">排序</param>
        public virtual async Task<PaginationList<T>> QueryPageAsync<T>(int pageSize, int pageIndex, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            IQueryable<T> query = _context.Set<T>().Where(funcWhere);

            if (include != null)
            {
                query = include(query);
            }

            if (orderBy != null)
            {
                query = LinqExtensions.OrderByBatch(query, orderBy);
            }

            return await PaginationList<T>.CreateAsync(pageIndex, pageSize, query);
        }

        /// <summary>
        /// 从缓存查询一条记录
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        public virtual async Task<T?> QueryAsync<T>(string cacheKey, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            string className = typeof(T).Name; //获取类名的字符串
            string classKey = $"{className}:Show:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                IQueryable<T> query = _context.Set<T>();

                if (include != null)
                {
                    query = include(query);
                }

                return await query.FirstOrDefaultAsync(funcWhere);
            });
        }

        /// <summary>
        /// 从缓存中返回指定数据列表
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="cacheKey">缓存Key</param>
        /// <param name="top">显示条数</param>
        /// <param name="funcWhere">查询表达式</param>
        /// <param name="include">子集合</param>
        /// <param name="orderBy">排序</param>
        public virtual async Task<IEnumerable<T>> QueryListAsync<T>(string cacheKey, int top,
            Expression<Func<T, bool>> funcWhere, Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            string className = typeof(T).Name; //获取类名的字符串
            string classKey = $"{className}:List:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                IQueryable<T> query = _context.Set<T>().Where(funcWhere);

                if (top > 0)
                {
                    query = query.Take(top);
                }

                if (include != null)
                {
                    query = include(query);
                }

                if (orderBy != null)
                {
                    query = LinqExtensions.OrderByBatch(query, orderBy);
                }

                return await query.ToListAsync();
            }) ?? [];
        }

        /// <summary>
        /// 从缓存中返回分页记录，带排序
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="cacheKey">缓存Key</param>
        /// <param name="pageSize">每页数量</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="funcWhere">查询表达式</param>
        /// <param name="include">子集合</param>
        /// <param name="orderBy">排序</param>
        public virtual async Task<PaginationList<T>> QueryPageAsync<T>(string cacheKey, int pageSize, int pageIndex,
            Expression<Func<T, bool>> funcWhere, Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            string className = typeof(T).Name; //获取类名的字符串
            string classKey = $"{className}:List:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                IQueryable<T> query = _context.Set<T>().Where(funcWhere);

                if (include != null)
                {
                    query = include(query);
                }

                if (orderBy != null)
                {
                    query = LinqExtensions.OrderByBatch(query, orderBy);
                }

                return await PaginationList<T>.CreateAsync(pageIndex, pageSize, query);
            }) ?? new PaginationList<T>(0, pageIndex, pageSize, []);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        public virtual async Task<T> AddAsync<T>(T t, bool autoSave = true) where T : class
        {
            // 注意：数据权限字段(CreateId)和审计字段(CreatedBy/Time)
            // 已由 AuditInterceptor 在 SaveChanges 时自动处理，此处无需手动设置。

            await _context.Set<T>().AddAsync(t);

            if (autoSave)
            {
                await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>();
            }

            return t;
        }

        /// <summary>
        /// 新增多条数据(带事务)
        /// </summary>
        public virtual async Task<IEnumerable<T>> AddRangeAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            // 注意：数据权限字段(CreateId)和审计字段(CreatedBy/Time)
            // 已由 AuditInterceptor 在 SaveChanges 时自动处理，此处无需手动设置。

            await _context.Set<T>().AddRangeAsync(tList);

            if (autoSave)
            {
                await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>();
            }

            return tList;
        }

        /// <summary>
        /// 修改一条数据
        /// </summary>
        public virtual async Task<bool> UpdateAsync<T>(T t, bool autoSave = true) where T : class
        {
            // 注意：审计字段(ModifiedBy/Time)
            // 已由 AuditInterceptor 在 SaveChanges 时自动处理，此处无需手动设置。

            _context.Set<T>().Update(t);

            var result = true;
            if (autoSave)
            {
                result = await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>(true);
            }

            return result;
        }

        /// <summary>
        /// 修改多条数据(带事务)
        /// </summary>
        public virtual async Task<bool> UpdateRangeAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            // 注意：审计字段(ModifiedBy/Time)
            // 已由 AuditInterceptor 在 SaveChanges 时自动处理，此处无需手动设置。

            _context.Set<T>().UpdateRange(tList);

            var result = true;
            if (autoSave)
            {
                result = await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>(true);
            }

            return result;
        }

        /// <summary>
        /// 根据条件删除数据
        /// </summary>
        public virtual async Task<bool> DeleteAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, bool autoSave = true) where T : class
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            IEnumerable<T> tList = await query.Where(funcWhere).ToListAsync();

            if (!tList.Any())
            {
                return false;
            }
            foreach (var t in tList)
            {
                _context.Set<T>().Attach(t);
            }
            _context.Set<T>().RemoveRange(tList);

            var result = true;
            if (autoSave)
            {
                result = await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>(true);
            }

            return result;
        }

        /// <summary>
        /// 根据实体删除一条数据
        /// </summary>
        public virtual async Task<bool> DeleteAsync<T>(T t, bool autoSave = true) where T : class
        {
            if (t == null)
            {
                throw new ResponseException("数据不存在或已删除");
            }
            _context.Set<T>().Attach(t);
            _context.Set<T>().Remove(t);

            var result = true;
            if (autoSave)
            {
                result = await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>(true);
            }

            return result;
        }

        /// <summary>
        /// 删除多条数据(带事务)
        /// </summary>
        public virtual async Task<bool> DeleteRangeAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            foreach (var t in tList)
            {
                _context.Set<T>().Attach(t);
            }
            _context.Set<T>().RemoveRange(tList);

            var result = true;
            if (autoSave)
            {
                result = await SaveAsync();
                //删除缓存(列表和详情)
                await RemoveCacheAsync<T>(true);
            }

            return result;
        }

        /// <summary>
        /// 清空缓存(列表和详情)
        /// </summary>
        public async Task RemoveCacheAsync<T>(bool isShow = false) where T : class
        {
            string className = typeof(T).Name; //获取类名的字符串
            await _cacheService.RemovePatternAsync($"{className}:List"); //删除缓存
            if (isShow)
            {
                await _cacheService.RemovePatternAsync($"{className}:Show"); //删除缓存
            }
        }

        /// <summary>
        /// 保存数据(异步为了保证事务)
        /// </summary>
        public async Task<bool> SaveAsync()
        {
            if (_context == null)
            {
                return false;
            }

            return await _context.SaveChangesAsync() >= 0;
        }

        /// <summary>
        /// 提交更改并返回受影响的状态条目数（用于区分"无变更"与"已变更"）。
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
