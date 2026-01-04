using API.Handler;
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
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+中文"; //允许中文注册
                options.Password.RequiredLength = 6;//密码最小长度
                options.Password.RequireNonAlphanumeric = false;//密码必须包含字母关闭
                options.Password.RequireUppercase = false;//密码必须包含大写关闭
                options.Password.RequireLowercase = false;//密码必须包含小写关闭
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
                        return m != null && string.Equals(m.FirstOrDefault(), configuration["Authentication:Audience"]);
                    },
                    ValidateIssuer = true,//是否验证Issuer
                    ValidIssuer = configuration["Authentication:Issuer"],

                    ValidateIssuerSigningKey = true,//是否验证SecurityKey
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Authentication:SecretKey"] ?? string.Empty))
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
