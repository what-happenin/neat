using System.Threading.Tasks;
using Model.Dtos.DataOrg;

namespace Services.DataOrg.SmartRefine.Processors
{
    public interface IRefineProcessor
    {
        /// <summary>
        /// 核心精炼逻辑：Raw -> Refined
        /// </summary>
        Task<RefineResult> ProcessAsync(object rawData, RefineConfig config);
    }
}
