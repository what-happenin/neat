using System.Security.Claims;

namespace Contracts.Platform.Config
{
    /// <summary>
    /// 当前登录用户上下文服务接口
    /// </summary>
    public interface ICurrentUserService : IBaseService
    {
        /// <summary>
        /// 获取当前登录用户ID
        /// </summary>
        int GetUserId();

        /// <summary>
        /// 获取当前登录用户名
        /// </summary>
        string? GetUserName();

        /// <summary>
        /// 判断当前登录用户是否超管
        /// </summary>
        Task<bool> IsSuperAdminAsync();

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        Task<ApplicationUser?> GetUserAsync();

        /// <summary>
        /// 获取当前登录用户角色所有Claims
        /// </summary>
        Task<List<Claim>> GetRoleClaimsAsync();

        /// <summary>
        /// 修改用户密码
        /// </summary>
        Task<bool> UpdatePasswordAsync(PasswordDto modelDto);
    }
}
