using Contracts;
using Contracts.Modules.Auth;
using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Domain.Dtos.Config;
using Domain.Enums.System;
using Microsoft.AspNetCore.Identity;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 认证安全策略执行器。
    /// </summary>
    public class SecurityPolicyEnforcerService(
        ICacheService cacheService,
        IConfigService configService,
        UserManager<ApplicationUser> userManager,
        TimeProvider timeProvider,
        ITextProvider textProvider) : ISecurityPolicyEnforcer
    {
        private readonly ICacheService _cacheService = cacheService;
        private readonly IConfigService _configService = configService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly TimeProvider _timeProvider = timeProvider;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 生成防爆破计数键。
        /// </summary>
        /// <param name="identifier">输入标识。</param>
        /// <param name="user">命中的账号。</param>
        /// <returns>缓存键。</returns>
        public string BuildGuardKey(string identifier, ApplicationUser? user)
            => user != null ? AuthCacheKeys.LoginFailByUser(user.Id) : AuthCacheKeys.LoginFailByIdentifier(identifier);

        /// <summary>
        /// 校验是否处于锁定期。
        /// </summary>
        /// <param name="guardKey">防爆破计数键。</param>
        public async Task EnsureNotLockedAsync(string guardKey)
        {
            var count = await _cacheService.GetAsync<int?>(guardKey) ?? 0;
            var maxAttempts = await GetMaxFailedAttemptsAsync();
            var lockMinutes = await GetLockMinutesAsync();
            if (count >= maxAttempts)
            {
                throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.LockedRetryIn", lockMinutes), ErrorCode.UserLocked);
            }
        }

        /// <summary>
        /// 累加失败次数；达到阈值时抛出锁定异常。
        /// </summary>
        /// <param name="guardKey">防爆破计数键。</param>
        /// <param name="user">命中的账号。</param>
        public async Task CountLoginFailureAsync(string guardKey, ApplicationUser? user = null)
        {
            var count = (await _cacheService.GetAsync<int?>(guardKey) ?? 0) + 1;
            var maxAttempts = await GetMaxFailedAttemptsAsync();
            var lockMinutes = await GetLockMinutesAsync();
            await _cacheService.SetAsync(guardKey, count, TimeSpan.FromMinutes(lockMinutes));

            if (count < maxAttempts)
            {
                return;
            }

            if (user != null)
            {
                // 自动锁需把 LockoutEnd 落库供列表呈现「自动锁定」状态；
                // UserManager.SetLockoutEndDateAsync 在 LockoutEnabled=false 时不会写入，
                // 故先显式置位并 UpdateAsync，避免「登录被拦但列表看不出已锁」。
                user.LockoutEnabled = true;
                user.LockoutEnd = _timeProvider.GetUtcNow().AddMinutes(lockMinutes);
                await _userManager.UpdateAsync(user);
            }

            throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.LockedMinutes", lockMinutes), ErrorCode.UserLocked);
        }

        /// <summary>
        /// 校验账号状态是否允许登录。
        /// </summary>
        /// <param name="user">账号实体。</param>
        public void EnsureUserStatusValid(ApplicationUser user)
        {
            if (user.Status == UserAccountStatus.PendingVerification)
            {
                throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.PendingVerification"));
            }

            if (user.Status == UserAccountStatus.PendingReview)
            {
                throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.PendingReview"));
            }

            if (user.Status == UserAccountStatus.Disable)
            {
                throw new ResponseException(_textProvider.Get("Auth.SecurityPolicy.AccountDisabled"));
            }
        }

        /// <summary>
        /// 连续失败锁定阈值。
        /// </summary>
        /// <returns>阈值。</returns>
        private async Task<int> GetMaxFailedAttemptsAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.MaxFailedAttempts > 0 ? config.MaxFailedAttempts : 5;
        }

        /// <summary>
        /// 锁定时长（分钟）。
        /// </summary>
        /// <returns>锁定分钟数。</returns>
        private async Task<int> GetLockMinutesAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.LockMinutes > 0 ? config.LockMinutes : 15;
        }
    }
}
