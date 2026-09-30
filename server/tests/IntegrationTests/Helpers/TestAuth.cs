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
        /// <summary>基线账号统一密码（来自 SysUserSeeder）。</summary>
        public const string DefaultPassword = "Qwe!23";

        /// <summary>超级管理员（DataScope.All、IsSuperAdmin）。</summary>
        public const string SuperAdminUser = "superadmin";

        /// <summary>系统管理员（DataScope.All）。</summary>
        public const string SystemAdminUser = "admin";

        /// <summary>校级管理员（Org 100，OrgAndChild）——用于数据权限边界测试。</summary>
        public const string SchoolAdminUser = "schooladmin";

        /// <summary>教师（Org 111，Self）——用于最小数据范围测试。</summary>
        public const string TeacherUser = "teacher";

        private readonly NeatTestFactory _factory;
        private readonly HttpClient _client;

        public TestAuth(NeatTestFactory factory, HttpClient client)
        {
            _factory = factory;
            _client = client;
        }

        /// <summary>以超级管理员登录并设置 Client 的 Bearer 头，返回 AccessToken。</summary>
        public Task<string> LoginAsSuperAdminAsync() => LoginAsync(SuperAdminUser, DefaultPassword);

        /// <summary>以指定基线账号登录（用于数据权限边界测试），返回 AccessToken。</summary>
        public Task<string> LoginAsAsync(string userName, string password = DefaultPassword) => LoginAsync(userName, password);

        /// <summary>执行登录：注入验证码 → POST /api/system/auth/login → 设置 Bearer 头。</summary>
        public async Task<string> LoginAsync(string userName, string password)
        {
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

            var response = await _client.PostAsJsonAsync("/api/system/auth/login", loginDto);
            response.EnsureSuccessStatusCode();

            var tokens = await response.Content.ReadFromJsonAsync<Tokens>();
            var accessToken = tokens?.AccessToken
                ?? throw new InvalidOperationException($"登录 {userName} 未返回 AccessToken");

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            return accessToken;
        }
    }
}
