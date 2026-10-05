using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Contracts.Identity;
using Domain.Dtos.Identity;
using Domain.Dtos.OpenApi;
using Domain.Enums.System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Contracts;
using Domain.Entities.Identity;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 登录认证服务：密码/短信/三方登录与密码重置
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 登录前统一做"防爆破"计数校验（连续失败达阈值即锁定）
    /// 2. 成功/失败均写登录审计日志
    /// 3. 重置密码等敏感动作触发全局踢出（旧令牌立即失效）
    /// </remarks>
    public class AuthService(
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration,
        IWebHostEnvironment env,
        ILoginLogService loginLogService,
        IAuthSecurityService authSecurityService,
        IPasswordComplexityValidator passwordComplexityValidator,
        IOptions<AccountSecurityOptions> securityOptions,
        ILogger<AuthService> logger) : BaseService(null, cacheService), IAuthService
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;
        private readonly IWebHostEnvironment _env = env;
        private readonly ILoginLogService _loginLogService = loginLogService;
        private readonly IAuthSecurityService _authSecurityService = authSecurityService;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;
        private readonly AccountSecurityOptions _securityOptions = securityOptions.Value;
        private readonly ILogger<AuthService> _logger = logger;

        /// <summary>连续失败锁定阈值（与 Identity 内置锁定策略同源）</summary>
        private int MaxFailedAttempts => _securityOptions.MaxFailedAttempts > 0 ? _securityOptions.MaxFailedAttempts : 5;

        /// <summary>锁定时长（分钟）</summary>
        private int LockMinutes => _securityOptions.LockMinutes > 0 ? _securityOptions.LockMinutes : 15;

        /// <summary>用户名/邮箱/手机号 + 密码登录：校验验证码、防爆破、账号状态与密码，颁发访问令牌</summary>
        public async Task<Tokens> LoginAsync(LoginDto loginDto)
        {
            if (!IsVerificationBypassed())
            {
                var code = await _cacheService.GetAsync<string>(loginDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重试");
                if (code.ToString()?.ToLower() != loginDto.CodeValue?.ToLower())
                {
                    throw new ResponseException("验证码有误，请重试");
                }
                await _cacheService.RemoveAsync(loginDto.CodeKey ?? string.Empty);
            }

            var identifier = loginDto.UserName?.Trim() ?? string.Empty;
            var user = await FindUserForPasswordLoginAsync(identifier);
            var guardKey = BuildGuardKey(identifier, user);

            await EnsureNotLockedAsync(guardKey);

            if (user == null)
            {
                await CountLoginFailureAsync(guardKey);
                await WriteLoginLogAsync(0, identifier, LoginTypes.Password, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }

            EnsureUserStatusValid(user);

            var loginResult = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password ?? string.Empty, true);
            if (!loginResult.Succeeded)
            {
                if (loginResult.IsLockedOut)
                {
                    await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, false, "账户已锁定");
                    var time = user.LockoutEnd?.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                    throw new ResponseException($"账户已锁定，请于 {time} 后重试", ErrorCode.UserLocked);
                }

                await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, false, "密码不正确");
                await CountLoginFailureAsync(guardKey);
                throw new ResponseException("用户名或密码不正确");
            }

            await _cacheService.RemoveAsync(guardKey);
            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, true, null);

            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>短信验证码直接登录：校验验证码后按手机号定位用户并颁发访问令牌</summary>
        public async Task<Tokens> PhoneAsync(LoginPhoneDto modelDto)
        {
            var identifier = modelDto.Phone?.Trim() ?? string.Empty;
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == modelDto.Phone);
            var guardKey = BuildGuardKey(identifier, user);

            await EnsureNotLockedAsync(guardKey);

            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重试");
            var cacheValue = cacheObj.ToString();
            var codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            if (codeSecret != cacheValue)
            {
                await WriteLoginLogAsync(user?.Id ?? 0, identifier, LoginTypes.Sms, false, "验证码有误");
                await CountLoginFailureAsync(guardKey);
                throw new ResponseException("验证码有误，请重新获取");
            }
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null)
            {
                await WriteLoginLogAsync(0, identifier, LoginTypes.Sms, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }

            EnsureUserStatusValid(user);
            await _cacheService.RemoveAsync(guardKey);
            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Sms, true, null);

            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>三方授权换令牌：按外部平台用户标识找到本系统用户并颁发访问令牌</summary>
        public async Task<Tokens> OAuthAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                await WriteLoginLogAsync(0, userId.ToString(), LoginTypes.OAuth, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }

            EnsureUserStatusValid(user);
            await WriteLoginLogAsync(user.Id, user.UserName, LoginTypes.OAuth, true, null);

            return await _tokenService.CreateTokenAsync(user.Id);
        }

        /// <summary>通过手机或邮箱验证码重设登录密码</summary>
        public async Task<bool> ResetAsync(PasswordResetDto modelDto)
        {
            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重新获取");
            var cacheValue = cacheObj.ToString();
            string codeSecret;
            string identifier;
            if (modelDto.Method == 1)
            {
                if (string.IsNullOrEmpty(modelDto.Phone)) throw new ResponseException("请填写手机号码");
                identifier = modelDto.Phone;
                codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            }
            else if (modelDto.Method == 2)
            {
                if (string.IsNullOrEmpty(modelDto.Email)) throw new ResponseException("请填写邮箱地址");
                identifier = modelDto.Email;
                codeSecret = _md5HashingService.Hash32(modelDto.Email + modelDto.CodeValue);
            }
            else
            {
                throw new ResponseException("请选择取回方式");
            }

            if (string.IsNullOrWhiteSpace(modelDto.NewPassword)) throw new ResponseException("新密码不能为空");

            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => (modelDto.Method == 1 && x.PhoneNumber == modelDto.Phone) || (modelDto.Method == 2 && x.Email == modelDto.Email));

            // 重置码同样纳入防爆破：避免通过枚举验证码重置他人密码
            var guardKey = BuildGuardKey(identifier, user);
            await EnsureNotLockedAsync(guardKey);

            if (codeSecret != cacheValue)
            {
                await CountLoginFailureAsync(guardKey);
                throw new ResponseException("验证码有误，请重新获取");
            }
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null) throw new ResponseException("用户不存在或已删除");

            _passwordComplexityValidator.Validate(modelDto.NewPassword);

            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, modelDto.NewPassword);
            if (!result.Succeeded) throw new ResponseException(result.Errors.FirstOrDefault()?.Description);

            // 重置密码后作废该用户全部旧凭证
            await _cacheService.RemoveAsync(guardKey);
            await _authSecurityService.KickoutAsync(user.Id, "验证码重置密码");

            return true;
        }

        /// <summary>开发/本地/测试环境是否跳过图形验证码校验（受 SecuritySettings:BypassVerificationCode 覆盖）</summary>
        private bool IsVerificationBypassed()
        {
            var bypass = _configuration.GetValue<bool?>("SecuritySettings:BypassVerificationCode");
            if (bypass.HasValue) return bypass.Value;

            return _env.IsDevelopment() || _env.IsEnvironment("Local") || _env.IsEnvironment("Test");
        }

        /// <summary>按用户名/邮箱/手机号任一标识定位账号，未找到返回 null</summary>
        private async Task<ApplicationUser?> FindUserForPasswordLoginAsync(string identifier)
        {
            return await _userManager.Users
                .FirstOrDefaultAsync(x => x.UserName == identifier || x.Email == identifier || x.PhoneNumber == identifier);
        }

        /// <summary>校验账号状态：未验证/待审核/禁用时禁止登录</summary>
        private static void EnsureUserStatusValid(ApplicationUser user)
        {
            if (user.Status == UserAccountStatus.PendingVerification) throw new ResponseException("账户未验证，请验证通过后登录");
            if (user.Status == UserAccountStatus.PendingReview) throw new ResponseException("账户待审核，请等待审核后登录");
            if (user.Status == UserAccountStatus.Disable) throw new ResponseException("账户异常，请联系管理员");
        }

        /// <summary>
        /// 生成防爆破计数键：已定位到账号时按用户ID计数（避免换用户名绕过），否则按输入标识计数
        /// </summary>
        private static string BuildGuardKey(string identifier, ApplicationUser? user)
            => user != null ? AuthCacheKeys.LoginFailByUser(user.Id) : AuthCacheKeys.LoginFailByIdentifier(identifier);

        /// <summary>校验是否处于锁定期，命中则直接拒绝</summary>
        private async Task EnsureNotLockedAsync(string guardKey)
        {
            var count = await _cacheService.GetAsync<int?>(guardKey) ?? 0;
            if (count >= MaxFailedAttempts)
            {
                throw new ResponseException($"失败次数过多，账户已锁定，请 {LockMinutes} 分钟后重试", ErrorCode.UserLocked);
            }
        }

        /// <summary>累加失败次数；达到阈值时抛出锁定异常（计数器过期即自动解锁）</summary>
        private async Task CountLoginFailureAsync(string guardKey)
        {
            var count = (await _cacheService.GetAsync<int?>(guardKey) ?? 0) + 1;
            await _cacheService.SetAsync(guardKey, count, TimeSpan.FromMinutes(LockMinutes));

            if (count >= MaxFailedAttempts)
            {
                throw new ResponseException($"失败次数过多，账户已锁定 {LockMinutes} 分钟", ErrorCode.UserLocked);
            }
        }

        /// <summary>写登录审计日志（失败不阻断登录主流程）</summary>
        private async Task WriteLoginLogAsync(int userId, string? userName, int loginType, bool isSuccess, string? failReason)
        {
            try
            {
                var client = _authSecurityService.GetClientInfo();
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
