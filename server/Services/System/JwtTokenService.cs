using Core.Enums;
using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Hash;
using Core.Constants;
using DataAccess.Database;
using Contracts;
using Domain.Entities;
using Domain.Entities.System;
using Domain.Dtos;
using Domain.Enums.System;
using Domain.Dtos.OpenApi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Services;

namespace Services.System
{
    /// <summary>
    /// JWT服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责 Token 生成与验证
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class JwtTokenService(IDbContextFactory contentFactory,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager,
        ICacheService cacheService,
        IMd5HashingService md5HashingService) : BaseService(contentFactory, cacheService), ITokenService
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly IMd5HashingService _md5HashingService = md5HashingService;

        /// <summary>
        /// 用户名密码登录
        /// </summary>
        public async Task<Tokens> LoginAsync(LoginDto loginDto, WriteRoRead writeAndRead = WriteRoRead.Write)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //检查验证码
            var code = await _cacheService.GetAsync<string>(loginDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重试");
            if (code.ToString()?.ToLower() != loginDto.CodeValue?.ToLower())
            {
                throw new ResponseException("验证码有误，请重试");
            }
            //验证完毕，删除验证码
            await _cacheService.RemoveAsync(loginDto.CodeKey ?? string.Empty);

            var user = await FindUserForPasswordLoginAsync(loginDto);

            EnsureUserStatusValid(user);

            //验证用户名密码
            var loginResult = await _signInManager.PasswordSignInAsync(user.UserName, loginDto.Password, false, true);
            if (!loginResult.Succeeded)
            {
                if (loginResult.IsLockedOut)
                {
                    // bugfix:重新查询最新的 LockoutEnd（因为 user 是无跟踪的旧对象）
                    var lockoutEnd = await _context.Set<ApplicationUser>()
                        .Where(u => u.Id == user.Id)
                        .Select(u => u.LockoutEnd)
                        .FirstOrDefaultAsync();
                    
                    var time = lockoutEnd?.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                    throw new ResponseException($"账户已锁定，请于 {time} 后重试", ErrorCode.UserLocked, 423);
                }
                throw new ResponseException("用户名或密码不正确");
            }
            //生成Token
            return await CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 手机验证码登录
        /// </summary>
        public async Task<Tokens> PhoneAsync(LoginPhoneDto modelDto, WriteRoRead writeAndRead = WriteRoRead.Write)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //检查验证码
            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty) ?? throw new ResponseException("验证码已过期，请重试");
            var cacheValue = cacheObj.ToString();
            var codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            if (codeSecret != cacheValue)
            {
                throw new ResponseException("验证码有误，请重新获取");
            }
            //验证完毕，删除验证码
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            var user = await FindUserByPhoneAsync(modelDto.Phone!);

            EnsureUserStatusValid(user);

            //生成Token
            return await CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 第三方授权登录
        /// </summary>
        public async Task<Tokens> OAuthAsync(int userId, WriteRoRead writeAndRead = WriteRoRead.Write)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            var user = await FindUserByIdAsync(userId);

            EnsureUserStatusValid(user);

            //生成Token
            return await CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 重设密码
        /// </summary>
        public async Task<bool> ResetAsync(PasswordResetDto modelDto, WriteRoRead writeAndRead = WriteRoRead.Write)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //检查验证码是否正确
            var cacheObj = await _cacheService.GetAsync<string>(modelDto.CodeKey ?? string.Empty);
            if (cacheObj == null)
            {
                throw new ResponseException("验证码已过期，请重新获取");
            }
            var cacheValue = cacheObj.ToString();
            var codeSecret = string.Empty;
            if (modelDto.Method == 1)
            {
                if (!modelDto.Phone.IsNotNullOrEmpty())
                {
                    throw new ResponseException("请填写手机号码");
                }
                codeSecret = _md5HashingService.Hash32(modelDto.Phone + modelDto.CodeValue);
            }
            else if (modelDto.Method == 2)
            {
                if (!modelDto.Email.IsNotNullOrEmpty())
                {
                    throw new ResponseException("请填写邮箱地址");
                }
                codeSecret = _md5HashingService.Hash32(modelDto.Email + modelDto.CodeValue);
            }
            else
            {
                throw new ResponseException("请选择取回方式");
            }
            if (string.IsNullOrWhiteSpace(modelDto.NewPassword))
            {
                throw new ResponseException("新密码不能为空");
            }
            //验证完毕，删除验证码
            await _cacheService.RemoveAsync(modelDto.CodeKey ?? string.Empty);

