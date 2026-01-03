using System.Threading.Tasks;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.Logging;

namespace Services.BackgroundJobs.Jobs.System
{
    /// <summary>
    /// 系统日志清理任务：示例删除30天前日志（实际实现请调用日志服务/仓储）
    /// </summary>
    public class CleanupLogsJob
    {
        private readonly ILogger<CleanupLogsJob> _logger;
        public CleanupLogsJob(ILogger<CleanupLogsJob> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 任务执行入口
        /// </summary>
        public async Task ExecuteAsync()
            => await SafeJobRunner.RunAsync(async () =>
            {
                // TODO: 调用日志仓储/服务，删除30天前的日志
                // await _logRepo.DeleteOlderThanAsync(DateTime.UtcNow.AddDays(-30));
                await Task.CompletedTask;
                _logger.LogInformation("CleanupLogsJob completed");
            }, _logger, nameof(CleanupLogsJob));
    }
}

