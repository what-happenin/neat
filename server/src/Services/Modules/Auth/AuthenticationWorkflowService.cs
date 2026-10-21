using Contracts.Modules.Auth;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Domain.Entities.Identity;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
        ILogger<AuthenticationWorkflowService> logger) : IAuthenticationWorkflow
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly ILoginLogService _loginLogService = loginLogService;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ISecurityPolicyEnforcer _securityPolicyEnforcer = securityPolicyEnforcer;
        private readonly ICaptchaValidator _captchaValidator = captchaValidator;
        private readonly ILogger<AuthenticationWorkflowService> _logger = logger;

        /// <summary>
        /// 用户名/邮箱/手机号 + 密码登录。
        /// </summary>
        /// <param name="loginDto">登录参数。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        public async Task<Tokens> LoginAsync(LoginDto loginDto)
        {
            await _captchaValidator.VerifyAsync(loginDto.CodeKey, loginDto.CodeValue);

            var identifier = loginDto.UserName?.Trim() ?? string.Empty;
            var user = await FindUserForPasswordLoginAsync(identifier);
            var guardKey = _securityPolicyEnforcer.BuildGuardKey(identifier, user);

            await _securityPolicyEnforcer.EnsureNotLockedAsync(guardKey);

            if (user == null)
            {
                await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey);
                await WriteLoginLogAsync(0, identifier, LoginTypes.Password, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }

            _securityPolicyEnforcer.EnsureUserStatusValid(user);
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
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == modelDto.Phone);
            var guardKey = _securityPolicyEnforcer.BuildGuardKey(identifier, user);

            await _securityPolicyEnforcer.EnsureNotLockedAsync(guardKey);

            var cacheValue = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty)
                ?? throw new ResponseException("验证码已过期，请重试");
            var codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            if (!string.Equals(codeSecret, cacheValue, StringComparison.Ordinal))
            {
                await WriteLoginLogAsync(user?.Id ?? 0, identifier, LoginTypes.Sms, false, "验证码有误");
                await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey, user);
                throw new ResponseException("验证码有误，请重新获取");
            }

            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null)
            {
                await WriteLoginLogAsync(0, identifier, LoginTypes.Sms, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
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
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                await WriteLoginLogAsync(0, userId.ToString(), LoginTypes.OAuth, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }

            _securityPolicyEnforcer.EnsureUserStatusValid(user);
            await WriteLoginLogAsync(user.Id, user.UserName, LoginTypes.OAuth, true, null);
            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 按用户名/邮箱/手机号任一标识定位账号。
        /// </summary>
        /// <param name="identifier">输入标识。</param>
        /// <returns>账号实体。</returns>
        private async Task<ApplicationUser?> FindUserForPasswordLoginAsync(string identifier)
        {
            return await _userManager.Users
                .FirstOrDefaultAsync(x => x.UserName == identifier || x.Email == identifier || x.PhoneNumber == identifier);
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

            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, false, "密码不正确");
            await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey, user);
            throw new ResponseException("用户名或密码不正确");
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
    }
}
