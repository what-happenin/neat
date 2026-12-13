using Domain.Dtos.Monitor;

namespace Contracts.Modules.Monitor
{
    /// <summary>
    /// 缓存监控服务接口（管理员视角：Redis 概览、键扫描与危险写操作）。
    /// </summary>
    public interface ICacheMonitorService
    {
        /// <summary>
        /// 获取缓存监控概览。
        /// </summary>
        /// <param name="database">当前选中的逻辑数据库。</param>
        /// <returns>缓存监控聚合数据。</returns>
        Task<CacheMonitorDto> GetOverviewAsync(int database = 0);

        /// <summary>
        /// 扫描缓存键列表。
        /// </summary>
        /// <param name="param">扫描条件。</param>
        /// <returns>键列表结果。</returns>
        Task<CacheKeyListDto> GetKeysAsync(CacheKeyQueryParameter param);

        /// <summary>
        /// 删除单个缓存键。
        /// </summary>
        /// <param name="database">逻辑数据库。</param>
        /// <param name="key">逻辑键名。</param>
        /// <returns>删除结果。</returns>
        Task<CacheKeyMutationResultDto> DeleteKeyAsync(int database, string key);

        /// <summary>
        /// 批量删除缓存键。
        /// </summary>
        /// <param name="request">批量删除请求。</param>
        /// <returns>删除结果。</returns>
        Task<CacheKeyMutationResultDto> DeleteKeysAsync(CacheKeyBatchDeleteRequest request);

        /// <summary>
        /// 按匹配条件清空缓存键。
        /// </summary>
        /// <param name="request">清空请求。</param>
        /// <returns>删除结果。</returns>
        Task<CacheKeyMutationResultDto> FlushKeysAsync(CacheKeyFlushRequest request);
    }
}
