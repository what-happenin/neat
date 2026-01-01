using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine.Processors
{
    public class RuleRefineProcessor : IRefineProcessor
    {
        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            // Dummy implementation for MVP
            await Task.Delay(10);
            
            return new RefineResult
            {
                IsSuccess = true,
                Data = rawData,
                Issues = new List<RefineIssue>()
            };
        }
    }
}
