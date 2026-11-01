using Core.Infrastructure.IO.Models;
using Core.Models;

namespace Contracts.Modules.Identity
{
    /// <summary>
    /// 用户信息接口
    /// </summary>
    public interface IIdentityUserService
    {
        #region 查询与列表 (Query & List)

        /// <summary>
        /// 分页获取用户列表
        /// </summary>
        Task<PaginationList<IdentityUsersDto>> GetPageAsync(PageParameter pageParam, UserParameter searchParam);

        /// <summary>
        /// 获取导出数据
        /// </summary>
        Task<List<IdentityUsersDto>> GetAllForExportAsync(UserParameter searchParam);

        /// <summary>
        /// 按 ID 取用户实体（可选加载角色及角色详情）
        /// </summary>
        Task<ApplicationUser?> GetEntityAsync(int id, bool includeRoles = false);

        /// <summary>
        /// 持久化已有用户实体的变更
        /// </summary>
        Task<bool> UpdateEntityAsync(ApplicationUser entity);

        #endregion

        #region 编辑与状态 (Edit & Status)

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="modelDto">用户入参。</param>
        /// <param name="useSubmittedPassword">
        /// 是否采用调用方提交的密码（默认 false）：
        /// 管理端建号保留 D-1，统一走全局默认密码、忽略提交密码；公开注册传 true，尊重用户自选密码。
        /// </param>
        Task<IdentityUsersDto> AddAsync(IdentityUsersEditDto modelDto, bool useSubmittedPassword = false);

        /// <summary>
        /// 修改用户
        /// </summary>
        Task<bool> UpdateAsync(int id, IdentityUsersEditDto modelDto);

        /// <summary>
        /// 批量更新状态
        /// </summary>
        Task<bool> UpdateStatusBatchAsync(IEnumerable<int> ids, int status);

        /// <summary>
        /// 删除用户
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 批量删除用户
        /// </summary>
        Task<bool> DeleteBatchAsync(IEnumerable<int> ids);

        /// <summary>
        /// 解锁用户
        /// </summary>
        Task<bool> UnlockAsync(int id);

        /// <summary>
        /// 管理员手动锁定用户（置 IsManualLocked + 远期 LockoutEnd 使 Identity 登录拦截生效）
        /// </summary>
        Task<bool> LockAsync(int id, string? reason = null);

        /// <summary>
        /// 管理员重置指定用户的密码为全局默认密码，并标记强制改密（不返回明文）
        /// </summary>
        /// <param name="id">用户 ID</param>
        /// <returns>true 表示已置为默认密码</returns>
        Task<bool> ResetPasswordToDefaultAsync(int id);

        #endregion

        #region 导入与导出 (Import & Export)

        /// <summary>
        /// 批量导入
        /// </summary>
        Task<ImportResult<UserImportDto>> ImportAsync(Stream fileStream, string fileExtension);

        /// <summary>
        /// 生成导入模板
        /// </summary>
        Task<ExportResult> GenerateTemplateAsync(string format);

        #endregion

        #region 密码找回 (Password Recovery)

        /// <summary>
        /// 忘记密码
        /// </summary>
        Task ForgotPasswordAsync(ForgotPasswordDto dto);

        /// <summary>
        /// 重置密码
        /// </summary>
        Task ResetPasswordAsync(ResetPasswordByEmailDto dto);

        #endregion

        #region 个人中心 (Personal Center)

        /// <summary>
        /// 获取当前登录用户资料（防 IDOR：不接受 userId 入参）
        /// </summary>
        Task<AccountProfileDto> GetProfileAsync();

        /// <summary>
        /// 修改当前登录用户资料（仅姓名与头像）
        /// </summary>
        Task<AccountProfileDto> UpdateProfileAsync(ProfileUpdateDto dto);

        /// <summary>
        /// 账号注销（逻辑删除 + 唯一字段混淆 + 作废全部凭证）
        /// </summary>
        Task<bool> SelfCancelAccountAsync(AccountCancelDto dto);

        #endregion

        #region 周期任务 (Scheduled Cleanup)

        /// <summary>
        /// 清理过期刷新令牌：将令牌已过期且仍持有令牌用户的刷新令牌置空（周期任务调用）
        /// </summary>
        /// <returns>置空令牌的用户数</returns>
        Task<int> CleanupExpiredRefreshTokensAsync();

        #endregion
    }
}
