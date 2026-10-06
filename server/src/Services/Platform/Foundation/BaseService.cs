using Core.Infrastructure.Cache;
using DataAccess.Repositories;
using System.Diagnostics.CodeAnalysis;

namespace Services.Platform.Foundation
{
    /// <summary>
    /// 所有 Service 的基类：统一持有泛型仓储与缓存，是业务层访问数据的唯一入口。
    /// </summary>
    /// <remarks>
    /// [L0 基础基类]
    /// 1. 通过构造函数注入 <see cref="Repository"/>（Scoped），不再手工 <c>new</c>，保证仓储依赖可被 DI 替换/装饰
    /// 2. 业务层一律通过 <c>_repository</c> 访问数据，禁止直接依赖 <c>AppDbContext</c>
    /// </remarks>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields",
        Justification = "基类以 protected readonly 字段形式向派生 Service 暴露仓储/缓存，避免无谓的属性包装。")]
    public class BaseService(Repository repository, ICacheService cacheService)
    {
        protected readonly Repository _repository = repository; // 泛型仓储（Scoped）
        protected readonly ICacheService _cacheService = cacheService; // 缓存对象

        /// <summary>
        /// 保存数据（异步为了保证事务）
        /// </summary>
        protected async Task<bool> SaveAsync()
        {
            return await _repository.SaveAsync();
        }
    }
}
