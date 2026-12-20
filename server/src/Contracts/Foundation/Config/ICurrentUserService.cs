using System.Security.Claims;

namespace Contracts.Foundation.Config
{
    /// <summary>
    /// 当前登录用户上下文服务接口
    /// </summary>
    public interface ICurrentUserService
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
        /// 获取当前会话ID（JWT jti）。
        /// </summary>
        string? GetSessionId();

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

        /// <summary>
        /// 验证当前登录用户密码（只校验不改；用于锁屏解锁等场景，错误抛 ResponseException）
        /// </summary>
        Task VerifyPasswordAsync(string password);

        /// <summary>
        /// 判断手机号是否已被注册
        /// </summary>
        Task<bool> ExistsByPhoneAsync(string phone);

        /// <summary>
        /// 判断邮箱是否已被注册
        /// </summary>
        Task<bool> ExistsByEmailAsync(string email);
    }
}
