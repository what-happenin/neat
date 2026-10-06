using Domain.Dtos.OpenApi;

namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 身份认证服务接口（登录、令牌、三方授权、密码重置统一入口）
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 归属 Auth 模块：承载动态认证动作，账号静态数据由 Identity 模块负责
    /// 2. 登录前统一做防爆破校验，成功/失败均写登录审计日志
    /// </remarks>
    public interface IAuthService : IBaseService
    {
        /// <summary>
        /// 公开注册：校验注册开关、保留关键字、审核策略与注册间隔后创建普通用户账号
        /// </summary>
        /// <param name="dto">注册入参（用户名、密码）</param>
        /// <returns>注册结果（仅含用户ID与用户名）</returns>
        Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto dto);

        /// <summary>
        /// 用户名/邮箱/手机号 + 密码登录，校验验证码后颁发访问令牌
        /// </summary>
        /// <param name="loginDto">登录入参（账号、密码、验证码）</param>
        /// <returns>访问令牌与刷新令牌</returns>
        Task<Tokens> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// 短信验证码直接登录并颁发访问令牌
        /// </summary>
        /// <param name="modelDto">手机号与短信验证码</param>
        /// <returns>访问令牌与刷新令牌</returns>
        Task<Tokens> PhoneAsync(LoginPhoneDto modelDto);

        /// <summary>
        /// 三方授权回调换取令牌：按外部平台的用户标识签发本系统令牌
        /// </summary>
        /// <param name="userId">本系统内已绑定三方账号的用户ID</param>
        /// <returns>访问令牌与刷新令牌</returns>
        Task<Tokens> OAuthAsync(int userId);

        /// <summary>
        /// 通过手机或邮箱验证码重设登录密码
        /// </summary>
        /// <param name="modelDto">取回方式、联系方式、验证码与新密码</param>
        /// <returns>是否重置成功</returns>
        Task<bool> ResetAsync(PasswordResetDto modelDto);
    }
}
