using System.Threading.Tasks;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Infrastructure.BackgroundJobs;
using Microsoft.Extensions.Logging;

namespace Services.BackgroundJobs.Jobs.Member
{
    /// <summary>
    /// 清理过期验证码/令牌等短期凭据（如有持久化或缓存服务，在此处做过期清理）
    /// </summary>
    public class ClearExpiredVerificationsJob
    {
        private readonly ILogger<ClearExpiredVerificationsJob> _logger;
        public ClearExpiredVerificationsJob(ILogger<ClearExpiredVerificationsJob> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 任务执行入口
        /// </summary>
        public async Task ExecuteAsync()
            => await SafeJobRunner.RunAsync(async () =>
            {
                // TODO: 调用验证码/令牌存储清理逻辑，例如缓存键扫描与过期清除
                await Task.CompletedTask;
                _logger.LogInformation("ClearExpiredVerificationsJob completed");
            }, _logger, nameof(ClearExpiredVerificationsJob));
    }
}

