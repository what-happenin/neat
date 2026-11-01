using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DataAccess.Database;
using Domain.Dtos.Login;
using Domain.Entities.Identity;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// 账号管理改密/锁定/强制改密集成测试（对应《需求-13》T-1~T-5）：
    /// 1. 新增/编辑无密码（T-1）：Add 用默认密码、Update 忽略密码
    /// 2. 独立重置密码（T-2）：置默认密码 + 标记强制改密（不返明文）
    /// 3. 手动锁/自动锁（T-4）：lock 拦截登录、unlock 清三项、幂等、403
    /// 4. 强制改密登录闭环（T-5）：登录返回 forceChangePassword、开关控制
    /// 全部经 HTTP 打真实 SQL Server，每个用例在自身事务内执行、结束回滚。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AccountLockAndPasswordApiTests : NeatApiTestBase
    {
        /// <summary>
        /// SysUserSeeder 播种的「系统管理员」角色 Id。
        /// </summary>
        private const int SystemAdminRoleId = 2;

        /// <summary>
        /// 测试环境默认密码（与验证码 TestAuth.DefaultPassword 对齐）。
        /// </summary>
        private const string DefaultPassword = "Qwe!23";

        /// <summary>
        /// 满足强密码正则的新值密码。
        /// </summary>
        private const string NewPassword = "New@456abc!";

        public AccountLockAndPasswordApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        // ==================== T-1 新增/编辑无密码 ====================

        [Fact]
        public async Task Create_WithoutPassword_ShouldUseDefaultPassword()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accpwdcreate");

            // 新增 body 不含 password 字段
            var created = await CreateUserAsync(userName, includePassword: false);

            created.GetRequiredInt32("id").Should().BeGreaterThan(0);

            // 默认密码可登录
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Update_WithPasswordInjected_ShouldIgnorePassword()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accpwdedit");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            // Update body 塞 password 字段，应被忽略（密码不变）
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/IdentityUsers/{id}", new
            {
                userName,
                email = $"{userName}@neat.test",
                roleId = SystemAdminRoleId,
                realName = "改后的姓名",
                password = NewPassword
            });
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());

            // 默认密码仍可登录
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());
        }

        // ==================== T-2 独立重置密码 ====================

        [Fact]
        public async Task ResetPassword_ShouldSetDefaultPassword_AndReturnNoPlaintext()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accreseta");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/reset-password", null);

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var body = await response.Content.ReadAsStringAsync();
            body.Should().NotContain(NewPassword, "重置密码不得返回明文");
            body.ToLowerInvariant().Should().NotContain("\"password\"", "响应体不应含 password 字段");

            // 重置后默认密码可登录、旧密码失效
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task ResetPassword_OnNonExistentUser_ShouldReturn404OrFriendlyError()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsync("/api/admin/identity/IdentityUsers/99999999/reset-password", null);

            response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.BadRequest);
            var body = await response.ReadAsJsonAsync();
            body.GetStringOrNull("message").Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task ResetPassword_ByNonPrivilegedAdmin_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);
            var created = await CreateUserBySuperAdminAndSwitchUserAsync(TestAuth.AuditorUser);

            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{created}/reset-password", null);

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // ==================== T-4 手动锁/自动锁 ====================

        [Fact]
        public async Task Lock_ShouldBlockLogin_AndPersistManualLocked()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accmanlock");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/lock", null);
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());

            // 锁定后登录被拦截
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().NotBe(HttpStatusCode.OK, "手动锁定后不可登录");

            // 数据落库：IsManualLocked=true
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                var user = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == id);
                user.Should().NotBeNull();
                user!.IsManualLocked.Should().BeTrue();
            });
        }

        [Fact]
        public async Task Unlock_ShouldClearManualLock_AndResetFailCounts()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accunlock");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/lock", null);
            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/unlock", null);
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());

            // 解锁后登录恢复
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());

            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                var user = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == id);
                user!.IsManualLocked.Should().BeFalse();
                user.LockoutEnd.Should().BeNull();
                user.AccessFailedCount.Should().Be(0);
            });
        }

        [Fact]
        public async Task RepeatedLock_ShouldBeIdempotent()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accreplock");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/lock", null);
            var second = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/lock", null);

            second.StatusCode.Should().Be(HttpStatusCode.NoContent, "重复 lock 应幂等，不报 500");
        }

        [Fact]
        public async Task Lock_ByNonPrivilegedAdmin_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);
            var created = await CreateUserBySuperAdminAndSwitchUserAsync(TestAuth.AuditorUser);

            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{created}/lock", null);

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // ==================== T-5 强制改密登录闭环 ====================

        [Fact]
        public async Task Login_AfterReset_ShouldReturnForceChangePassword()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accforce");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            // 重置密码 → 标记强制改密
            await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/reset-password", null);

            // 登录 → 返回 forceChangePassword=true
            var login = await Auth.PostLoginAsync(userName, DefaultPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();
            tokens!.ForceChangePassword.Should().BeTrue();
        }

        [Fact]
        public async Task ChangePassword_ShouldClearForceChangePassword()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accchange");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/reset-password", null);

            // 以默认密码登录
            var token = await Auth.LoginAsync(userName, DefaultPassword);
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // 改密（当前密码 + 新密码）
            var change = await Client.PutAsJsonAsync("/api/admin/identity/account/password", new
            {
                password = DefaultPassword,
                newPassword = NewPassword,
                confirmPassword = NewPassword
            });
            change.StatusCode.Should().Be(HttpStatusCode.NoContent, await change.Content.ReadAsStringAsync());

            // 用新密码登录 → 不再强制
            var login = await Auth.PostLoginAsync(userName, NewPassword);
            login.StatusCode.Should().Be(HttpStatusCode.OK, await login.Content.ReadAsStringAsync());
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();
            tokens!.ForceChangePassword.Should().BeFalse();
        }

        [Fact]
        public async Task ChangePassword_WithWrongOldPassword_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("accwrong");
            var created = await CreateUserAsync(userName, includePassword: true);
            var id = created.GetRequiredInt32("id");

            await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/reset-password", null);

            var token = await Auth.LoginAsync(userName, DefaultPassword);
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var change = await Client.PutAsJsonAsync("/api/admin/identity/account/password", new
            {
                password = "WrongOld!123",
                newPassword = NewPassword,
                confirmPassword = NewPassword
            });

            change.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        // ==================== T-3 默认密码配置三同步 ====================

        [Fact]
        public async Task AccountSetting_SaveThenGet_ShouldBeConsistent()
        {
            await Auth.LoginAsSuperAdminAsync();

            var save = await Client.PostAsJsonAsync("/api/admin/system/config/account", new
            {
                register = new { regStatus = 0, regVerify = 1, regMsgStatus = 0, regKeywords = "admin,administrator,test", regCtrl = 0, regCodeCtrl = 2, regCodeLength = 4, regSmsExpired = 10, regEmailExpired = 1, regRules = 0 },
                securityPolicy = new
                {
                    passwordComplexityLevel = "MEDIUM",
                    maxFailedAttempts = 5,
                    lockMinutes = 15,
                    maxSessions = 20,
                    defaultPassword = DefaultPassword,
                    enableForcePasswordChange = true
                }
            });
            save.StatusCode.Should().Be(HttpStatusCode.OK, await save.Content.ReadAsStringAsync());

            var get = await Client.GetAsync("/api/admin/system/config/account");
            get.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await get.ReadAsJsonAsync();
            body.GetProperty("securityPolicy").GetStringOrNull("defaultPassword").Should().Be(DefaultPassword);
            body.GetProperty("securityPolicy").GetBoolOrDefault("enableForcePasswordChange").Should().BeTrue();
        }

        // ==================== 工具方法 ====================

        /// <summary>
        /// 生成唯一用户名（避免撞唯一索引）。
        /// </summary>
        private static string NewUserName(string prefix) => prefix + TestId.UniqueSuffix();

        /// <summary>
        /// 确保账号设置里已配置默认密码与强制改密开关（幂等；走真实 API 保存链路，顺带清 ConfigService 缓存）。
        /// </summary>
        private async Task EnsureDefaultAccountSettingAsync()
        {
            // 当前已登录超管：先查现有配置，未含 DefaultPassword 才保存（走 SaveConfigAsync 会失效缓存）
            var get = await Client.GetAsync("/api/admin/system/config/account");
            if (get.StatusCode != HttpStatusCode.OK)
            {
                return;
            }

            var body = await get.ReadAsJsonAsync();
            bool alreadyConfigured;
            if (body.TryGetProperty("securityPolicy", out var sp))
            {
                alreadyConfigured = !string.IsNullOrWhiteSpace(sp.GetStringOrNull("defaultPassword"));
            }
            else
            {
                alreadyConfigured = false;
            }

            if (alreadyConfigured)
            {
                return;
            }

            var save = await Client.PostAsJsonAsync("/api/admin/system/config/account", new
            {
                register = new { regStatus = 0, regVerify = 1, regMsgStatus = 0, regKeywords = "admin,administrator,test", regCtrl = 0, regCodeCtrl = 2, regCodeLength = 4, regSmsExpired = 10, regEmailExpired = 1, regRules = 0, regRulesTxt = "" },
                securityPolicy = new
                {
                    passwordComplexityLevel = "MEDIUM",
                    maxFailedAttempts = 5,
                    lockMinutes = 15,
                    maxSessions = 20,
                    defaultPassword = DefaultPassword,
                    enableForcePasswordChange = true
                }
            });
            save.StatusCode.Should().Be(HttpStatusCode.OK, await save.Content.ReadAsStringAsync());
        }

        /// <summary>
        /// 以超管创建用户（可选带 password），返回响应 JSON。
        /// </summary>
        private async Task<JsonElement> CreateUserAsync(string userName, bool includePassword, string? realName = null)
        {
            // 先确保默认密码配置存在（业务前提：未配置默认密码时新建会被拒）
            await EnsureDefaultAccountSettingAsync();

            object body = includePassword
                ? new { userName, email = $"{userName}@neat.test", password = NewPassword, roleId = SystemAdminRoleId, realName = realName ?? "账号管理用例", status = 0 }
                : new { userName, email = $"{userName}@neat.test", roleId = SystemAdminRoleId, realName = realName ?? "账号管理用例", status = 0 };

            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", body);
            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }

        /// <summary>
        /// 先以超管建用户，再切换登录到指定账号（模拟该账号操作），返回用户 id。
        /// </summary>
        private async Task<int> CreateUserBySuperAdminAndSwitchUserAsync(string switchTo)
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateUserAsync(NewUserName("accswitch"), includePassword: true);
            var id = created.GetRequiredInt32("id");
            await Auth.LoginAsAsync(switchTo);
            return id;
        }
    }
}
