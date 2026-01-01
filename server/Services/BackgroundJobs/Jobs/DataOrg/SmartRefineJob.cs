using System.Threading.Tasks;
using Common.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.Logging;
using Services.DataOrg.SmartRefine;

namespace Services.BackgroundJobs.Jobs.DataOrg
{
    public class SmartRefineJob
    {
        private readonly ILogger<SmartRefineJob> _logger;
        private readonly ISmartRefineService _service;

        public SmartRefineJob(ILogger<SmartRefineJob> logger, ISmartRefineService service)
        {
            _logger = logger;
            _service = service;
        }

        public async Task ExecuteAsync(long jobId)
        {
            await SafeJobRunner.RunAsync(async () =>
            {
                await _service.ExecuteRefineJobAsync(jobId);
            }, _logger, $"SmartRefineJob-{jobId}");
        }
    }
}
