using Common.Enums;
using Common.Helpers;
using Model.Entities.System;
using Model.Abstractions.Dtos;
using Model.Dtos.System;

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

        /// <summary>
        /// 幂等创建或返回已存在的文件资产（优先按 Sha256 匹配，其次按路径），带并发防抖。
        /// </summary>
        Task<FileAsset> AddOrGetAsync(FileAsset fileAsset);

        /// <summary>
        /// 按ID删除文件资产记录（幂等）。
        /// 不存在亦返回 true。
        /// </summary>
        Task<bool> DeleteAsync(long id);

        Task<PaginationList<FileAssetDto>> GetPageAsync(PageParameter pageParam, FileAssetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);
    }
}
