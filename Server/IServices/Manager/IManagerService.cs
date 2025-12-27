using Model.ViewModels;
using Model.ViewModels.Common;
using Common.Infrastructure.IO.Models;
using Common.Helpers;

namespace IServices
{
    /// <summary>
    /// 管理员信息接口
    /// </summary>
    public interface IManagerService : IBaseService
    {
        /// <summary>
        /// 分页获取管理员列表
        /// </summary>
        Task<PaginationList<ManagersDto>> GetPageAsync(PageParamater pageParam, ManagerParameter searchParam);

        /// <summary>
        /// 添加管理员
        /// </summary>
        Task<ManagersDto> AddAsync(ManagersEditDto modelDto);

        /// <summary>
        /// 修改管理员
        /// </summary>
        Task<bool> UpdateAsync(int id, ManagersEditDto modelDto);

        /// <summary>
        /// 删除管理员
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 批量删除管理员
        /// </summary>
        Task<bool> DeleteBatchAsync(IEnumerable<int> ids);

        /// <summary>
        /// 解锁管理员
        /// </summary>
        Task<bool> UnlockAsync(int id);

        /// <summary>
        /// 获取导出数据
        /// </summary>
        Task<List<ManagersDto>> GetAllForExportAsync(ManagerParameter searchParam);

        /// <summary>
        /// 批量导入
        /// </summary>
        Task<ImportResult<ManagerImportDto>> ImportAsync(Stream fileStream, string fileExtension);

        /// <summary>
        /// 生成导入模板
        /// </summary>
        Task<ExportResult> GenerateTemplateAsync(string format);

        /// <summary>
        /// 批量更新状态
        /// </summary>
        Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status);
    }
}
