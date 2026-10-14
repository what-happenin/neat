using Core.Models;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 登录审计日志服务接口
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 与审计日志（AuditLogs）同属 System 模块，登录成功/失败均落库
    /// 2. 写日志失败不得影响登录主流程（调用方需容错）
    /// </remarks>
    public interface ILoginLogService
    {
        /// <summary>
        /// 记录一条登录日志
        /// </summary>
        /// <param name="log">登录日志数据</param>
        Task RecordAsync(LoginLogDto log);

        /// <summary>
        /// 分页查询指定用户的登录日志（个人中心"最近登录"）
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="userId">用户ID</param>
        /// <returns>该用户登录日志分页结果（按登录时间倒序）</returns>
        Task<PaginationList<LoginLogDto>> GetUserPageAsync(PageParameter pageParam, int userId);

        /// <summary>
        /// 后台分页查询登录日志
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="userName">登录标识关键字（可选）</param>
        /// <param name="isSuccess">是否成功（可选）</param>
        /// <returns>登录日志分页结果</returns>
        Task<PaginationList<LoginLogDto>> GetPageAsync(PageParameter pageParam, string? userName, bool? isSuccess);

        /// <summary>
        /// 清理指定天数前的登录日志（周期任务调用，分页删除防长事务）
        /// </summary>
        /// <param name="daysAgo">保留天数（删除此天数之前的日志）</param>
        /// <returns>实际删除条数</returns>
        Task<int> CleanupLogsAsync(int daysAgo);
    }
}
