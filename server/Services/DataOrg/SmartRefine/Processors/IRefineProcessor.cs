using System.Threading.Tasks;
using Domain.Dtos.DataOrg.SmartRefine;

namespace Services.DataOrg.SmartRefine.Processors
{
    public interface IRefineProcessor
    {
        /// <summary>
        /// 核心精炼逻辑：Raw -> Refined
        /// </summary>
        Task<RefineResult> ProcessAsync(object rawData, RefineConfig config);

        /// <summary>
        /// 批量处理 (优化 Token 消耗)
        /// </summary>
        Task<List<RefineResult>> ProcessBatchAsync(List<object> rawDataList, RefineConfig config);
    }
}
