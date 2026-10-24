namespace Contracts.Modules.System
{
    /// <summary>
    /// 地区文件导入编排服务：接收上传文件 → 建统一任务 → 入队后台作业；作业执行中回写任务并实时推送
    /// </summary>
    public interface IAreaImportService
    {
        /// <summary>
        /// 接收上传的行政区划 JSON 文件：校验大小 → 临时落盘 → 创建统一任务记录（RegionImport）→ 入队后台作业
        /// </summary>
        /// <param name="fileName">上传文件名（入库任务元数据，供异步作业列表辨识）</param>
        /// <param name="length">上传文件大小（字节，用于大小校验）</param>
        /// <param name="fileStream">上传文件数据流</param>
        /// <returns>任务记录 ID（jobId）</returns>
        Task<long> EnqueueFileImportAsync(string fileName, long length, Stream fileStream);

        /// <summary>
        /// 执行导入业务（后台作业调度入口调用）：解析文件 → 幂等导入 → 回写任务状态/进度 → 定向推送 job.* 实时事件 → 清理临时文件
        /// </summary>
        /// <param name="jobId">统一任务记录 ID（Job 表主键）</param>
        /// <param name="tempFilePath">上传 JSON 的临时文件绝对路径</param>
        /// <param name="userId">任务归属用户 ID（用于实时事件定向推送）</param>
        Task ExecuteImportAsync(long jobId, string tempFilePath, int userId);
    }
}