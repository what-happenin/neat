using DataAccess.Repositories;
using Core.Infrastructure.Cache;
using Contracts;
using System.Linq.Expressions;
using Core.Extensions;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Services.Modules.System
{
    /// <summary>
    /// 管理日志实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责审计日志查询
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class AuditLogService(Repository repository, ICacheService cacheService)
        : BaseService(repository, cacheService), IAuditLogService
    {
        /// <summary>
        /// 分页查询日志
        /// </summary>
        public async Task<PaginationList<AuditLogs>> GetPagedListAsync(AuditLogParameter searchParam, PageParameter pageParam)
        {
            // 构建查询条件
            Expression<Func<AuditLogs, bool>> predicate = x => true;

            // 关键字搜索 (用户名/方法/路径/IP/控制器/Action)
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var keyword = searchParam.Keyword.Trim();
                predicate = predicate.And(x => (x.UserName != null && x.UserName.Contains(keyword))
                                            || (x.Method != null && x.Method.Contains(keyword))
                                            || (x.Path != null && x.Path.Contains(keyword))
                                            || (x.IP != null && x.IP.Contains(keyword))
                                            || (x.ControllerName != null && x.ControllerName.Contains(keyword))
                                            || (x.ActionName != null && x.ActionName.Contains(keyword)));
            }

            // 时间范围
            if (searchParam.StartTime.HasValue)
            {
                predicate = predicate.And(x => x.CreatedTime >= searchParam.StartTime.Value);
            }
            if (searchParam.EndTime.HasValue)
            {
                predicate = predicate.And(x => x.CreatedTime <= searchParam.EndTime.Value);
            }

            // 日志类型
            if (searchParam.LogType.HasValue)
            {
                predicate = predicate.And(x => (int)x.LogType == searchParam.LogType.Value);
            }

            // 状态筛选 (Success/Fail)
            if (!string.IsNullOrWhiteSpace(searchParam.LogStatus))
            {
                bool isSuccess = searchParam.LogStatus.Equals("Success", StringComparison.OrdinalIgnoreCase);
                // EF Core 无法翻译 string.StartsWith(char) 重载，表达式树中必须使用字符串重载
#pragma warning disable CA1866
                if (isSuccess)
                {
                    predicate = predicate.And(x => x.StatusCode != null && x.StatusCode.StartsWith("2"));
                }
                else
                {
                    predicate = predicate.And(x => x.StatusCode == null || !x.StatusCode.StartsWith("2"));
                }
#pragma warning restore CA1866
            }

            // 其他精确筛选
            if (!string.IsNullOrWhiteSpace(searchParam.Method))
            {
                predicate = predicate.And(x => x.Method == searchParam.Method);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.StatusCode))
            {
                predicate = predicate.And(x => x.StatusCode == searchParam.StatusCode);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.ControllerName))
            {
                predicate = predicate.And(x => x.ControllerName == searchParam.ControllerName);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.IP))
            {
                predicate = predicate.And(x => x.IP == searchParam.IP);
            }

            // 执行查询
            return await _repository.QueryPageAsync<AuditLogs>(
                pageParam.PageSize,
                pageParam.PageIndex,
                predicate,
                null, // 默认不预加载关联表
                searchParam.OrderBy ?? "-Id" // 默认倒序
            );
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        public async Task<AuditLogs?> GetDetailAsync(int id)
        {
            return await _repository.QueryAsync<AuditLogs>(x => x.Id == id);
        }

        /// <summary>
        /// 写入一条审计日志
        /// </summary>
        public async Task<AuditLogs> AddAsync(AuditLogs entity)
            => await _repository.AddAsync(entity);

        /// <summary>
        /// 清理旧日志（周期任务调用：分页删除，单批 500 条防长事务）
        /// </summary>
        /// <param name="daysAgo">保留天数（删除此天数之前的日志）</param>
        /// <returns>实际删除条数</returns>
        public async Task<int> CleanupLogsAsync(int daysAgo)
        {
            const int batchSize = 500;
            var thresholdDate = DateTime.Now.AddDays(-daysAgo);
            var total = 0;

            while (true)
            {
                // 取最旧的 batchSize 条（配合 IX_CreatedTime 索引，删除游标稳定后移）
                var batch = await _repository.Query<AuditLogs>(asNoTracking: true)
                    .Where(x => x.CreatedTime < thresholdDate)
                    .OrderBy(x => x.CreatedTime)
                    .Take(batchSize)
                    .ToListAsync();

                if (batch.Count == 0)
                {
                    break;
                }

                await _repository.DeleteRangeAsync(batch);
                total += batch.Count;
            }

            return total;
        }
    }
}
