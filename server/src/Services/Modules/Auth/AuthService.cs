using Contracts.Modules.Auth;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 登录认证服务：密码/短信/三方登录与密码重置
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 归属 Auth 模块：作为统一门面承接认证入口
    /// 2. 具体工作流下沉到独立小服务，降低构造函数依赖与单类复杂度
    /// </remarks>
    public class AuthService(
        IAuthenticationWorkflow authenticationWorkflow,
        IRegistrationService registrationService,
        IPasswordResetService passwordResetService) : IAuthService
    {
        private readonly IAuthenticationWorkflow _authenticationWorkflow = authenticationWorkflow;
        private readonly IRegistrationService _registrationService = registrationService;
        private readonly IPasswordResetService _passwordResetService = passwordResetService;

        /// <summary>
        /// 公开注册：校验注册开关、保留关键字、审核策略与注册间隔后创建普通用户账号
        /// </summary>
        public Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto dto)
            => _registrationService.RegisterAsync(dto);

        /// <summary>
        /// 用户名/邮箱/手机号 + 密码登录：校验验证码、防爆破、账号状态与密码，颁发访问令牌
        /// </summary>
        public Task<Tokens> LoginAsync(LoginDto loginDto)
            => _authenticationWorkflow.LoginAsync(loginDto);

        /// <summary>
        /// 短信验证码直接登录：校验验证码后按手机号定位用户并颁发访问令牌
        /// </summary>
        public Task<Tokens> PhoneAsync(LoginPhoneDto modelDto)
            => _authenticationWorkflow.PhoneAsync(modelDto);

        /// <summary>
        /// 三方授权换令牌：按外部平台用户标识找到本系统用户并颁发访问令牌
        /// </summary>
        public Task<Tokens> OAuthAsync(int userId)
            => _authenticationWorkflow.OAuthAsync(userId);

        /// <summary>
        /// 通过手机或邮箱验证码重设登录密码
        /// </summary>
        public Task<bool> ResetAsync(PasswordResetDto modelDto)
            => _passwordResetService.ResetAsync(modelDto);
    }
}
