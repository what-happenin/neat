using Core.Enums;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Services.Modules.System
{
    /// <summary>
    /// Identity 用户上下文服务 - 只回答三件事：当前请求是谁、拥有什么权限、凭据如何变更
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于基础层，可以引用 Config、File
    /// 2. 严禁引用 L1 业务模块（Member、Article）
    /// 3. 不在本类内承载业务规则（发卡、计息、积分等一律下沉到对应业务模块）
    /// </remarks>
    public class UserService(AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IHttpContextAccessor httpContextAccessor,
        ICacheService cacheService) : BaseService(context, cacheService), IUserService
    {
        /// <summary>超级管理员角色标识</summary>
        private const string SuperAdminRole = "SuperAdmin";

        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

        /// <inheritdoc />
        public int GetUserId()
            => int.TryParse(ReadClaim(ClaimTypes.NameIdentifier), out var userId) ? userId : 0;

        /// <inheritdoc />
        public string? GetUserName() => ReadClaim(ClaimTypes.Name);

        /// <inheritdoc />
        public async Task<ApplicationUser?> GetUserAsync()
        {
            var userId = ReadClaim(ClaimTypes.NameIdentifier);
            return userId == null ? null : await _userManager.FindByIdAsync(userId);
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
        [Obsolete("请改用管理端角色权限查询，本方法仅作兼容保留")]
        public async Task<List<Claim>> GetRoleClaimsAsync(int roleId)
        {
            var bag = NewClaimBag();
            var role = await _roleManager.FindByIdAsync(roleId.ToString());
            if (role != null)
            {
                MergeClaims(bag, await _roleManager.GetClaimsAsync(role));
            }
            return bag;
        }

        /// <inheritdoc />
        public async Task<bool> UpdatePasswordAsync(PasswordDto modelDto)
        {
            var user = await RequireCurrentUserAsync();
            var (oldPassword, newPassword) = ValidatePasswordChange(modelDto);

            if (!await _userManager.CheckPasswordAsync(user, oldPassword))
            {
                throw new ResponseException("旧密码不正确，请重试");
            }

            var changeResult = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
            if (!changeResult.Succeeded)
            {
                throw new ResponseException($"错误代码：{changeResult.Errors.FirstOrDefault()?.Code}");
            }

            // 改密后强制下线：作废刷新令牌并刷新安全戳，旧令牌立即失效
            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;
            user.ForceChangePassword = false;
            await _userManager.UpdateSecurityStampAsync(user);
            return true;
        }

        /// <summary>读取当前请求携带的声明值</summary>
        private string? ReadClaim(string claimType)
            => _httpContextAccessor.HttpContext?.User?.FindFirst(claimType)?.Value;

        /// <summary>读取当前请求令牌里的角色名（未回查角色表）</summary>
        private List<string> ReadRoleNames()
            => _httpContextAccessor.HttpContext?.User?.Claims
                .Where(static c => c.Type == ClaimTypes.Role)
                .Select(static c => c.Value)
                .ToList() ?? [];

        /// <summary>回查角色表判断该角色是否为超级管理员</summary>
        private async Task<bool> IsSuperAdminRoleAsync(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            return string.Equals(role?.Name, SuperAdminRole, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>新建声明集合，同一 Type + Value 只保留一条</summary>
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

        /// <summary>取当前登录用户，未登录或已超时直接抛令牌过期</summary>
        private async Task<ApplicationUser> RequireCurrentUserAsync()
        {
            var userId = ReadClaim(ClaimTypes.NameIdentifier)
                ?? throw new ResponseException("尚未登录或已超时，请登录后操作", ErrorCode.TokenExpired);
            return await _userManager.FindByIdAsync(userId)
                ?? throw new ResponseException("尚未登录或已超时，请登录后操作", ErrorCode.TokenExpired);
        }

        /// <summary>校验改密入参，返回已确认非空的旧密码与新密码</summary>
        private static (string OldPassword, string NewPassword) ValidatePasswordChange(PasswordDto modelDto)
        {
            if (modelDto.Password == null)
            {
                throw new ResponseException("请输入旧密码");
            }
            if (modelDto.NewPassword == null || modelDto.NewPassword != modelDto.ConfirmPassword)
            {
                throw new ResponseException("两次输入的密码不一致，请重试");
            }
            return (modelDto.Password, modelDto.NewPassword);
        }
    }
}
