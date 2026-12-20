using Contracts.Modules.Auth;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Domain.Dtos.Config;
using Domain.Entities.Identity;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Contracts.Foundation.Config;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 登录工作流服务：密码登录、短信登录与三方登录。
    /// </summary>
    public class AuthenticationWorkflowService(
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        ILoginLogService loginLogService,
        IAuthSessionService authSessionService,
        ISecurityPolicyEnforcer securityPolicyEnforcer,
        ICaptchaValidator captchaValidator,
        ITextProvider textProvider,
        ILogger<AuthenticationWorkflowService> logger,
        IConfigService configService) : IAuthenticationWorkflow
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly ILoginLogService _loginLogService = loginLogService;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ISecurityPolicyEnforcer _securityPolicyEnforcer = securityPolicyEnforcer;
        private readonly ICaptchaValidator _captchaValidator = captchaValidator;
        private readonly ILogger<AuthenticationWorkflowService> _logger = logger;
        private readonly IConfigService _configService = configService;

        /// <summary>
        /// 用户名/邮箱/手机号 + 密码登录。
        /// </summary>
        /// <param name="loginDto">登录参数。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        public async Task<Tokens> LoginAsync(LoginDto loginDto)
        {
            // 登录验证码形态分流（登录设置）：关闭时不校验；图形走 codeKey/codeValue，滑块走一次性令牌
            if (await IsCaptchaEnabledAsync())
            {
                if (await IsSlideCaptchaEnabledAsync())
                {
                    await _captchaValidator.VerifySlideAsync(loginDto.CodeKey);
                }
                else
                {
                    await _captchaValidator.VerifyAsync(loginDto.CodeKey, loginDto.CodeValue);
                }
            }

            var identifier = loginDto.UserName?.Trim() ?? string.Empty;
            var user = await FindUserForPasswordLoginAsync(identifier);
            var guardKey = _securityPolicyEnforcer.BuildGuardKey(identifier, user);

            await _securityPolicyEnforcer.EnsureNotLockedAsync(guardKey);

            if (user == null)
            {
                await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey);
                await WriteLoginLogAsync(0, identifier, LoginTypes.Password, false, _textProvider.Get("Common.UserNotFound"));
                throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
            }

            _securityPolicyEnforcer.EnsureUserStatusValid(user);
            await EnsureNotManualLockedAsync(user);
            await VerifyPasswordAsync(user, identifier, guardKey, loginDto.Password ?? string.Empty);

            await _cacheService.RemoveAsync(guardKey);
            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, true, null);
            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 短信验证码直接登录。
        /// </summary>
        /// <param name="modelDto">手机号与短信验证码。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        public async Task<Tokens> PhoneAsync(LoginPhoneDto modelDto)
        {
            var identifier = modelDto.Phone?.Trim() ?? string.Empty;
            // 认证定位手机号：需绕过数据权限行级过滤（同 FindUserForPasswordLoginAsync 的理由）
            var user = await _userManager.Users.IgnoreQueryFilters().Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.PhoneNumber == modelDto.Phone);
            var guardKey = _securityPolicyEnforcer.BuildGuardKey(identifier, user);

            await _securityPolicyEnforcer.EnsureNotLockedAsync(guardKey);

            var cacheValue = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty)
                ?? throw new ResponseException(_textProvider.Get("Auth.Captcha.Expired"));
            var codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            if (!string.Equals(codeSecret, cacheValue, StringComparison.Ordinal))
            {
                await WriteLoginLogAsync(user?.Id ?? 0, identifier, LoginTypes.Sms, false, _textProvider.Get("Auth.Captcha.InvalidResend"));
                await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey, user);
                throw new ResponseException(_textProvider.Get("Auth.Captcha.InvalidResend"));
            }

            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null)
            {
                await WriteLoginLogAsync(0, identifier, LoginTypes.Sms, false, _textProvider.Get("Common.UserNotFound"));
                throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
            }

            _securityPolicyEnforcer.EnsureUserStatusValid(user);
            await _cacheService.RemoveAsync(guardKey);
            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Sms, true, null);

            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 三方授权登录。
        /// </summary>
        /// <param name="userId">本系统用户ID。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        public async Task<Tokens> OAuthAsync(int userId)
        {
            // 三方授权登录：同样按 Id 定位账号，需绕过数据权限行级过滤
            var user = await _userManager.Users.IgnoreQueryFilters().Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                await WriteLoginLogAsync(0, userId.ToString(), LoginTypes.OAuth, false, _textProvider.Get("Common.UserNotFound"));
                throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
            }

            _securityPolicyEnforcer.EnsureUserStatusValid(user);
            await WriteLoginLogAsync(user.Id, user.UserName, LoginTypes.OAuth, true, null);
            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 按用户名/邮箱/手机号任一标识定位账号（认证专用）。
        /// <para>
        /// 必须绕过数据权限行级过滤：登录阶段尚不存在"当前用户上下文"（匿名请求 CurrentUserId=0），
        /// 若套用 Self/Org 过滤会把"由他人创建但本人合法持有凭据"的账号一并拦掉（管理员建号后无法登录）。
        /// 认证是身份定位，不是业务数据浏览，故用 IgnoreQueryFilters 放开行级过滤，仅保留软删（IsDeleted）排除。
        /// </summary>
        private async Task<ApplicationUser?> FindUserForPasswordLoginAsync(string identifier)
        {
            return await _userManager.Users
                .IgnoreQueryFilters()
                .Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.UserName == identifier || x.Email == identifier || x.PhoneNumber == identifier);
        }

        /// <summary>
        /// 校验账号是否被管理员手动锁定（D-3：手动锁与自动锁并存，登录须各自拦截）。
        /// </summary>
        /// <param name="user">账号实体。</param>
        private Task EnsureNotManualLockedAsync(ApplicationUser user)
        {
            if (user.IsManualLocked)
            {
                // 手动锁定也用 UserLocked 错误码，前端按"账号锁定"统一提示
                throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.AccountManualLocked"), ErrorCode.UserLocked);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 校验密码。
        /// </summary>
        /// <param name="user">账号实体。</param>
        /// <param name="identifier">输入标识。</param>
        /// <param name="guardKey">防爆破计数键。</param>
        /// <param name="password">输入密码。</param>
        private async Task VerifyPasswordAsync(ApplicationUser user, string identifier, string guardKey, string password)
        {
            var loginResult = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
            if (loginResult.Succeeded)
            {
                return;
            }

            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, false, _textProvider.Get("Auth.Login.InvalidCredentials"));
            await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey, user);
            throw new ResponseException(_textProvider.Get("Auth.Login.InvalidCredentials"));
        }

        /// <summary>
        /// 写登录审计日志。
        /// </summary>
        /// <param name="userId">用户ID。</param>
        /// <param name="userName">用户名。</param>
        /// <param name="loginType">登录类型。</param>
        /// <param name="isSuccess">是否成功。</param>
        /// <param name="failReason">失败原因。</param>
        private async Task WriteLoginLogAsync(int userId, string? userName, int loginType, bool isSuccess, string? failReason)
        {
            try
            {
                var client = _authSessionService.GetClientInfo();
                await _loginLogService.RecordAsync(new LoginLogDto
                {
                    UserId = userId,
                    UserName = userName,
                    LoginType = loginType,
                    IsSuccess = isSuccess,
                    FailReason = failReason,
                    Ip = client.Ip,
                    UserAgent = client.UserAgent,
                    LoginTime = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[Auth] 记录登录日志失败：{UserName}", userName);
            }
        }

        /// <summary>
        /// 登录验证码开关是否开启（登录设置 LoginPage 配置；未保存按默认开启）。
        /// </summary>
        private async Task<bool> IsCaptchaEnabledAsync()
        {
            var config = await _configService.GetAsync<LoginPageConfig>();
            return config.CaptchaEnabled;
        }

        /// <summary>
        /// 登录验证码形态是否为滑块（登录设置 LoginPage 配置；默认图形验证码）。
        /// </summary>
        private async Task<bool> IsSlideCaptchaEnabledAsync()
        {
            var config = await _configService.GetAsync<LoginPageConfig>();
            return config.CaptchaType == Domain.Enums.System.CaptchaType.Slider;
        }
    }
}
