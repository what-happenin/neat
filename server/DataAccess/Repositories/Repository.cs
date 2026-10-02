using Core.Extensions;
using Core.Infrastructure.Cache;
using System.Diagnostics.CodeAnalysis;
using Core.Exceptions;
using DataAccess.Database;
using Microsoft.EntityFrameworkCore;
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
        public virtual async Task<IEnumerable<T>> AddAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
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
        public virtual async Task<bool> UpdateAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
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
        public virtual async Task<bool> DeleteAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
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
    }
}
