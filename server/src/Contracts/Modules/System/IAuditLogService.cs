using Core.Models;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 管理日志接口
    /// </summary>
    public interface IAuditLogService
    {
        /// <summary>
        /// 分页查询日志
        /// </summary>
        /// <param name="searchParam"></param>
        /// <param name="pageParam"></param>
        /// <returns></returns>
        Task<PaginationList<AuditLogs>> GetPagedListAsync(AuditLogParameter searchParam, PageParameter pageParam);

        /// <summary>
        /// 获取日志详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<AuditLogs?> GetDetailAsync(int id);

        /// <summary>
        /// 写入一条审计日志
        /// </summary>
        Task<AuditLogs> AddAsync(AuditLogs entity);

        /// <summary>
        /// 清理旧日志
        /// </summary>
        /// <param name="daysAgo"></param>
        /// <returns></returns>
        Task<int> CleanupLogsAsync(int daysAgo = 30);
    }
}