            //查找用户
            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => (modelDto.Method == 1 && x.PhoneNumber == modelDto.Phone) || (modelDto.Method == 2 && x.Email == modelDto.Email));
            if (user == null)
            {
                throw new ResponseException("用户不存在或已删除");
            }
            //生成token，用于重置密码
            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            //重置密码
            var result = await _userManager.ResetPasswordAsync(user, token, modelDto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description);
            }
            return true;
        }

        /// <summary>
        /// 刷新Token
        /// </summary>
        public async Task<Tokens> GetRefreshTokenAsync(string? refreshToken, WriteRoRead writeAndRead = WriteRoRead.Write)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //查找用户
            var user = await _context.Set<ApplicationUser>()
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken)
                ?? throw new ResponseException("认证失效，请重新登录", ErrorCode.TokenExpired, StatusCodes.Status401Unauthorized);

            //检查过期
            // 使用 RefreshTokenExpiredTime 判断
            if (user.RefreshTokenExpiredTime == null || DateTime.Now > user.RefreshTokenExpiredTime.Value)
            {
                throw new ResponseException("认证过期，请重新登录", ErrorCode.TokenExpired, StatusCodes.Status401Unauthorized);
            }

            Tokens tokens = await CreateTokenAsync(user.Id);

            return tokens;
        }

        /// <summary>
        /// 撤销用户的RefreshToken
        /// </summary>
        public async Task RevokeRefreshTokenAsync(int userId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var user = await _context.Set<ApplicationUser>().FirstOrDefaultAsync(x => x.Id == userId);
            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
                await SaveAsync();
            }
        }

        public async Task<TokenResponseDto?> CreateClientTokenAsync(string clientId, string clientSecret, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var app = await _context.Set<SysApp>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.AppKey == clientId && x.IsActive);
            if (app == null || app.AppSecret != clientSecret)
            {
                return null;
            }

            var expiresMinutes = GetTokenExpiredMinutes();

            var claims = new List<Claim>
            {
                new Claim("client_id", app.AppKey),
                new Claim("app_id", app.Id.ToString())
            };

            if (!string.IsNullOrWhiteSpace(app.Permissions))
            {
                claims.Add(new Claim("scope", app.Permissions));
            }

            var jwtToken = BuildJwtToken(claims);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = (int)(expiresMinutes * 60),
                Scope = app.Permissions,
                AppId = app.Id
            };
        }

        private async Task<Tokens> CreateTokenAsync(int userId)
        {
            if (_context == null)
            {
                throw new ResponseException("请先连接数据库");
            }

            var user = await LoadUserForTokenAsync(userId);
            var claims = await BuildClaimsAsync(user);
            var jwtToken = BuildJwtToken(claims);

            //生成Token
            string accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            string refreshToken = GenerateToken();

            await UpdateUserLoginInfoAsync(user, refreshToken);

            //返回Token
            return new Tokens(accessToken, refreshToken)
            {
                ForceChangePassword = _configuration.GetValue("IdentitySettings:EnableForcePasswordChange", true) && user.ForceChangePassword
            };
        }

        /// <summary>
        /// 登录场景下查找用户（用户名 / 邮箱 / 手机号）
        /// </summary>
        private async Task<ApplicationUser> FindUserForPasswordLoginAsync(LoginDto loginDto)
        {
            return await _context.Set<ApplicationUser>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserName == loginDto.UserName
                                          || x.Email == loginDto.UserName
                                          || x.PhoneNumber == loginDto.UserName)
                ?? throw new ResponseException("用户不存在或已删除");
        }

        /// <summary>
        /// 根据手机号查找用户（用于手机验证码登录）
        /// </summary>
        private async Task<ApplicationUser> FindUserByPhoneAsync(string phone)
        {
            return await _context.Set<ApplicationUser>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.PhoneNumber == phone)
                ?? throw new ResponseException("用户不存在或已删除");
        }

        /// <summary>
        /// 根据用户ID查找用户（用于第三方登录）
        /// </summary>
        private async Task<ApplicationUser> FindUserByIdAsync(int userId)
        {
            return await _context.Set<ApplicationUser>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new ResponseException("用户不存在或已删除");
        }

        /// <summary>
        /// 校验用户账户状态是否允许登录
        /// </summary>
        private static void EnsureUserStatusValid(ApplicationUser user)
        {
            if (user.Status == UserAccountStatus.PendingVerification)
            {
                throw new ResponseException("账户未验证，请验证通过后登录");
            }

            if (user.Status == UserAccountStatus.PendingReview)
            {
                throw new ResponseException("账户待审核，请等待审核后登录");
            }

            if (user.Status == UserAccountStatus.Disable)
            {
                throw new ResponseException("账户异常，请联系管理员");
            }
        }

        /// <summary>
        /// 加载生成Token所需的用户信息
        /// </summary>
        private async Task<ApplicationUser> LoadUserForTokenAsync(int userId)
        {
            return await _context.Set<ApplicationUser>()
                .Include(x => x.Member)
                .Include(x => x.Manager)
                .FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new ResponseException("用户不存在或已删除");
        }

        /// <summary>
        /// 构建JWT所需的声明集合
        /// </summary>
        private async Task<IList<Claim>> BuildClaimsAsync(ApplicationUser user)
        {
            List<Claim> claims =
            [
                new Claim(JwtRegisteredClaimNames.Nbf,
                    $"{new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds()}"),
                new Claim(JwtRegisteredClaimNames.Exp,
                    $"{new DateTimeOffset(DateTime.Now.AddMinutes(GetTokenExpiredMinutes())).ToUnixTimeSeconds()}"),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
            ];

            var roleNames = await _userManager.GetRolesAsync(user);
            foreach (var roleName in roleNames)
            {
                var roleClaim = new Claim(ClaimTypes.Role, roleName);
                claims.Add(roleClaim);

                // Add Role Permissions to Claims
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    var roleClaims = await _roleManager.GetClaimsAsync(role);
                    foreach (var rc in roleClaims)
                    {
                        // Avoid duplicates if multiple roles have same permission
                        if (!claims.Any(c => c.Type == rc.Type && c.Value == rc.Value))
                        {
                            claims.Add(rc);
                        }
                    }
                }
            }

            return claims;
        }

        /// <summary>
        /// 构建JWT访问令牌
        /// </summary>
        private JwtSecurityToken BuildJwtToken(IList<Claim> claims)
        {
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration[AuthKeys.AuthenticationSecretKey] ?? string.Empty));

            return new JwtSecurityToken(
                issuer: _configuration[AuthKeys.AuthenticationIssuerKey],
                audience: _configuration[AuthKeys.AuthenticationAudienceKey],
                expires: DateTime.Now.AddMinutes(GetTokenExpiredMinutes()),
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                claims: claims
            );
        }

        /// <summary>
        /// 更新用户登录信息并持久化刷新令牌
        /// </summary>
        private async Task UpdateUserLoginInfoAsync(ApplicationUser user, string refreshToken)
        {
            // 统一使用中国时间（UTC+8）确保数据库记录一致，避免服务器时区差异
            var now = DateTime.UtcNow.AddHours(8);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiredTime = now.AddDays(GetRefreshTokenExpiredDays());
            user.LoginCount++;

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                user.LastLoginIp = httpContext.Connection.RemoteIpAddress?.ToString();
            }

            user.LastLoginTime = now;
            _context.Set<ApplicationUser>().Update(user);

            var result = await SaveAsync();
            if (!result)
            {
                throw new ResponseException("获取Token时发生错误");
            }
        }

        /// <summary>
        /// 获取配置中的过期时间（分钟）
        /// </summary>
        private double GetTokenExpiredMinutes()
        {
            return Convert.ToDouble(_configuration[AuthKeys.AuthenticationExpiredKey]);
        }

        /// <summary>
        /// 获取配置中的RefreshToken过期时间（天）
        /// </summary>
        private double GetRefreshTokenExpiredDays()
        {
            return Convert.ToDouble(_configuration[AuthKeys.RefreshTokenExpiredKey]);
        }

        /// <summary>
        /// 生成RefreshToken
        /// </summary>
        private static string GenerateToken(int size = 32)
        {
            var randomNumber = new byte[size];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
