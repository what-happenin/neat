using Web.Handler;
using Core.Constants;
using Contracts.Modules.Auth;
using DataAccess.Database;
using Domain.Dtos.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Web.Hosting.Composition
{
    public static class IdentityExtensions
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
        {
            // 安全：启动即校验 JWT 签名密钥，缺失或过短直接快速失败，避免带弱密钥/空密钥运行。
            // HMACSHA256 要求密钥至少 256 位（32 字节）。
            ValidateJwtSecret(configuration);

            // IdentityUser配置
            services.Configure<IdentityOptions>(options =>
            {
                var identitySettings = configuration.GetSection("IdentitySettings");

                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+中文";

                // 密码策略
                var passwordSettings = identitySettings.GetSection("Password");
                options.Password.RequiredLength = passwordSettings.GetValue("RequiredLength", 6);
                options.Password.RequireNonAlphanumeric = passwordSettings.GetValue("RequireNonAlphanumeric", false);
                options.Password.RequireUppercase = passwordSettings.GetValue("RequireUppercase", false);
                options.Password.RequireLowercase = passwordSettings.GetValue("RequireLowercase", false);

                // 账户锁定策略
                var lockoutSettings = identitySettings.GetSection("Lockout");
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(lockoutSettings.GetValue<double>("DefaultLockoutTimeSpan", 15));
                options.Lockout.MaxFailedAccessAttempts = lockoutSettings.GetValue("MaxFailedAccessAttempts", 5);
                options.Lockout.AllowedForNewUsers = lockoutSettings.GetValue("AllowedForNewUsers", true);
            });

            // 账号安全策略（防爆破阈值/锁定时长/最大会话数）
            // 阈值与 Identity 内置锁定策略同源，避免"两套阈值打架"导致提示与实际锁定不一致。
            services.Configure<AccountSecurityOptions>(options =>
            {
                var identitySettings = configuration.GetSection("IdentitySettings");
                var lockoutSettings = identitySettings.GetSection("Lockout");

                options.MaxFailedAttempts = lockoutSettings.GetValue("MaxFailedAccessAttempts", 5);
                options.LockMinutes = (int)lockoutSettings.GetValue("DefaultLockoutTimeSpan", 15d);
                options.MaxSessions = identitySettings.GetSection("Security").GetValue("MaxSessions", 20);
            });

            // 注册Identity服务
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders(); //使用IdentityUser模型

            // JWT认证服务配置
            services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateLifetime = true,//是否验证失效时间
                    ClockSkew = TimeSpan.FromSeconds(30),

                    ValidateAudience = true,//是否验证Audience
                                            //动态验证的方式，刷新token，旧token强制失效
                    AudienceValidator = (m, n, z) =>
                    {
                        return m != null && string.Equals(m.FirstOrDefault(), configuration[AuthKeys.AuthenticationAudienceKey], StringComparison.Ordinal);
                    },
                    ValidateIssuer = true,//是否验证Issuer
                    ValidIssuer = configuration[AuthKeys.AuthenticationIssuerKey],

                    ValidateIssuerSigningKey = true,//是否验证SecurityKey
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration[AuthKeys.AuthenticationSecretKey] ?? string.Empty))
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        // 兼容 /api 前缀和无前缀路径 (适应不同的反向代理配置)
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/api/realtime/connect") ||
                             path.StartsWithSegments("/realtime/connect")))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        //Token expired
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Append("token-expired", "true");
                        }
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        // 全局踢出/会话踢出校验：JWT 无状态，登出后 access token 默认仍有效，
                        // 这里比对"踢出时间戳（vs iat）"与"会话吊销标记（vs jti）"，命中即判认证失败。
                        var principal = context.Principal;
                        var userIdRaw = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        if (!int.TryParse(userIdRaw, out var userId) || userId <= 0)
                        {
                            return; // 客户端凭据令牌（client_credentials）无用户主体，跳过
                        }

                        var securityService = context.HttpContext.RequestServices.GetService<IAuthSecurityService>();
                        if (securityService == null)
                        {
                            return;
                        }

                        var sessionId = principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                        var issuedAtRaw = principal?.FindFirst(JwtRegisteredClaimNames.Iat)?.Value;
                        var issuedAt = long.TryParse(issuedAtRaw, out var ts) ? ts : 0;

                        if (await securityService.IsTokenRevokedAsync(userId, sessionId, issuedAt))
                        {
                            context.Response.Headers.Append("token-revoked", "true");
                            context.Fail("登录状态已失效，请重新登录");
                        }
                    }
                };
            });

            // 禁止跳转到登录页，直接返回401
            services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
            });

            // 注入资源授权处理Handler
            services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

            return services;
        }

        /// <summary>
        /// 校验 JWT 签名密钥：必须存在且长度 >= 32 字符（HMACSHA256 至少 256 位）。
        /// 密钥不入库，须由 appsettings.Local.json 或环境变量 IdentitySettings__Jwt__SecretKey 提供。
        /// </summary>
        private static void ValidateJwtSecret(IConfiguration configuration)
        {
            const int minSecretLength = 32;
            var secret = configuration[AuthKeys.AuthenticationSecretKey];

            if (string.IsNullOrWhiteSpace(secret))
            {
                throw new InvalidOperationException(
                    "未配置 JWT 签名密钥（IdentitySettings:Jwt:SecretKey）。" +
                    "请通过 appsettings.Local.json 或环境变量 IdentitySettings__Jwt__SecretKey 提供，密钥禁止提交到代码库。");
            }

            if (Encoding.UTF8.GetByteCount(secret) < minSecretLength)
            {
                throw new InvalidOperationException(
                    $"JWT 签名密钥长度不足，至少需要 {minSecretLength} 字节（当前 {Encoding.UTF8.GetByteCount(secret)} 字节）。" +
                    "请更换为更强的随机密钥。");
            }
        }
    }
}
