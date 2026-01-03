using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Dtos.System;
using Model.Abstractions.Dtos;
using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine
{
    public interface ISmartRefineService
    {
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
        /// 分析模板文件
        /// </summary>
        Task<TemplateAnalysisResult> AnalyzeTemplateAsync(long fileId);
    }
}
