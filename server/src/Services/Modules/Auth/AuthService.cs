using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Serialization;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using DataAccess.Repositories;
using Contracts;
using Contracts.Modules.Auth;
using Domain.Dtos.OpenApi;
using Domain.Dtos.Config;
using Domain.Enums.System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Identity;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 登录认证服务：密码/短信/三方登录与密码重置
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 归属 Auth 模块：承载动态认证动作，账号静态数据由 Identity 模块负责
    /// 2. 登录前统一做"防爆破"计数校验（连续失败达阈值即锁定）
    /// 3. 成功/失败均写登录审计日志，重置密码等敏感动作触发全局踢出
    /// </remarks>
    public class AuthService(
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        Repository repository,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration,
        IWebHostEnvironment env,
        ILoginLogService loginLogService,
        IAuthSessionService authSessionService,
        IPasswordComplexityValidator passwordComplexityValidator,
        RoleManager<ApplicationRole> roleManager,
        IConfigService configService,
        IIdentityUserService identityUserService,
        ILogger<AuthService> logger) : BaseService(repository, cacheService), IAuthService
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;
        private readonly IWebHostEnvironment _env = env;
        private readonly ILoginLogService _loginLogService = loginLogService;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IConfigService _configService = configService;
        private readonly IIdentityUserService _identityUserService = identityUserService;
        private readonly ILogger<AuthService> _logger = logger;

        /// <summary>连续失败锁定阈值（动态安全策略配置，保存后立即生效；欠佳时兜底 5）</summary>
        private async Task<int> GetMaxFailedAttemptsAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.MaxFailedAttempts > 0 ? config.MaxFailedAttempts : 5;
        }

        /// <summary>锁定时长（分钟；动态安全策略配置，欠佳时兜底 15）</summary>
        private async Task<int> GetLockMinutesAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.LockMinutes > 0 ? config.LockMinutes : 15;
        }

        /// <summary>公开注册：校验注册开关、保留关键字、审核策略与注册间隔后创建普通用户账号</summary>
        public async Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto dto)
        {
            var registerConfig = await TryLoadAccountRegisterConfigAsync();

            // 1. 注册开关：0 开放注册 / 1 关闭注册
            if (registerConfig?.RegStatus == 1)
            {
                throw new ResponseException("系统已关闭注册，请联系管理员");
            }

            // 2. 用户名保留关键字校验
            EnsureUserNameNotReserved(dto.UserName, registerConfig);

            // 3. 用户名唯一性预校验
            if (await _userManager.FindByNameAsync(dto.UserName) != null)
            {
                throw new ResponseException("用户名已存在，请更换");
            }

            // 4. 同一 IP 的注册间隔限制
            await EnsureRegisterIntervalAsync(registerConfig);

            // 5. 解析默认注册角色（优先 DB 注册配置，其次配置 IdentitySettings:Register:DefaultRole，缺省普通用户）
            var role = await ResolveRegisterRoleAsync(registerConfig);

            // 6. 账号落库交由身份模块（静态账号数据管理），密码复杂度由 AddAsync 内部校验
            var created = await _identityUserService.AddAsync(new IdentityUsersEditDto
            {
                UserName = dto.UserName,
                Password = dto.Password,
                RoleId = role.Id,
                // 开启人工审核时置为待审核，管理员审核通过后方可登录
                Status = registerConfig?.RegVerify == 1 ? UserAccountStatus.PendingReview : UserAccountStatus.Normal
            });

            // 7. 注册成功后才记录 IP，避免被恶意请求反复刷新间隔
            await MarkRegisterIntervalAsync(registerConfig);

            return new UserRegisterResultDto
            {
                Id = created.Id,
                UserName = created.UserName
            };
        }

        /// <summary>用户名/邮箱/手机号 + 密码登录：校验验证码、防爆破、账号状态与密码，颁发访问令牌</summary>
        public async Task<Tokens> LoginAsync(LoginDto loginDto)
        {
            // 1. 验证码校验（开发环境可跳过）
            await VerifyCaptchaAsync(loginDto.CodeKey, loginDto.CodeValue);

            // 2. 定位账号并初始化防爆破计数键
            var identifier = loginDto.UserName?.Trim() ?? string.Empty;
            var user = await FindUserForPasswordLoginAsync(identifier);
            var guardKey = BuildGuardKey(identifier, user);

            // 3. 防爆破校验
            await EnsureNotLockedAsync(guardKey);

            // 4. 账号存在性与状态校验
            if (user == null)
            {
                await CountLoginFailureAsync(guardKey);
                await WriteLoginLogAsync(0, identifier, LoginTypes.Password, false, "用户不存在或已删除");
                throw new ResponseException("用户不存在或已删除");
            }
            EnsureUserStatusValid(user);

            // 5. 密码校验（走 Identity 的 CheckPasswordSignInAsync，自带锁定计数）
            await VerifyPasswordAsync(user, identifier, guardKey, loginDto.Password ?? string.Empty);

            // 6. 登录成功：清除防爆破计数、写日志、颁发令牌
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
                await CountLoginFailureAsync(guardKey, user);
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
                await CountLoginFailureAsync(guardKey, user);
                throw new ResponseException("验证码有误，请重新获取");
            }
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null) throw new ResponseException("用户不存在或已删除");

            await _passwordComplexityValidator.ValidateAsync(modelDto.NewPassword);

            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, modelDto.NewPassword);
            if (!result.Succeeded) throw new ResponseException(result.Errors.FirstOrDefault()?.Description);

            // 重置密码后作废该用户全部旧凭证
            await _cacheService.RemoveAsync(guardKey);
            await _authSessionService.KickoutAsync(user.Id, "验证码重置密码");

            return true;
        }

        /// <summary>开发/本地/测试环境是否跳过图形验证码校验（受 SecuritySettings:BypassVerificationCode 覆盖）</summary>
        private bool IsVerificationBypassed()
        {
            var bypass = _configuration.GetValue<bool?>("SecuritySettings:BypassVerificationCode");
            if (bypass.HasValue) return bypass.Value;

            return _env.IsDevelopment() || _env.IsEnvironment("Local") || _env.IsEnvironment("Test");
        }

        /// <summary>图形验证码校验（开发环境可跳过），失败即抛异常</summary>
        private async Task VerifyCaptchaAsync(string? codeKey, string? codeValue)
        {
            if (IsVerificationBypassed())
            {
                return;
            }

            var code = await _cacheService.GetAsync<string>(codeKey ?? string.Empty)
                ?? throw new ResponseException("验证码已过期，请重试");
            if (code.ToString()?.ToLower() != codeValue?.ToLower())
            {
                throw new ResponseException("验证码有误，请重试");
            }
            await _cacheService.RemoveAsync(codeKey ?? string.Empty);
        }

        /// <summary>密码校验：仅做密码比对（不触发 Identity 内置锁定计数，防止与业务动态锁定双轨打架）；失败即抛异常</summary>
        /// <remarks>
        /// 锁定统一由业务侧防爆破承担（EnsureNotLockedAsync / CountLoginFailureAsync，阈值读 SecurityPolicyConfig 动态配置）：
        /// 若此处传入 lockoutOnFailure: true，Identity 内置锁定将按 appsettings 固化阈值再锁一次，造成"两套阈值打架"。
        /// </remarks>
        private async Task VerifyPasswordAsync(ApplicationUser user, string identifier, string guardKey, string password)
        {
            var loginResult = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
            if (loginResult.Succeeded)
            {
                return;
            }

            await WriteLoginLogAsync(user.Id, identifier, LoginTypes.Password, false, "密码不正确");
            await CountLoginFailureAsync(guardKey, user);
            throw new ResponseException("用户名或密码不正确");
        }

        /// <summary>读出账户注册设置，未配置时返回 null（按"开放注册"的默认策略放行）</summary>
        private async Task<AccountRegisterConfig?> TryLoadAccountRegisterConfigAsync()
        {
            var jsonData = await _configService.QueryByTypeAsync(ConfigType.AccountRegister);
            if (jsonData == null || string.IsNullOrWhiteSpace(jsonData.JsonData))
            {
                return null;
            }

            return jsonData.JsonData.DeserializeJson<AccountRegisterConfig>();
        }

        /// <summary>校验用户名是否命中保留关键字（配置项 RegKeywords，逗号分隔）</summary>
        private static void EnsureUserNameNotReserved(string? userName, AccountRegisterConfig? config)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(config?.RegKeywords))
            {
                return;
            }

            var name = userName.Trim();
            var reserved = config.RegKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (reserved.Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ResponseException("该用户名不可注册，请更换");
            }
        }

        /// <summary>校验同一 IP 的注册间隔（配置项 RegCtrl，单位小时；0 表示不限制）</summary>
        private async Task EnsureRegisterIntervalAsync(AccountRegisterConfig? config)
        {
            var ip = GetRegisterIp(config);
            if (ip == null)
            {
                return;
            }

            var hours = config!.RegCtrl;
            var lastTime = await _cacheService.GetAsync<DateTime?>(AuthCacheKeys.RegisterByIp(ip));
            if (lastTime.HasValue && lastTime.Value.AddHours(hours) > DateTime.Now)
            {
                throw new ResponseException($"同一 IP 注册过于频繁，请 {hours} 小时后再试");
            }
        }

        /// <summary>记录本次注册 IP 与时间，用于注册间隔限制</summary>
        private async Task MarkRegisterIntervalAsync(AccountRegisterConfig? config)
        {
            var ip = GetRegisterIp(config);
            if (ip == null)
            {
                return;
            }

            await _cacheService.SetAsync(AuthCacheKeys.RegisterByIp(ip), DateTime.Now, TimeSpan.FromHours(config!.RegCtrl));
        }

        /// <summary>取当前请求 IP；未开启间隔限制或拿不到 IP 时返回 null</summary>
        private string? GetRegisterIp(AccountRegisterConfig? config)
        {
            if (config?.RegCtrl is not > 0)
            {
                return null;
            }

            var ip = _authSessionService.GetClientInfo().Ip;
            return string.IsNullOrWhiteSpace(ip) ? null : ip;
        }

        /// <summary>解析默认注册角色：优先 DB 注册配置，其次 appsettings，最后普通用户</summary>
        private async Task<ApplicationRole> ResolveRegisterRoleAsync(AccountRegisterConfig? registerConfig)
        {
            var roleName = registerConfig?.DefaultRole;
            if (string.IsNullOrWhiteSpace(roleName))
            {
                roleName = _configuration["IdentitySettings:Register:DefaultRole"];
            }
            if (string.IsNullOrWhiteSpace(roleName))
            {
                roleName = RoleNames.Member;
            }

            return await _roleManager.FindByNameAsync(roleName)
                ?? throw new ResponseException($"默认注册角色「{roleName}」不存在，请先在角色管理中创建该角色，或在系统设置中调整默认注册角色");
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
            var maxAttempts = await GetMaxFailedAttemptsAsync();
            var lockMinutes = await GetLockMinutesAsync();
            if (count >= maxAttempts)
            {
                throw new ResponseException($"失败次数过多，账户已锁定，请 {lockMinutes} 分钟后重试", ErrorCode.UserLocked);
            }
        }

        /// <summary>累加失败次数；达到阈值时抛出锁定异常（计数器过期即自动解锁）</summary>
        /// <param name="guardKey">防爆破计数缓存键</param>
        /// <param name="user">账号实体（可选）：提供时达阈值同步写 LockoutEnd 展示镜像，供用户管理列表"锁定状态"列展示</param>
        private async Task CountLoginFailureAsync(string guardKey, ApplicationUser? user = null)
        {
            var count = (await _cacheService.GetAsync<int?>(guardKey) ?? 0) + 1;
            var maxAttempts = await GetMaxFailedAttemptsAsync();
            var lockMinutes = await GetLockMinutesAsync();
            await _cacheService.SetAsync(guardKey, count, TimeSpan.FromMinutes(lockMinutes));

            if (count >= maxAttempts)
            {
                // 锁定的判定真值在缓存（计数器到期自动解锁）；
                // LockoutEnd 仅作展示镜像写入 DB，供用户列表/详情按既有字段展示"已锁定"状态。
                if (user != null)
                {
                    await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddMinutes(lockMinutes));
                }

                throw new ResponseException($"失败次数过多，账户已锁定 {lockMinutes} 分钟", ErrorCode.UserLocked);
            }
        }

        /// <summary>写登录审计日志（失败不阻断登录主流程）</summary>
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
