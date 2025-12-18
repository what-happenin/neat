using Model.Models.System;

namespace IServices
{
    /// <summary>
    /// 文件资产服务接口
    /// </summary>
    public interface IFileAssetService : IBaseService
    {
        /// <summary>
        /// 按ID集合获取当前用户的文件资产
        /// </summary>
        Task<List<FileAsset>> GetByIdsAsync(IEnumerable<long> ids, int ownerUserId);

        /// <summary>
        /// 按ID获取文件资产（无需校验所有者，后台处理使用）
        /// </summary>
        Task<FileAsset?> GetByIdAsync(long id);

        /// <summary>
        /// 创建文件资产记录
        /// </summary>
        Task<long> AddAsync(FileAsset fileAsset);
    }
}

