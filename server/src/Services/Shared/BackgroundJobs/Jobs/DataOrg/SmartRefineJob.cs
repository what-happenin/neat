using Hangfire;
using Services.Modules.DataOrg.SmartRefine;

namespace Services.Shared.BackgroundJobs.Jobs.DataOrg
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
