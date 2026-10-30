using System.Net.Http.Headers;
using System.Net.Http.Json;
using Core.Infrastructure.Cache;
using Domain.Dtos.Login;
using IntegrationTests.Setup;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Helpers
{
    /// <summary>
    /// 鉴权助手：复用 <c>SysUserSeeder</c> 铺好的基线账号登录（超管直通 + 各数据范围限权用户），
    /// 登录前向 <c>ICacheService</c> 注入验证码（等价 train-center-java 的 /test/auth/login），成功后为 Client 设置 Bearer 头。
    /// </summary>
    public sealed class TestAuth
    {
        /// <summary>
        /// 基线账号统一密码（来自 SysUserSeeder）。
        /// </summary>
        public const string DefaultPassword = "Qwe!23";

        /// <summary>
        /// 超级管理员（DataScope.All、IsSuperAdmin）。
        /// </summary>
        public const string SuperAdminUser = "superadmin";

        /// <summary>
        /// 系统管理员（DataScope.All，Org 1000）。
        /// </summary>
        public const string SystemAdminUser = "admin";

        /// <summary>
        /// 审计人员（Auditor 角色，无任何权限 Claim）——用于授权生效与越权 403 断言。
        /// </summary>
        public const string AuditorUser = "auditor";

        /// <summary>
        /// 运维人员（Operator 角色，无任何权限 Claim）——用于越权 403 断言（与授权用例的账号隔离）。
        /// </summary>
        public const string OperatorUser = "operator";

        /// <summary>
        /// 认证模块路由前缀。
        /// <para>集中定义：源码曾是 <c>api/client/v1/auth</c>，已迁至 <c>api/auth/v1/auth</c>；路由再变只需改这里。</para>
        /// </summary>
        public const string AuthRoutePrefix = "/api/auth/v1/auth";

        /// <summary>
        /// 登录路由。
        /// </summary>
        public const string LoginPath = AuthRoutePrefix + "/login";

        /// <summary>
        /// 刷新令牌路由。
        /// </summary>
        public const string RefreshTokenPath = AuthRoutePrefix + "/retoken";

        /// <summary>
        /// 公开注册路由。
        /// </summary>
        public const string RegisterPath = AuthRoutePrefix + "/register";

        /// <summary>
        /// 登出路由。
        /// </summary>
        public const string LogoutPath = AuthRoutePrefix + "/logout";

        private readonly NeatTestFactory _factory;
        private readonly HttpClient _client;

        public TestAuth(NeatTestFactory factory, HttpClient client)
        {
            _factory = factory;
            _client = client;
        }

        /// <summary>
        /// 以超级管理员登录并设置 Client 的 Bearer 头，返回 AccessToken。
        /// </summary>
        public Task<string> LoginAsSuperAdminAsync()
        {
            return LoginAsync(SuperAdminUser, DefaultPassword);
        }

        /// <summary>
        /// 以指定基线账号登录（用于数据权限边界测试），返回 AccessToken。
        /// </summary>
        public Task<string> LoginAsAsync(string userName, string password = DefaultPassword)
        {
            return LoginAsync(userName, password);
        }

        /// <summary>
        /// 执行登录：注入验证码 → POST 认证登录取令牌 → 设置 Bearer 头。
        /// </summary>
        public async Task<string> LoginAsync(string userName, string password)
        {
            var response = await PostLoginAsync(userName, password);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Login failed for {userName} with status {response.StatusCode} and body: {body}");
            }

            var tokens = await response.Content.ReadFromJsonAsync<Tokens>();
            var accessToken = tokens?.AccessToken
                ?? throw new InvalidOperationException($"登录 {userName} 未返回 AccessToken");

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            return accessToken;
        }

        /// <summary>
        /// 注入一枚新验证码并执行一次登录，返回原始响应（不设置 Bearer 头）。
        /// <para>供失败链路断言使用：验证码为一次性消费，每次尝试都必须注入新的 CodeKey，
        /// 否则第二次会因"验证码有误"而走不到密码校验分支。</para>
        /// </summary>
        public async Task<HttpResponseMessage> PostLoginAsync(string userName, string password)
        {
            // 登录为匿名接口，且后端数据范围中间件会按「当前已认证用户」施加组织过滤；
            // 若沿用上一个账号的 Bearer 头，登录时查找用户会被数据范围过滤而产生 400，故先清空。
            _client.DefaultRequestHeaders.Authorization = null;

            // 登录接口校验验证码：向缓存写入 CodeKey->CodeValue，与生产 VerifyCode 流程一致。
            var cache = _factory.Services.GetRequiredService<ICacheService>();
            var codeKey = Guid.NewGuid().ToString("N");
            const string codeValue = "1234";
            await cache.SetAsync(codeKey, codeValue, TimeSpan.FromMinutes(5));

            var loginDto = new LoginDto
            {
                UserName = userName,
                Password = password,
                CodeKey = codeKey,
                CodeValue = codeValue
            };

            return await _client.PostAsJsonAsync(LoginPath, loginDto);
        }

        /// <summary>
        /// 用 RefreshToken 换新令牌（返回原始响应，便于断言失败链路）。
        /// </summary>
        public Task<HttpResponseMessage> PostRefreshTokenAsync(string? refreshToken)
        {
            return _client.PostAsJsonAsync(RefreshTokenPath, new { refreshToken });
        }

        /// <summary>
        /// 公开注册（返回原始响应，便于断言各分支状态码）。
        /// </summary>
        public Task<HttpResponseMessage> PostRegisterAsync(object registerDto)
        {
            return _client.PostAsJsonAsync(RegisterPath, registerDto);
        }

        /// <summary>
        /// 登出（需已登录并设置 Bearer 头）。
        /// </summary>
        public Task<HttpResponseMessage> PostLogoutAsync()
        {
            return _client.PostAsync(LogoutPath, null);
        }
    }
}


