using Domain.Entities;
using Domain.Dtos;
using Domain.Dtos.Common;
using Core.Helpers;
using Core.Models;

namespace Contracts
{
    /// <summary>
    /// 管理日志接口
    /// </summary>
    public interface IManagerLogService : IBaseService 
    {
        /// <summary>
        /// 分页查询日志
        /// </summary>
        /// <param name="searchParam"></param>
        /// <param name="pageParam"></param>
        /// <returns></returns>
        Task<PaginationList<ManagerLogs>> GetPagedListAsync(ManagerLogParameter searchParam, PageParameter pageParam);

        /// <summary>
        /// 获取日志详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ManagerLogs?> GetDetailAsync(int id);

        /// <summary>
        /// 清理旧日志
        /// </summary>
        /// <param name="daysAgo"></param>
        /// <returns></returns>
        Task<int> CleanupLogsAsync(int daysAgo = 30);
    }
}
