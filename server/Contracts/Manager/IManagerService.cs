using Domain.Dtos;
using Domain.Dtos.Common;
using Core.Infrastructure.IO.Models;
using Core.Helpers;
using Core.Models;

namespace Contracts
{
    /// <summary>
    /// 管理员信息接口
    /// </summary>
    public interface IManagerService : IBaseService
    {
        #region 查询与列表 (Query & List)

        /// <summary>
        /// 分页获取管理员列表
        /// </summary>
        Task<PaginationList<ManagersDto>> GetPageAsync(PageParameter pageParam, ManagerParameter searchParam);

        /// <summary>
        /// 获取导出数据
        /// </summary>
        Task<List<ManagersDto>> GetAllForExportAsync(ManagerParameter searchParam);

        #endregion

        #region 编辑与状态 (Edit & Status)

        /// <summary>
        /// 添加管理员
        /// </summary>
        Task<ManagersDto> AddAsync(ManagersEditDto modelDto);

        /// <summary>
        /// 修改管理员
        /// </summary>
        Task<bool> UpdateAsync(int id, ManagersEditDto modelDto);

        /// <summary>
        /// 批量更新状态
        /// </summary>
        Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status);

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

        #endregion

        #region 导入与导出 (Import & Export)

        /// <summary>
        /// 批量导入
        /// </summary>
        Task<ImportResult<ManagerImportDto>> ImportAsync(Stream fileStream, string fileExtension);

        /// <summary>
        /// 生成导入模板
        /// </summary>
        Task<ExportResult> GenerateTemplateAsync(string format);

        #endregion

        #region 注册与安全 (Auth & Security)

        /// <summary>
        /// 注册管理员(教师)
        /// </summary>
        Task<ManagersDto> RegisterManagerAsync(ManagerRegisterDto dto);

        /// <summary>
        /// 忘记密码
        /// </summary>
        Task ForgotPasswordAsync(ForgotPasswordDto dto);

        /// <summary>
        /// 重置密码
        /// </summary>
        Task ResetPasswordAsync(ResetPasswordByEmailDto dto);

        #endregion
    }
}