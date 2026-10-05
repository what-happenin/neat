using Core.Models;

namespace Contracts
{
    /// <summary>
    /// 登录审计日志服务接口
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 与审计日志（AuditLogs）同属 System 模块，登录成功/失败均落库
    /// 2. 写日志失败不得影响登录主流程（调用方需容错）
    /// </remarks>
    public interface ILoginLogService : IBaseService
    {
        /// <summary>
        /// 记录一条登录日志
        /// </summary>
        /// <param name="log">登录日志数据</param>
        Task RecordAsync(LoginLogDto log);

        /// <summary>
        /// 查询指定用户最近的登录日志（个人中心"最近登录"）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="take">返回条数，默认 10 条</param>
        /// <returns>按登录时间倒序的登录日志</returns>
        Task<List<LoginLogDto>> GetRecentAsync(int userId, int take = 10);

        /// <summary>
        /// 后台分页查询登录日志
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="userName">登录标识关键字（可选）</param>
        /// <param name="isSuccess">是否成功（可选）</param>
        /// <returns>登录日志分页结果</returns>
        Task<PaginationList<LoginLogDto>> GetPageAsync(PageParameter pageParam, string? userName, bool? isSuccess);
    }
}
