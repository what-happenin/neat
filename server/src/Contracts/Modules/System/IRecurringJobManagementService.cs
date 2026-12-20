using Core.Models;
using Domain.Dtos.System;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 周期任务管理服务（定时任务管理 API：配置 CRUD + 调度操作 + 执行历史/统计）
    /// </summary>
    /// <remarks>
    /// 一切调度操作只走 Hangfire 官方 API（IMonitoringApi / IRecurringJobManager / BackgroundJob），
    /// 不直写 Hangfire 表；配置持久化在 <see cref="Domain.Entities.System.SysRecurringJob"/>（DB 优先）。
    /// </remarks>
    public interface IRecurringJobManagementService
    {
        /// <summary>
        /// 周期任务列表（DB 配置 + Hangfire 调度状态聚合）
        /// </summary>
        Task<PaginationList<RecurringJobViewDto>> GetPageAsync(PageParameter pageParam, RecurringJobQueryParameter searchParam);

        /// <summary>
        /// 获取可注册任务目录（新增/复制选型）
        /// </summary>
        Task<List<RecurringJobCatalogDto>> GetCatalogAsync();

        /// <summary>
        /// 新增周期任务（仅已注册 JobId，落库 + 注册调度）
        /// </summary>
        Task<RecurringJobViewDto> AddAsync(RecurringJobSaveDto dto);

        /// <summary>
        /// 编辑周期任务（落库 + 同步调度器；启停幂等）
        /// </summary>
        Task<RecurringJobViewDto> UpdateAsync(int id, RecurringJobSaveDto dto);

        /// <summary>
        /// 删除周期任务（删 DB 记录 + 移出调度器）
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// 立即执行周期任务
        /// </summary>
        Task TriggerAsync(int id);

        /// <summary>
        /// 执行历史分页（周期 + 一次性作业，IMonitoringApi 只读）
        /// </summary>
        Task<PaginationList<RecurringJobHistoryDto>> GetHistoryPageAsync(PageParameter pageParam, RecurringJobHistoryQueryParameter searchParam);

        /// <summary>
        /// 失败任务重试（BackgroundJob.Requeue）
        /// </summary>
        Task RequeueAsync(string jobId);

        /// <summary>
        /// 汇总统计（头部卡片）
        /// </summary>
        Task<RecurringJobStatsDto> GetStatsAsync();
    }
}