namespace Core.Infrastructure.Cache
{
    /// <summary>
    /// Redis 专用监控能力（仅 Redis 实现支持；上层需先判断当前缓存实例是否可用）。
    /// </summary>
    public interface IRedisCacheMonitorService
    {
        /// <summary>
        /// 读取 Redis 概览快照。
        /// </summary>
        /// <param name="database">当前选中的逻辑数据库。</param>
        /// <returns>监控快照。</returns>
        Task<RedisCacheInfoSnapshot> GetInfoSnapshotAsync(int database = 0);

        /// <summary>
        /// 按游标扫描键列表。
        /// </summary>
        /// <param name="query">扫描条件。</param>
        /// <returns>扫描结果。</returns>
        Task<RedisScanResult> ScanKeysAsync(RedisScanQuery query);

        /// <summary>
        /// 删除指定逻辑键。
        /// </summary>
        /// <param name="database">逻辑数据库。</param>
        /// <param name="key">逻辑键名（不含实例前缀）。</param>
        /// <returns>是否删除成功。</returns>
        Task<bool> DeleteKeyAsync(int database, string key);

        /// <summary>
        /// 批量删除逻辑键。
        /// </summary>
        /// <param name="database">逻辑数据库。</param>
        /// <param name="keys">逻辑键名集合。</param>
        /// <returns>成功删除数量。</returns>
        Task<long> DeleteKeysAsync(int database, IEnumerable<string> keys);

        /// <summary>
        /// 按当前匹配条件清空键。
        /// </summary>
        /// <param name="query">清空条件。</param>
        /// <returns>成功删除数量。</returns>
        Task<long> FlushKeysAsync(RedisScanQuery query);
    }
}
