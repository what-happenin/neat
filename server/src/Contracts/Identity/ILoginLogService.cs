using Core.Models;
using Domain.Dtos.Identity;

namespace Contracts.Identity
{
    /// <summary>
    /// 登录审计日志服务
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 登录成功/失败均落库，供个人中心与后台审计查询
    /// 2. 写日志失败不得影响登录主流程（调用方需容错）
    /// </remarks>
    public interface ILoginLogService : IBaseService
    {
        /// <summary>
        /// 记录一条登录日志
        /// </summary>
        Task RecordAsync(LoginLogDto log);

        /// <summary>
        /// 查询指定用户最近的登录日志（个人中心"最近登录"）
        /// </summary>
        Task<List<LoginLogDto>> GetRecentAsync(int userId, int take = 10);

        /// <summary>
        /// 后台分页查询登录日志
        /// </summary>
        Task<PaginationList<LoginLogDto>> GetPageAsync(PageParameter pageParam, string? userName, bool? isSuccess);
    }
}
