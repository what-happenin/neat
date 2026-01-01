using System.Threading.Tasks;
using Model.Dtos.DataOrg;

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
    }
}
