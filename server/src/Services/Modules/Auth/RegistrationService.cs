using Contracts;
using Contracts.Foundation.Security;
using Contracts.Modules.Auth;
using Core.Constants;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Serialization;
using Domain.Dtos.Config;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 公开注册流程服务。
    /// </summary>
    public class RegistrationService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IConfigService configService,
        IIdentityUserService identityUserService,
        ICacheService cacheService,
        IAuthSessionService authSessionService,
        ITokenService tokenService,
        ITextProvider textProvider) : IRegistrationService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IConfigService _configService = configService;
        private readonly IIdentityUserService _identityUserService = identityUserService;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ITokenService _tokenService = tokenService;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 公开注册。
        /// </summary>
        /// <param name="dto">注册参数。</param>
        /// <returns>注册结果。</returns>
        public async Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto dto)
        {
            var registerConfig = await TryLoadAccountRegisterConfigAsync();

            if (registerConfig?.RegStatus == 1)
            {
                throw new ResponseException(_textProvider.Get("Auth.Registration.Disabled"));
            }

            EnsureUserNameNotReserved(dto.UserName, registerConfig);

            // 用户名唯一性检查：注册是匿名/轻身份场景，需绕过数据权限行级过滤，仅排除已删除账号
            if (await _userManager.Users.IgnoreQueryFilters().Where(x => !x.IsDeleted)
                .AnyAsync(x => x.UserName == dto.UserName))
            {
                throw new ResponseException(_textProvider.Get("Auth.Registration.UserNameExists"));
            }

            await EnsureRegisterIntervalAsync(registerConfig);

            var role = await ResolveRegisterRoleAsync(registerConfig);
            // 公开注册尊重用户自选密码（useSubmittedPassword=true），复杂度由 AddAsync 按动态安全策略档位校验
            var created = await _identityUserService.AddAsync(new IdentityUsersEditDto
            {
                UserName = dto.UserName,
                Password = dto.Password,
                RoleId = role.Id,
                Status = registerConfig?.RegVerify == 1 ? UserAccountStatus.PendingReview : UserAccountStatus.Normal
            }, useSubmittedPassword: true);

            await MarkRegisterIntervalAsync(registerConfig);

            // 注册审核开启时账号为待审核，不能登录；关闭时注册即登录（令牌必须由后端签发：
            // 登录接口要图形验证码，前端无法代填，也就无法"注册后自动调登录"）
            var pendingReview = registerConfig?.RegVerify == 1;
            var result = new UserRegisterResultDto
            {
                Id = created.Id,
                UserName = created.UserName,
                PendingReview = pendingReview
            };

            if (!pendingReview)
            {
                result.Tokens = await _tokenService.CreateTokenAsync(created.Id);
            }

            return result;
        }

        /// <summary>
        /// 读取账户注册设置。
        /// </summary>
        /// <returns>注册配置。</returns>
        private async Task<AccountRegisterConfig?> TryLoadAccountRegisterConfigAsync()
        {
            var jsonData = await _configService.QueryByTypeAsync(ConfigType.AccountRegister);
            if (jsonData == null || string.IsNullOrWhiteSpace(jsonData.JsonData))
            {
                return null;
            }

            return jsonData.JsonData.DeserializeJson<AccountRegisterConfig>();
        }

        /// <summary>
        /// 校验用户名是否命中保留关键字。
        /// </summary>
        /// <param name="userName">用户名。</param>
        /// <param name="config">注册配置。</param>
        private void EnsureUserNameNotReserved(string? userName, AccountRegisterConfig? config)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(config?.RegKeywords))
            {
                return;
            }

            var name = userName.Trim();
            var reserved = config.RegKeywords.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (reserved.Any(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ResponseException(_textProvider.Get("Auth.Registration.UserNameReserved"));
            }
        }

        /// <summary>
        /// 校验同一 IP 的注册间隔。
        /// </summary>
        /// <param name="config">注册配置。</param>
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
                throw new ResponseException(_textProvider.Get("Auth.Registration.TooManyAttempts", hours));
            }
        }

        /// <summary>
        /// 记录本次注册 IP 与时间。
        /// </summary>
        /// <param name="config">注册配置。</param>
        private async Task MarkRegisterIntervalAsync(AccountRegisterConfig? config)
        {
            var ip = GetRegisterIp(config);
            if (ip == null)
            {
                return;
            }

            await _cacheService.SetAsync(AuthCacheKeys.RegisterByIp(ip), DateTime.Now, TimeSpan.FromHours(config!.RegCtrl));
        }

        /// <summary>
        /// 获取当前请求注册 IP。
        /// </summary>
        /// <param name="config">注册配置。</param>
        /// <returns>IP 地址。</returns>
        private string? GetRegisterIp(AccountRegisterConfig? config)
        {
            if (config?.RegCtrl is not > 0)
            {
                return null;
            }

            var ip = _authSessionService.GetClientInfo().Ip;
            return string.IsNullOrWhiteSpace(ip) ? null : ip;
        }

        /// <summary>
        /// 解析默认注册角色。
        /// </summary>
        /// <param name="registerConfig">注册配置。</param>
        /// <returns>角色实体。</returns>
        private async Task<ApplicationRole> ResolveRegisterRoleAsync(AccountRegisterConfig? registerConfig)
        {
            var roleName = registerConfig?.DefaultRole;
            if (string.IsNullOrWhiteSpace(roleName))
            {
                // 动态配置未设默认角色时回退内置 Member（原 appsettings IdentitySettings:Register:DefaultRole 回退已移除，统一走数据库配置）
                roleName = RoleNames.Member;
            }

            return await _roleManager.FindByNameAsync(roleName)
                ?? throw new ResponseException(_textProvider.Get("Auth.Registration.DefaultRoleMissing", roleName));
        }
    }
}
