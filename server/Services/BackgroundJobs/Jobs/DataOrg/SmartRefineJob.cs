using System.Threading.Tasks;
using Hangfire;
using Services.DataOrg.SmartRefine;

namespace Services.BackgroundJobs.Jobs.DataOrg
{
    public class SmartRefineJob
    {
        private readonly ISmartRefineService _service;

        public SmartRefineJob(ISmartRefineService service)
        {
            _service = service;
        }

        [JobDisplayName("智能整理任务: {0}")]
        public async Task ExecuteAsync(long jobId)
        {
            await _service.ExecuteRefineJobAsync(jobId);
        }
    }
}
