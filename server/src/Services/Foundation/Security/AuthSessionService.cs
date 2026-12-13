using Core.Constants;
using Core.Infrastructure.Cache;
using Contracts;
using Contracts.Modules.Auth;
using DataAccess.Repositories;
using Domain.Dtos.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Services.Foundation.Security
{
    /// <summary>
    /// 认证安全服务实现：全局踢出时间戳 + 在线会话 + 登录失败计数
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 踢出时间戳：auth:kickout:user:{userId}，鉴权链路比对令牌 iat，早于时间戳即判失效
    /// 2. 会话集合：auth:sessions:{userId}，承载"在线设备/踢出指定设备"
    /// 3. 会话级吊销：auth:revoked:session:{jti}，保证被踢设备的 access token 立即失效
    /// </remarks>
    public class AuthSessionService(
        Repository repository,
        ICacheService cacheService,
        IHttpContextAccessor httpContextAccessor,
        IPermissionService permissionService,
        IConfigService configService,
        IConfiguration configuration,
        TimeProvider timeProvider,
        ILogger<AuthSessionService> logger) : BaseService(repository, cacheService), IAuthSessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly IConfigService _configService = configService;
        private readonly IConfiguration _configuration = configuration;
        private readonly TimeProvider _timeProvider = timeProvider;
        private readonly ILogger<AuthSessionService> _logger = logger;

        /// <summary>
        /// 最大会话数（动态安全策略配置，保存后立即生效；兜底 20，避免配置为 0 时清空所有会话）
        /// </summary>
        private async Task<int> GetMaxSessionsAsync()
        {
            var config = await _configService.GetAsync<SecurityPolicyConfig>();
            return config.MaxSessions > 0 ? config.MaxSessions : 20;
        }

        /// <summary>
        /// 强制用户下线：写踢出时间戳、吊销全部会话并清除权限缓存
        /// </summary>
        public async Task KickoutAsync(int userId, string? reason = null)
        {
            if (userId <= 0)
            {
                return;
            }

            var kickoutAt = _timeProvider.GetUtcNow().ToUnixTimeSeconds();
            await _cacheService.SetAsync(AuthCacheKeys.Kickout(userId), kickoutAt, GetKickoutTtl());
            await RemoveSessionsAsync(userId);
            await _permissionService.ClearAsync(userId);

            _logger.LogInformation("[Auth] 用户 {UserId} 强制下线，原因：{Reason}", userId, reason ?? "未指定");
        }

        /// <summary>
        /// 判断令牌是否已被踢出（比对踢出时间戳与会话吊销标记）
        /// </summary>
        public async Task<bool> IsTokenRevokedAsync(int userId, string? sessionId, long issuedAt)
        {
            if (userId <= 0)
            {
                return false;
            }

            // 时间戳与令牌 iat 都是秒级：用"严格早于"判定，避免把"与踢出同一秒内新签发的令牌"误判为已失效
            // （否则用户登出/改密后立刻重新登录会拿到一个当场失效的令牌）。
            // 同一秒内签发的"旧令牌"由会话级吊销兜住：踢出时会逐一标记已知会话的 jti。
            var kickoutAt = await _cacheService.GetAsync<long?>(AuthCacheKeys.Kickout(userId));
            if (kickoutAt.HasValue && issuedAt > 0 && issuedAt < kickoutAt.Value)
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

        /// <summary>
        /// 登记在线会话（超出上限时淘汰最早登录的会话）
        /// </summary>
        public async Task RegisterSessionAsync(AuthSessionDto session, DateTime expiredTime)
        {
            if (session.UserId <= 0 || string.IsNullOrWhiteSpace(session.SessionId))
            {
                return;
            }

            var sessions = await LoadSessionsAsync(session.UserId);
            sessions[session.SessionId] = session;

            var alive = sessions.Values
                .Where(x => x.ExpiredTime > _timeProvider.GetLocalNow())
                .OrderByDescending(x => x.LoginTime)
                .Take(await GetMaxSessionsAsync())
                .ToList();

            await SaveSessionsAsync(session.UserId, alive);
        }

        /// <summary>
        /// 查询用户在线会话列表（顺带清理过期会话）
        /// </summary>
        public async Task<List<AuthSessionDto>> GetSessionsAsync(int userId)
        {
            if (userId <= 0)
            {
                return [];
            }

            var sessions = await LoadSessionsAsync(userId);
            var alive = sessions.Values
                .Where(x => x.ExpiredTime > _timeProvider.GetLocalNow())
                .OrderByDescending(x => x.LoginTime)
                .ToList();

            if (alive.Count != sessions.Count)
            {
                await SaveSessionsAsync(userId, alive);
            }

            return alive;
        }

        /// <summary>
        /// 查询全部在线会话（管理员视角，跨用户聚合）
        /// 枚举 <c>v1:auth:sessions:*</c> 的全部用户键 → 合并字典 → 过滤过期 → 按登录时间倒序
        /// 并行取回各用户会话：避免用户键多时（如压测/缓存堆积）逐键串行拉取造成明显延迟（N 次 Redis 往返 → 并为一趟）
        /// </summary>
        public async Task<List<AuthSessionDto>> GetAllSessionsAsync()
        {
            var sessionKeys = await _cacheService.GetKeysByPatternAsync(AuthCacheKeys.SessionsPrefix);

            var all = new List<AuthSessionDto>();
            if (sessionKeys.Count == 0)
            {
                return all;
            }

            var dicts = await Task.WhenAll(
                sessionKeys.Select(key => _cacheService.GetAsync<Dictionary<string, AuthSessionDto>>(key)));

            foreach (var dict in dicts)
            {
                if (dict == null || dict.Count == 0)
                {
                    continue;
                }

                all.AddRange(dict.Values);
            }

            return all
                .Where(x => x.ExpiredTime > _timeProvider.GetLocalNow())
                .OrderByDescending(x => x.LoginTime)
                .ToList();
        }

        /// <summary>
        /// 踢出指定会话：移除列表并写会话级吊销标记
        /// </summary>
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

                // 吊销用户当前刷新令牌：被踢设备无法再通过 refresh 换取新令牌（新 jti 会绕过上面的会话吊销标记）。
                // 刷新令牌是 User 表单字段（多设备共享最近一次签发），此处置于「安全优先」——宁可其它设备 access token 过期后重新登录。
                await RevokeRefreshTokenAsync(userId);
            }

            // 无论会话记录是否命中，都打吊销标记：保证已签发的 access token 立即失效
            await _cacheService.SetAsync(AuthCacheKeys.RevokedSession(sessionId), true, GetAccessTokenTtl());

            return removed;
        }

        /// <summary>
        /// 吊销用户当前刷新令牌，阻止被踢设备续命（access token 过期后无法自动刷新）
        /// </summary>
        /// <remarks>与 JwtTokenService.RevokeRefreshTokenAsync 行为一致：清空刷新令牌与过期时间。</remarks>
        private async Task RevokeRefreshTokenAsync(int userId)
        {
            var user = await _repository.QueryAsync<ApplicationUser>(x => x.Id == userId);
            if (user == null)
            {
                return;
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiredTime = null;
            await _repository.UpdateAsync(user, autoSave: false);
            await SaveAsync();
        }

        /// <summary>
        /// 吊销用户全部会话（逐一打吊销标记，避免"只清列表、令牌仍可用"）
        /// </summary>
        public async Task RemoveSessionsAsync(int userId)
        {
            if (userId <= 0)
            {
                return;
            }

            var sessions = await LoadSessionsAsync(userId);

            foreach (var sessionId in sessions.Keys)
            {
                await _cacheService.SetAsync(AuthCacheKeys.RevokedSession(sessionId), true, GetAccessTokenTtl());
            }

            await _cacheService.RemoveAsync(AuthCacheKeys.Sessions(userId));
        }

        /// <summary>
        /// 清空用户登录失败计数（解锁账号后调用）
        /// </summary>
        public async Task ResetLoginFailuresAsync(int userId)
        {
            if (userId <= 0)
            {
                return;
            }

            await _cacheService.RemoveAsync(AuthCacheKeys.LoginFailByUser(userId));
        }

        /// <summary>
        /// 读取当前请求的客户端信息（IP / User-Agent）
        /// </summary>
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

        /// <summary>
        /// 读取会话集合（缓存未命中或反序列化失败时返回空字典）
        /// </summary>
        private async Task<Dictionary<string, AuthSessionDto>> LoadSessionsAsync(int userId)
        {
            var cached = await _cacheService.GetAsync<Dictionary<string, AuthSessionDto>>(AuthCacheKeys.Sessions(userId));
            return cached ?? [];
        }

        /// <summary>
        /// 整体覆盖写入会话集合（集合为空时直接删键）
        /// </summary>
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

        /// <summary>
        /// 踢出时间戳存活时长：覆盖刷新令牌周期，避免"时间戳先过期、旧令牌仍可用"
        /// </summary>
        private TimeSpan GetKickoutTtl() => TimeSpan.FromDays(GetRefreshTokenExpiredDays() + 1);

        /// <summary>
        /// 访问令牌有效期 + 5 分钟缓冲（会话吊销标记只需覆盖 access token 剩余寿命）
        /// </summary>
        private TimeSpan GetAccessTokenTtl() => TimeSpan.FromMinutes(GetAccessTokenExpiredMinutes() + 5);

        /// <summary>
        /// 读取访问令牌有效期（分钟）
        /// </summary>
        private double GetAccessTokenExpiredMinutes()
        {
            var value = _configuration[AuthKeys.AuthenticationExpiredKey];
            return double.TryParse(value, out var minutes) && minutes > 0 ? minutes : 120;
        }

        /// <summary>
        /// 读取刷新令牌有效期（天）
        /// </summary>
        private double GetRefreshTokenExpiredDays()
        {
            var value = _configuration[AuthKeys.RefreshTokenExpiredKey];
            return double.TryParse(value, out var days) && days > 0 ? days : 7;
        }
    }
}
