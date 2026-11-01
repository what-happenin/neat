using Core.Enums;
using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Security.Crypto;
using Core.Constants;
using DataAccess.Repositories;
using Contracts.Modules.Auth;
using Contracts.Foundation.Config;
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
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Services.Foundation.Security
{
    /// <summary>
    /// JWT服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责 Token 生成与验证
    /// 2. 严禁引用 L1 业务模块
    /// 3. 归属 Auth 模块：令牌签发与撤销属动态认证能力
    /// </remarks>
    public class JwtTokenService(Repository repository,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager,
        ICacheService cacheService,
        IAuthSessionService authSessionService,
        OpenApiSecretProtector openApiSecretProtector,
        ITextProvider textProvider,
        IConfigService configService) : BaseService(repository, cacheService), ITokenService
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly OpenApiSecretProtector _openApiSecretProtector = openApiSecretProtector;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly IConfigService _configService = configService;

        /// <summary>
        /// 刷新Token
        /// </summary>
        public async Task<Tokens> GetRefreshTokenAsync(string? refreshToken)
        {
            // 刷新令牌是匿名接口：按 RefreshToken 定位账号属认证性质，必须绕过数据权限行级过滤
            //（否则由他人创建、但刷新令牌恰为本账号持有的场景会被 Self/Org 过滤拦掉）。
            // 走 tracking 查询以避免与 CreateTokenAsync 内 LoadUserForTokenAsync 的跟踪实例冲突。
            var user = await _repository.Query<ApplicationUser>().IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.RefreshToken == refreshToken)
                ?? throw new ResponseException(_textProvider.Get("Foundation.Auth.TokenInvalid"), ErrorCode.TokenExpired, StatusCodes.Status401Unauthorized);

            if (user.RefreshTokenExpiredTime == null || DateTime.Now > user.RefreshTokenExpiredTime.Value)
            {
                throw new ResponseException(_textProvider.Get("Foundation.Auth.TokenExpired"), ErrorCode.TokenExpired, StatusCodes.Status401Unauthorized);
            }

            return await CreateTokenAsync(user.Id);
        }

        /// <summary>
        /// 撤销用户的RefreshToken
        /// </summary>
        public async Task RevokeRefreshTokenAsync(int userId)
        {
            var user = await _repository.QueryAsync<ApplicationUser>(x => x.Id == userId);
            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiredTime = null;
                await SaveAsync();
            }
        }

        /// <summary>
        /// 为开放平台客户端应用签发访问令牌（client credential 模式）
        /// </summary>
        /// <remarks>
        /// 校验 AppKey/AppSecret 有效后，签发含 client_id/app_id/scope 声明的访问令牌；
        /// 凭据不合法时返回 null，由上层决定返回 401 或自定义错误。
        /// </remarks>
        public async Task<TokenResponseDto?> CreateClientTokenAsync(string clientId, string clientSecret)
        {
            var client = await _repository.Query<OpenApiClient>(asNoTracking: true)
                .FirstOrDefaultAsync(x => x.AppKey == clientId && x.IsActive);
            if (client == null)
            {
                return null;
            }

            // AppSecret 加密存储，校验前先解密；历史明文/解密失败按凭据无效处理（管理员重置密钥即可）
            string? storedSecret;
            try
            {
                storedSecret = _openApiSecretProtector.Decrypt(client.AppSecret);
            }
            catch (InvalidOperationException)
            {
                storedSecret = null;
            }

            if (storedSecret == null
                || string.IsNullOrEmpty(clientSecret)
                || !storedSecret.Equals(clientSecret, StringComparison.Ordinal))
            {
                return null;
            }

            var expiresMinutes = GetTokenExpiredMinutes();

            var claims = new List<Claim>
            {
                new Claim("client_id", client.AppKey),
                new Claim("app_id", client.Id.ToString())
            };

            if (!string.IsNullOrWhiteSpace(client.Permissions))
            {
                claims.Add(new Claim("scope", client.Permissions));
            }

            var jwtToken = BuildJwtToken(claims);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = (int)(expiresMinutes * 60),
                Scope = client.Permissions,
                AppId = client.Id
            };
        }

        /// <summary>
        /// 为指定用户签发访问令牌 + 刷新令牌，并更新该用户的登录信息
        /// </summary>
        /// <remarks>登录/刷新令牌/三方换令牌等认证流程最终都汇聚到此方法完成签发。</remarks>
        public async Task<Tokens> CreateTokenAsync(int userId)
        {
            var user = await LoadUserForTokenAsync(userId);
            var claims = await BuildClaimsAsync(user);
            var jwtToken = BuildJwtToken(claims);

            string accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            string refreshToken = GenerateToken();

            var expiredTime = await UpdateUserLoginInfoAsync(user, refreshToken);
            await RegisterSessionAsync(user, claims, expiredTime);

            // D-4：是否强制改密 = 实体标记 × 账号设置全局开关（安全策略配置，可后台调整）
            var enableForce = (await _configService.GetAsync<Domain.Dtos.Config.SecurityPolicyConfig>()).EnableForcePasswordChange;
            return new Tokens(accessToken, refreshToken)
            {
                ForceChangePassword = enableForce && user.ForceChangePassword
            };
        }

        /// <summary>
        /// 按用户 ID 加载用户实体，不存在则抛异常（认证链路：绕过数据权限行级过滤）
        /// </summary>
        private async Task<ApplicationUser> LoadUserForTokenAsync(int userId)
        {
            // 登录成功/刷新令牌后签发令牌的场景等价"认证定位"，不能套用业务行级过滤；
            // 否则匿名登录（CurrentUserId=0）时 Self 过滤会把 CreateId>0 的新建账号拦下，导致"登录成功却签发失败"。
            // 注意必须走 tracking 查询：随后 UpdateUserLoginInfoAsync 会 UpdateAsync 该实体，
            // 若用 AsNoTracking 则与 ChangeTracker 中已跟踪的同一实体冲突（EF Core IdentityMap 冲突）。
            return await _repository.Query<ApplicationUser>().IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId)
                ?? throw new ResponseException(_textProvider.Get("Foundation.Auth.UserNotFound"));
        }

        /// <summary>
        /// 组装签发令牌所需的声明：用户标识 + JWT 时间戳（含 iat/jti）+ 角色名
        /// </summary>
        /// <remarks>令牌瘦身：权限码不再写入 JWT，改由 <c>IPermissionService</c> 在鉴权时按用户读取；
        /// iat/jti 用于支撑"全局踢出时间戳"与"会话级踢出"。</remarks>
        private async Task<IList<Claim>> BuildClaimsAsync(ApplicationUser user)
        {
            var issuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            List<Claim> claims =
            [
                new Claim(JwtRegisteredClaimNames.Nbf, $"{issuedAt}"),
                new Claim(JwtRegisteredClaimNames.Iat, $"{issuedAt}"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new Claim(JwtRegisteredClaimNames.Exp,
                    $"{DateTimeOffset.UtcNow.AddMinutes(GetTokenExpiredMinutes()).ToUnixTimeSeconds()}"),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
            ];

            var roleNames = await _userManager.GetRolesAsync(user);
            foreach (var roleName in roleNames)
            {
                claims.Add(new Claim(ClaimTypes.Role, roleName));
            }
            return claims;
        }

        /// <summary>
        /// 登记在线会话（用于"在线设备列表"与"踢出指定设备"）
        /// </summary>
        private async Task RegisterSessionAsync(ApplicationUser user, IList<Claim> claims, DateTime expiredTime)
        {
            var sessionId = claims.FirstOrDefault(static c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return;
            }

            var client = _authSessionService.GetClientInfo();
            await _authSessionService.RegisterSessionAsync(new AuthSessionDto
            {
                SessionId = sessionId,
                UserId = user.Id,
                UserName = user.UserName,
                RealName = user.RealName,
                Ip = client.Ip,
                UserAgent = client.UserAgent,
                LoginTime = DateTime.Now,
                ExpiredTime = expiredTime
            }, expiredTime);
        }

        /// <summary>
        /// 按配置的密钥/签发方/受众构建 JWT 安全令牌对象
        /// </summary>
        private JwtSecurityToken BuildJwtToken(IList<Claim> claims)
        {
            var secret = _configuration[AuthKeys.AuthenticationSecretKey]
                ?? throw new InvalidOperationException("JWT Secret 未配置");
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            return new JwtSecurityToken(
                issuer: _configuration[AuthKeys.AuthenticationIssuerKey],
                audience: _configuration[AuthKeys.AuthenticationAudienceKey],
                expires: DateTime.UtcNow.AddMinutes(GetTokenExpiredMinutes()),
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                claims: claims
            );
        }

        /// <summary>
        /// 持久化刷新令牌、记录登录次数与最近登录 IP/时间，返回刷新令牌过期时间
        /// </summary>
        private async Task<DateTime> UpdateUserLoginInfoAsync(ApplicationUser user, string refreshToken)
        {
            // 业务落库时间沿用服务器本地时间，避免手写东八区偏移导致容器/跨时区部署出现双重换算。
            var now = DateTime.Now;

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiredTime = now.AddDays(GetRefreshTokenExpiredDays());
            user.LoginCount++;

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                user.LastLoginIp = httpContext.Connection.RemoteIpAddress?.ToString();
                user.LastUserAgent = httpContext.Request.Headers.UserAgent.ToString();
            }

            user.LastLoginTime = now;
            await _repository.UpdateAsync(user, autoSave: false);

            var result = await SaveAsync();
            if (!result)
            {
                throw new ResponseException(_textProvider.Get("Foundation.Auth.TokenCreationFailed"));
            }

            return user.RefreshTokenExpiredTime.Value;
        }

        /// <summary>
        /// 读取访问令牌有效期（分钟），取自配置 AuthenticationExpiredKey
        /// </summary>
        private double GetTokenExpiredMinutes()
        {
            return Convert.ToDouble(_configuration[AuthKeys.AuthenticationExpiredKey]);
        }

        /// <summary>
        /// 读取刷新令牌有效期（天），取自配置 RefreshTokenExpiredKey
        /// </summary>
        private double GetRefreshTokenExpiredDays()
        {
            return Convert.ToDouble(_configuration[AuthKeys.RefreshTokenExpiredKey]);
        }

        /// <summary>
        /// 使用密码学安全随机数生成器生成 base64 串（用于刷新令牌）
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
