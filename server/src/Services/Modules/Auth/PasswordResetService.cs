using Contracts.Modules.Auth;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 验证码重置密码服务。
    /// </summary>
    public class PasswordResetService(
        UserManager<ApplicationUser> userManager,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IPasswordComplexityValidator passwordComplexityValidator,
        IAuthSessionService authSessionService,
        ISecurityPolicyEnforcer securityPolicyEnforcer,
        ITextProvider textProvider) : IPasswordResetService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ISecurityPolicyEnforcer _securityPolicyEnforcer = securityPolicyEnforcer;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 通过手机或邮箱验证码重置密码。
        /// </summary>
        /// <param name="modelDto">重置参数。</param>
        /// <returns>是否重置成功。</returns>
        public async Task<bool> ResetAsync(PasswordResetDto modelDto)
        {
            var cacheValue = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty)
                ?? throw new ResponseException(_textProvider.Get("Auth.Captcha.ExpiredResend"));

            var (identifier, codeSecret) = ResolveResetTarget(modelDto);
            if (string.IsNullOrWhiteSpace(modelDto.NewPassword))
            {
                throw new ResponseException(_textProvider.Get("Common.PasswordRequired"));
            }

            // 重置密码按手机/邮箱定位账号：认证性质，绕过数据权限行级过滤，仅排除已删除账号
            var user = await _userManager.Users.IgnoreQueryFilters().Where(x => !x.IsDeleted).FirstOrDefaultAsync(x =>
                (modelDto.Method == 1 && x.PhoneNumber == modelDto.Phone)
                || (modelDto.Method == 2 && x.Email == modelDto.Email));

            var guardKey = _securityPolicyEnforcer.BuildGuardKey(identifier, user);
            await _securityPolicyEnforcer.EnsureNotLockedAsync(guardKey);

            if (!string.Equals(codeSecret, cacheValue, StringComparison.Ordinal))
            {
                await _securityPolicyEnforcer.CountLoginFailureAsync(guardKey, user);
                throw new ResponseException(_textProvider.Get("Auth.Captcha.InvalidResend"));
            }

            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            if (user == null)
            {
                throw new ResponseException(_textProvider.Get("Common.UserNotFound"));
            }

            await _passwordComplexityValidator.ValidateAsync(modelDto.NewPassword);

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, modelDto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description ?? "重置密码失败");
            }

            await _cacheService.RemoveAsync(guardKey);
            await _authSessionService.KickoutAsync(user.Id, "验证码重置密码");
            return true;
        }

        /// <summary>
        /// 解析取回方式对应的标识与验证码摘要。
        /// </summary>
        /// <param name="modelDto">重置参数。</param>
        /// <returns>标识与验证码摘要。</returns>
        private (string Identifier, string CodeSecret) ResolveResetTarget(PasswordResetDto modelDto)
        {
            if (modelDto.Method == 1)
            {
                if (string.IsNullOrEmpty(modelDto.Phone))
                {
                    throw new ResponseException(_textProvider.Get("Auth.PasswordReset.PhoneRequired"));
                }

                return (modelDto.Phone, _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue));
            }

            if (modelDto.Method == 2)
            {
                if (string.IsNullOrEmpty(modelDto.Email))
                {
                    throw new ResponseException(_textProvider.Get("Auth.PasswordReset.EmailRequired"));
                }

                return (modelDto.Email, _md5HashingService.Hash32(modelDto.Email + modelDto.CodeValue));
            }

            throw new ResponseException(_textProvider.Get("Auth.PasswordReset.MethodRequired"));
        }
    }
}
