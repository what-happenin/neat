using DataAccess.Database;
using Contracts.Platform.Foundation;
using Core.Infrastructure.Cache;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DataAccess.Repositories;
using Core.Models;

namespace Services.Platform.Foundation
{
    /// <summary>
    /// 构造函数
    /// 依赖注入数据库上下文 (Scoped)
    /// </summary>
    /// <remarks>
    /// [L0 基础基类]
    /// 1. 所有 Service 的基类
    /// 2. 提供 DbContext (Scoped)
    /// 3. 代理 Repository 进行数据操作
    /// </remarks>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields",
        Justification = "基类以 protected readonly 字段形式向派生 Service 暴露 DbContext/缓存/仓储，避免无谓的属性包装。")]
    public class BaseService(AppDbContext context, ICacheService cacheService) : IBaseService
    {
        protected readonly AppDbContext _context = context; // 直接使用注入的Scoped Context
        protected readonly ICacheService _cacheService = cacheService; //缓存对象
        protected readonly Repository _repository = new(context, cacheService); // 内部仓储实例

        #region 基础查询方法(已经重构推荐直接使用泛性仓储方法)
        /// <summary>
        /// 检查记录是否存在
        /// </summary>
        [Obsolete("Use _repository.ExistsAsync instead.")]
        public virtual async Task<bool> ExistsAsync<T>(Expression<Func<T, bool>> funcWhere) where T : class
        {
            return await _repository.ExistsAsync(funcWhere);
        }

        /// <summary>
        /// 查询记录总数
        /// </summary>
        [Obsolete("Use _repository.CountAsync instead.")]
        public virtual async Task<int> CountAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            return await _repository.CountAsync(funcWhere, include);
        }

        /// <summary>
        /// 查询一条记录
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryAsync instead.")]
        public virtual async Task<T?> QueryAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            return await _repository.QueryAsync(funcWhere, include);
        }

        /// <summary>
        /// 查询返回指定数据列表
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryListAsync instead.")]
        public virtual async Task<IEnumerable<T>> QueryListAsync<T>(int top, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            return await _repository.QueryListAsync(top, funcWhere, include, orderBy);
        }

        /// <summary>
        /// 返回分页记录，带排序
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryPageAsync instead.")]
        public virtual async Task<PaginationList<T>> QueryPageAsync<T>(int pageSize, int pageIndex, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            return await _repository.QueryPageAsync(pageSize, pageIndex, funcWhere, include, orderBy);
        }

        /// <summary>
        /// 从缓存查询一条记录
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryAsync with cacheKey or implement explicit caching in Service layer.")]
        public virtual async Task<T?> QueryAsync<T>(string cacheKey, Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null) where T : class
        {
            return await _repository.QueryAsync(cacheKey, funcWhere, include);
        }

        /// <summary>
        /// 从缓存中返回指定数据列表
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryListAsync with cacheKey or implement explicit caching in Service layer.")]
        public virtual async Task<IEnumerable<T>> QueryListAsync<T>(string cacheKey, int top,
            Expression<Func<T, bool>> funcWhere, Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            return await _repository.QueryListAsync(cacheKey, top, funcWhere, include, orderBy);
        }

        /// <summary>
        /// 从缓存中返回分页记录，带排序
        /// include用法: query => query.Include(x => x.a).Include(x => x.b)
        /// </summary>
        [Obsolete("Use _repository.QueryPageAsync with cacheKey or implement explicit caching in Service layer.")]
        public virtual async Task<PaginationList<T>> QueryPageAsync<T>(string cacheKey, int pageSize, int pageIndex,
            Expression<Func<T, bool>> funcWhere, Func<IQueryable<T>, IQueryable<T>>? include = null, string? orderBy = null) where T : class
        {
            return await _repository.QueryPageAsync(cacheKey, pageSize, pageIndex, funcWhere, include, orderBy);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        [Obsolete("Use _repository.AddAsync instead.")]
        public virtual async Task<T> AddAsync<T>(T t, bool autoSave = true) where T : class
        {
            return await _repository.AddAsync(t, autoSave);
        }

        /// <summary>
        /// 新增多条数据(带事务)
        /// </summary>
        [Obsolete("Use _repository.AddAsync instead.")]
        public virtual async Task<IEnumerable<T>> AddAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            return await _repository.AddAsync(tList, autoSave);
        }

        /// <summary>
        /// 修改一条数据
        /// </summary>
        [Obsolete("Use _repository.UpdateAsync instead.")]
        public virtual async Task<bool> UpdateAsync<T>(T t, bool autoSave = true) where T : class
        {
            return await _repository.UpdateAsync(t, autoSave);
        }

        /// <summary>
        /// 修改多条数据(带事务)
        /// </summary>
        [Obsolete("Use _repository.UpdateAsync instead.")]
        public virtual async Task<bool> UpdateAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            return await _repository.UpdateAsync(tList, autoSave);
        }

        /// <summary>
        /// 根据条件删除数据
        /// </summary>
        [Obsolete("Use _repository.DeleteAsync instead.")]
        public virtual async Task<bool> DeleteAsync<T>(Expression<Func<T, bool>> funcWhere,
            Func<IQueryable<T>, IQueryable<T>>? include = null, bool autoSave = true) where T : class
        {
            return await _repository.DeleteAsync(funcWhere, include, autoSave);
        }

        /// <summary>
        /// 根据实体删除一条数据
        /// </summary>
        [Obsolete("Use _repository.DeleteAsync instead.")]
        public virtual async Task<bool> DeleteAsync<T>(T t, bool autoSave = true) where T : class
        {
            return await _repository.DeleteAsync(t, autoSave);
        }

        /// <summary>
        /// 删除多条数据(带事务)
        /// </summary>
        [Obsolete("Use _repository.DeleteAsync instead.")]
        public virtual async Task<bool> DeleteAsync<T>(IEnumerable<T> tList, bool autoSave = true) where T : class
        {
            return await _repository.DeleteAsync(tList, autoSave);
        }

        /// <summary>
        /// 清空缓存(列表和详情)
        /// </summary>
        [Obsolete("Use _repository.RemoveCacheAsync instead.")]
        public async Task RemoveCacheAsync<T>(bool isShow = false) where T : class
        {
            await _repository.RemoveCacheAsync<T>(isShow);
        }

        /// <summary>
        /// 保存数据(异步为了保证事务)
        /// </summary>
        public async Task<bool> SaveAsync()
        {
            return await _repository.SaveAsync();
        }

        public virtual void Dispose()
        {
            // Scoped Context managed by DI, no manual dispose needed
            // _context?.Dispose();
        }
        #endregion 基础查询方法
    }
}
