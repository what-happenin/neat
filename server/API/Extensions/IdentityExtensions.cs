using API.Handler;
using Common.Constants;
using Common.Helpers;
using DBFactory.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Model.Entities;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    public static class IdentityExtensions
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
        {
            // IdentityUser配置
            services.Configure<IdentityOptions>(options =>
            {
                var identitySettings = configuration.GetSection("IdentitySettings");

                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+中文";
                
                // 密码策略
                var passwordSettings = identitySettings.GetSection("Password");
                options.Password.RequiredLength = passwordSettings.GetValue<int>("RequiredLength", 6);
                options.Password.RequireNonAlphanumeric = passwordSettings.GetValue<bool>("RequireNonAlphanumeric", false);
                options.Password.RequireUppercase = passwordSettings.GetValue<bool>("RequireUppercase", false);
                options.Password.RequireLowercase = passwordSettings.GetValue<bool>("RequireLowercase", false);
                
                // 账户锁定策略
                var lockoutSettings = identitySettings.GetSection("Lockout");
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(lockoutSettings.GetValue<double>("DefaultLockoutTimeSpan", 15));
                options.Lockout.MaxFailedAccessAttempts = lockoutSettings.GetValue<int>("MaxFailedAccessAttempts", 5);
                options.Lockout.AllowedForNewUsers = lockoutSettings.GetValue<bool>("AllowedForNewUsers", true);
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
                        return m != null && string.Equals(m.FirstOrDefault(), configuration[AuthKeys.AuthenticationAudienceKey]);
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
    }
}
