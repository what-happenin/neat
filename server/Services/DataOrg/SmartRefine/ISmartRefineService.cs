using System.Threading.Tasks;
using Domain.Dtos.DataOrg;
using Domain.Dtos.DataOrg.SmartRefine;
using Domain.Dtos.System;
using Domain.Abstractions.Dtos;
using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine
{
    public interface ISmartRefineService
    {
        /// <summary>
        /// 创建精炼任务 (包含模板快照逻辑)
        /// </summary>
        Task<long> CreateRefineJobAsync(SmartRefineJobMeta meta, long userId);

        /// <summary>
        /// 执行精炼任务 (被 BackgroundJob 调用)
        /// </summary>
        Task ExecuteRefineJobAsync(long jobId);
        
        /// <summary>
        /// (可选) 单条数据预览测试
        /// </summary>
        Task<RefineResult> TestRefineAsync(object sourceData, RefineConfig config);

        /// <summary>
        /// 获取任务结果预览 (分页)
        /// </summary>
        Task<SmartRefineResultDto?> GetPagedResultAsync(long jobId, SmartRefineResultQuery query);

        /// <summary>
        /// 获取任务结果用于导出 (全量)
        /// </summary>
        Task<List<Dictionary<string, object>>> GetExportDataAsync(long jobId);

        /// <summary>
        /// 获取任务详情
        /// </summary>
        Task<SmartRefineJobDto?> GetJobDetailsAsync(long jobId);

        /// <summary>
        /// 获取任务统计数据
        /// </summary>
        Task<RefineTaskStatsDto?> GetTaskStatisticsAsync(long jobId);

        /// <summary>
        /// 获取全局看板统计数据
        /// </summary>
        Task<RefineDashboardStatsDto> GetGlobalStatisticsAsync(long userId, int days = 7);

        /// <summary>
        /// 分析模板文件
        /// </summary>
        Task<TemplateAnalysisResult> AnalyzeTemplateAsync(long fileId);

        // /// <summary>
        // /// 获取我的精炼任务列表
        // /// </summary>
        // Task<PagedResult<SmartRefineJobDto>> GetMyJobsAsync(long userId, SmartRefineJobQuery query);

        
    }
}
