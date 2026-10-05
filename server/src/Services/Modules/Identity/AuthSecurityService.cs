using Core.Constants;
using Core.Infrastructure.Cache;
using Contracts.Identity;
using DataAccess.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 认证安全服务实现：全局踢出时间戳 + 在线会话 + 登录失败计数
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 踢出时间戳：<c>auth:kickout:user:{userId}</c>，鉴权链路比对令牌 iat，早于时间戳即判失效
    /// 2. 会话集合：<c>auth:sessions:{userId}</c>，承载"在线设备/踢出指定设备"
    /// 3. 会话级吊销：<c>auth:revoked:session:{jti}</c>，保证被踢设备的 access token 立即失效
    /// </remarks>
    public class AuthSecurityService(
        AppDbContext context,
        ICacheService cacheService,
        IHttpContextAccessor httpContextAccessor,
        IPermissionCacheService permissionCacheService,
        IOptions<AccountSecurityOptions> securityOptions,
        IConfiguration configuration,
        ILogger<AuthSecurityService> logger) : BaseService(context, cacheService), IAuthSecurityService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IPermissionCacheService _permissionCacheService = permissionCacheService;
        private readonly AccountSecurityOptions _securityOptions = securityOptions.Value;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<AuthSecurityService> _logger = logger;

        /// <summary>最大会话数（兜底 20，避免配置为 0 时清空所有会话）</summary>
        private int MaxSessions => _securityOptions.MaxSessions > 0 ? _securityOptions.MaxSessions : 20;

        /// <inheritdoc />
        public async Task KickoutAsync(int userId, string? reason = null)
        {
            if (userId <= 0)
            {
                return;
            }

            var kickoutAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            await _cacheService.SetAsync(AuthCacheKeys.Kickout(userId), kickoutAt, GetKickoutTtl());
            await RemoveSessionsAsync(userId);
            await _permissionCacheService.ClearAsync(userId);

            _logger.LogInformation("[Auth] 用户 {UserId} 强制下线，原因：{Reason}", userId, reason ?? "未指定");
        }

        /// <inheritdoc />
        public async Task<bool> IsTokenRevokedAsync(int userId, string? sessionId, long issuedAt)
        {
            if (userId <= 0)
            {
                return false;
            }

            var kickoutAt = await _cacheService.GetAsync<long?>(AuthCacheKeys.Kickout(userId));
            if (kickoutAt.HasValue && issuedAt > 0 && issuedAt <= kickoutAt.Value)
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                var revoked = await _cacheService.GetAsync<bool?>(AuthCacheKeys.RevokedSession(sessionId));
                if (revoked == true)
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc />
        public async Task RegisterSessionAsync(AuthSessionDto session, DateTime expiredTime)
        {
            if (session.UserId <= 0 || string.IsNullOrWhiteSpace(session.SessionId))
            {
                return;
            }

            var sessions = await LoadSessionsAsync(session.UserId);
            sessions[session.SessionId] = session;

            var alive = sessions.Values
                .Where(x => x.ExpiredTime > DateTime.Now)
                .OrderByDescending(x => x.LoginTime)
                .Take(MaxSessions)
                .ToList();

            await SaveSessionsAsync(session.UserId, alive);
        }

        /// <inheritdoc />
        public async Task<List<AuthSessionDto>> GetSessionsAsync(int userId)
        {
            if (userId <= 0)
            {
                return [];
            }

            var sessions = await LoadSessionsAsync(userId);
            var alive = sessions.Values
                .Where(x => x.ExpiredTime > DateTime.Now)
                .OrderByDescending(x => x.LoginTime)
                .ToList();

            // 顺手清理过期会话，避免"在线列表"越查越多
            if (alive.Count != sessions.Count)
            {
                await SaveSessionsAsync(userId, alive);
            }

            return alive;
        }

        /// <inheritdoc />
        public async Task<bool> RevokeSessionAsync(int userId, string sessionId)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(sessionId))
            {
                return false;
            }

            var sessions = await LoadSessionsAsync(userId);
            var removed = sessions.Remove(sessionId);
            if (removed)
            {
                await SaveSessionsAsync(userId, sessions.Values.ToList());
            }

            // 无论会话记录是否命中，都打吊销标记：保证已签发的 access token 立即失效
            await _cacheService.SetAsync(AuthCacheKeys.RevokedSession(sessionId), true, GetAccessTokenTtl());

            return removed;
        }

        /// <inheritdoc />
        public async Task RemoveSessionsAsync(int userId)
        {
            if (userId <= 0)
            {
                return;
            }

            var sessions = await LoadSessionsAsync(userId);

            // 逐会话打吊销标记，避免"只清列表、令牌仍可用"
            foreach (var sessionId in sessions.Keys)
            {
                await _cacheService.SetAsync(AuthCacheKeys.RevokedSession(sessionId), true, GetAccessTokenTtl());
            }

            await _cacheService.RemoveAsync(AuthCacheKeys.Sessions(userId));
        }

        /// <inheritdoc />
        public async Task ResetLoginFailuresAsync(int userId)
        {
            if (userId <= 0)
            {
                return;
            }

            await _cacheService.RemoveAsync(AuthCacheKeys.LoginFailByUser(userId));
        }

        /// <inheritdoc />
        public ClientInfo GetClientInfo()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                return new ClientInfo();
            }

            return new ClientInfo
            {
                Ip = httpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = httpContext.Request.Headers.UserAgent.ToString()
            };
        }

        /// <summary>读取会话集合（读取失败/为空时返回空字典）</summary>
        private async Task<Dictionary<string, AuthSessionDto>> LoadSessionsAsync(int userId)
        {
            var cached = await _cacheService.GetAsync<Dictionary<string, AuthSessionDto>>(AuthCacheKeys.Sessions(userId));
            return cached ?? [];
        }

        /// <summary>整体覆盖写入会话集合</summary>
        private async Task SaveSessionsAsync(int userId, List<AuthSessionDto> sessions)
        {
            var dict = sessions
                .GroupBy(static x => x.SessionId)
                .ToDictionary(static g => g.Key, static g => g.First());

            if (dict.Count == 0)
            {
                await _cacheService.RemoveAsync(AuthCacheKeys.Sessions(userId));
                return;
            }

            await _cacheService.SetAsync(AuthCacheKeys.Sessions(userId), dict, GetKickoutTtl());
        }

        /// <summary>踢出时间戳存活时长：覆盖刷新令牌周期，避免"时间戳先过期、旧令牌仍可用"</summary>
        private TimeSpan GetKickoutTtl() => TimeSpan.FromDays(GetRefreshTokenExpiredDays() + 1);

        /// <summary>访问令牌有效期 + 5 分钟缓冲（会话吊销标记只需覆盖 access token 剩余寿命）</summary>
        private TimeSpan GetAccessTokenTtl() => TimeSpan.FromMinutes(GetAccessTokenExpiredMinutes() + 5);

        /// <summary>读取访问令牌有效期（分钟）</summary>
        private double GetAccessTokenExpiredMinutes()
        {
            var value = _configuration[AuthKeys.AuthenticationExpiredKey];
            return double.TryParse(value, out var minutes) && minutes > 0 ? minutes : 120;
        }

        /// <summary>读取刷新令牌有效期（天）</summary>
        private double GetRefreshTokenExpiredDays()
        {
            var value = _configuration[AuthKeys.RefreshTokenExpiredKey];
            return double.TryParse(value, out var days) && days > 0 ? days : 7;
        }
    }
}
