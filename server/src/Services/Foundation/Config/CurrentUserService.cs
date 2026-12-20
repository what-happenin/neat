using Core.Enums;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Infrastructure.Security.Context;
using DataAccess.Repositories;
using Contracts;
using Contracts.Modules.Auth;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Server.Core.Infrastructure.Localization.Abstractions;
using Services.Foundation.Security;

namespace Services.Foundation.Config
{
    /// <summary>
    /// 当前登录用户上下文服务 - 只回答三件事：当前请求是谁、拥有什么权限、凭据如何变更
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于基础层，可以引用 Config、File
    /// 2. 严禁引用 L1 业务模块（Member、Article）
    /// 3. 不在本类内承载业务规则（发卡、计息、积分等一律下沉到对应业务模块）
    /// 4. 仅需从令牌读取 ID / 用户名的场景请注入 IUserContext，需要回查数据/权限时注入本服务
    /// </remarks>
    public class CurrentUserService(Repository repository,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IUserContext userContext,
        ICacheService cacheService,
        IPasswordComplexityValidator passwordComplexityValidator,
        IAuthSessionService authSessionService,
        ITextProvider textProvider) : BaseService(repository, cacheService), ICurrentUserService
    {
        /// <summary>
        /// 超级管理员角色标识
        /// </summary>
        private const string SuperAdminRole = "SuperAdmin";

        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IUserContext _userContext = userContext;
        private readonly IPasswordComplexityValidator _passwordComplexityValidator = passwordComplexityValidator;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ITextProvider _textProvider = textProvider;

        /// <inheritdoc />
        public int GetUserId()
            => _userContext.UserId;

        /// <inheritdoc />
        public string? GetUserName() => _userContext.UserName;

        /// <inheritdoc />
        public string? GetSessionId()
            => _userContext.GetClaims().FirstOrDefault(static c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

        /// <inheritdoc />
        public async Task<ApplicationUser?> GetUserAsync()
        {
            var userId = _userContext.UserId;
            return userId == 0 ? null : await _userManager.FindByIdAsync(userId.ToString());
        }

        /// <inheritdoc />
        public async Task<bool> IsSuperAdminAsync()
        {
            foreach (var roleName in ReadRoleNames())
            {
                if (await IsSuperAdminRoleAsync(roleName))
                {
                    return true;
                }
            }
            return false;
        }

        /// <inheritdoc />
        public async Task<List<Claim>> GetRoleClaimsAsync()
        {
            var bag = NewClaimBag();
            foreach (var roleName in ReadRoleNames())
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    MergeClaims(bag, await _roleManager.GetClaimsAsync(role));
                }
            }
            return bag;
        }

        /// <inheritdoc />
        public async Task<bool> UpdatePasswordAsync(PasswordDto modelDto)
        {
            var user = await RequireCurrentUserAsync();
            await DemoAccountGuard.EnsureNotDemoAsync(_userManager, user, _textProvider);
            var (oldPassword, newPassword) = ValidatePasswordChange(modelDto);

            // 后端强校验密码复杂度（档位由动态安全策略配置 SecurityPolicyConfig 控制）
            await _passwordComplexityValidator.ValidateAsync(newPassword);

            if (!await _userManager.CheckPasswordAsync(user, oldPassword))
            {
                throw new ResponseException(_textProvider.Get("Foundation.User.OldPasswordIncorrect"));
            }

            var changeResult = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
            if (!changeResult.Succeeded)
            {
                throw new ResponseException(_textProvider.Get("Foundation.User.PasswordChangeFailed", changeResult.Errors.FirstOrDefault()?.Code));
            }

            // 改密后强制下线：作废刷新令牌并刷新安全戳，已签发的 access token 由踢出时间戳判失效
            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;
            user.ForceChangePassword = false;
            await _userManager.UpdateSecurityStampAsync(user);
            await _authSessionService.KickoutAsync(user.Id, "用户自助修改密码");

            return true;
        }

        /// <inheritdoc />
        public async Task VerifyPasswordAsync(string password)
        {
            var user = await RequireCurrentUserAsync();
            if (!await _userManager.CheckPasswordAsync(user, password))
            {
                throw new ResponseException(_textProvider.Get("Foundation.Auth.PasswordIncorrect"));
            }
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByPhoneAsync(string phone)
            => await _repository.ExistsAsync<ApplicationUser>(x => x.PhoneNumber == phone);

        /// <inheritdoc />
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            var normalized = email.ToLower();
            return await _repository.ExistsAsync<ApplicationUser>(x => x.Email != null && x.Email.ToLower() == normalized);
        }

        /// <summary>
        /// 读取当前请求令牌里的角色名（未回查角色表）
        /// </summary>
        private List<string> ReadRoleNames()
            => _userContext.GetClaims()
                .Where(static c => c.Type == ClaimTypes.Role)
                .Select(static c => c.Value)
                .ToList();

        /// <summary>
        /// 回查角色表判断该角色是否为超级管理员
        /// </summary>
        private async Task<bool> IsSuperAdminRoleAsync(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            return string.Equals(role?.Name, SuperAdminRole, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 新建声明集合，同一 Type + Value 只保留一条
        /// </summary>
        private static List<Claim> NewClaimBag() => [];

        private static void MergeClaims(List<Claim> bag, IEnumerable<Claim>? claims)
        {
            if (claims == null)
            {
                return;
            }
            foreach (var claim in claims)
            {
                if (!bag.Any(x => x.Type == claim.Type && x.Value == claim.Value))
                {
                    bag.Add(claim);
                }
            }
        }

        /// <summary>
        /// 取当前登录用户，未登录或已超时直接抛令牌过期
        /// </summary>
        private async Task<ApplicationUser> RequireCurrentUserAsync()
        {
            var userId = _userContext.UserId;
            if (userId == 0)
            {
                throw new ResponseException(_textProvider.Get("Foundation.Auth.NotLoggedIn"), ErrorCode.TokenExpired);
            }
            return await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new ResponseException(_textProvider.Get("Foundation.Auth.NotLoggedIn"), ErrorCode.TokenExpired);
        }

        /// <summary>
        /// 校验改密入参，返回已确认非空的旧密码与新密码
        /// </summary>
        private (string OldPassword, string NewPassword) ValidatePasswordChange(PasswordDto modelDto)
        {
            if (modelDto.Password == null)
            {
                throw new ResponseException(_textProvider.Get("Foundation.User.OldPasswordRequired"));
            }
            if (modelDto.NewPassword == null || modelDto.NewPassword != modelDto.ConfirmPassword)
            {
                throw new ResponseException(_textProvider.Get("Foundation.User.PasswordsMismatch"));
            }
            return (modelDto.Password, modelDto.NewPassword);
        }
    }
}
