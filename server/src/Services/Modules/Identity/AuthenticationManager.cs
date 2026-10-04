using Core.Enums;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Domain.Dtos.OpenApi;
using Domain.Enums.System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Contracts.Identity;
using Contracts;
using Domain.Entities.Identity;

namespace Services.Modules.Identity
{
    public class AuthenticationManager(
        ITokenService tokenService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICacheService cacheService,
        IMd5HashingService md5HashingService,
        IConfiguration configuration,
        IWebHostEnvironment env) : BaseService(null, cacheService), IAuthenticationManager
    {
        private readonly ITokenService _tokenService = tokenService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;
        private readonly IConfiguration _configuration = configuration;
        private readonly IWebHostEnvironment _env = env;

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

            var user = await FindUserForPasswordLoginAsync(loginDto);
            EnsureUserStatusValid(user);

            var loginResult = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password ?? string.Empty, true);
            if (!loginResult.Succeeded)
            {
                if (loginResult.IsLockedOut)
                {
                    var time = user.LockoutEnd?.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                    throw new ResponseException($"账户已锁定，请于 {time} 后重试", ErrorCode.UserLocked);
                }
                throw new ResponseException("用户名或密码不正确");
            }
            return await _tokenService.CreateTokenAsync(user.Id);
        }

        public async Task<Tokens> PhoneAsync(LoginPhoneDto modelDto)
        {
            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重试");
            var cacheValue = cacheObj.ToString();
            var codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            if (codeSecret != cacheValue)
            {
                throw new ResponseException("验证码有误，请重新获取");
            }
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == modelDto.Phone)
                ?? throw new ResponseException("用户不存在或已删除");
            EnsureUserStatusValid(user);

            return await _tokenService.CreateTokenAsync(user.Id);
        }

        public async Task<Tokens> OAuthAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new ResponseException("用户不存在或已删除");
            EnsureUserStatusValid(user);
            return await _tokenService.CreateTokenAsync(user.Id);
        }

        public async Task<bool> ResetAsync(PasswordResetDto modelDto)
        {
            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重新获取");
            var cacheValue = cacheObj.ToString();
            string codeSecret;
            if (modelDto.Method == 1)
            {
                if (string.IsNullOrEmpty(modelDto.Phone)) throw new ResponseException("请填写手机号码");
                codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            }
            else if (modelDto.Method == 2)
            {
                if (string.IsNullOrEmpty(modelDto.Email)) throw new ResponseException("请填写邮箱地址");
                codeSecret = _md5HashingService.Hash32(modelDto.Email + modelDto.CodeValue);
            }
            else
            {
                throw new ResponseException("请选择取回方式");
            }

            if (string.IsNullOrWhiteSpace(modelDto.NewPassword)) throw new ResponseException("新密码不能为空");
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => (modelDto.Method == 1 && x.PhoneNumber == modelDto.Phone) || (modelDto.Method == 2 && x.Email == modelDto.Email));
            if (user == null) throw new ResponseException("用户不存在或已删除");

            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, modelDto.NewPassword);
            if (!result.Succeeded) throw new ResponseException(result.Errors.FirstOrDefault()?.Description);

            return true;
        }

        private bool IsVerificationBypassed()
        {
            var bypass = _configuration.GetValue<bool?>("SecuritySettings:BypassVerificationCode");
            if (bypass.HasValue) return bypass.Value;

            return _env.IsDevelopment() || _env.IsEnvironment("Local") || _env.IsEnvironment("Test");
        }

        private async Task<ApplicationUser> FindUserForPasswordLoginAsync(LoginDto loginDto)
        {
            return await _userManager.Users
                .FirstOrDefaultAsync(x => x.UserName == loginDto.UserName || x.Email == loginDto.UserName || x.PhoneNumber == loginDto.UserName)
                ?? throw new ResponseException("用户不存在或已删除");
        }

        private static void EnsureUserStatusValid(ApplicationUser user)
        {
            if (user.Status == UserAccountStatus.PendingVerification) throw new ResponseException("账户未验证，请验证通过后登录");
            if (user.Status == UserAccountStatus.PendingReview) throw new ResponseException("账户待审核，请等待审核后登录");
            if (user.Status == UserAccountStatus.Disable) throw new ResponseException("账户异常，请联系管理员");
        }
    }
}
