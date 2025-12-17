using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace API.Filters
{
    /// <summary>
    /// Hangfire Dashboard 授权过滤器（JWT）
    /// - 支持从 Authorization: Bearer {token} / ?access_token= / Cookie["access_token"] 读取令牌
    /// - 验证签名/颁发者/受众/有效期
    /// - 仅当包含 SuperAdmin 角色时放行
    /// </summary>
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        private readonly IConfiguration _config;
        private readonly IHostEnvironment _env;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">配置</param>
        /// <param name="env">环境</param>
        public HangfireDashboardAuthorizationFilter(IConfiguration config, IHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        /// <summary>
        /// 授权
        /// </summary>
        /// <param name="context">上下文</param>
        /// <returns></returns>
        public bool Authorize(DashboardContext context)
        {
            var http = context.GetHttpContext();

            // 1) 读取 Token：Header > Query > Cookie
            string? token = null;
            var authHeader = http.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }

            // 首次以 access_token=... 访问 /admin/hangfire 时，仅页面请求带了 token，但后续加载的 css/js 是同域再次请求，若没有携带凭证就会被 Dashboard 鉴权拦截成 401。
            var qToken = http.Request.Query["access_token"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(qToken))
            {
                // 将 query 中的 token 写入 Cookie，便于后续静态资源（css/js）请求复用
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = http.Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddHours(2)
                };
                http.Response.Cookies.Append("access_token", qToken, cookieOptions);
                token = qToken;
            }
            token ??= http.Request.Cookies["access_token"];

            if (string.IsNullOrWhiteSpace(token)) return false;

            try
            {
                var secret = _config["Authentication:SecretKey"] ?? string.Empty;
                var issuer = _config["Authentication:Issuer"];
                var audience = _config["Authentication:Audience"];

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    ValidateIssuer = !string.IsNullOrWhiteSpace(issuer),
                    ValidIssuer = issuer,
                    ValidateAudience = !string.IsNullOrWhiteSpace(audience),
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                var handler = new JwtSecurityTokenHandler();
                handler.ValidateToken(token, parameters, out var validatedToken);
                var jwt = (JwtSecurityToken)validatedToken;

                // 角色校验：支持 ClaimTypes.Role 与 "role"
                var roles = jwt.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToList();
                return roles.Any(r => string.Equals(r, "SuperAdmin", StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }
    }
}
