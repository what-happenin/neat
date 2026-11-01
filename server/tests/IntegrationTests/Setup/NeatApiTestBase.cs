using IntegrationTests.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DataAccess.Database;
using Domain.Entities.Identity;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// HTTP 集成测试基类（对应 train-center-java 的 WebIntegrationTests）：
    /// 每个测试开启一个外层事务、结束回滚，库始终回到基线；暴露 <see cref="Client"/> / <see cref="WithScope"/> / <see cref="Auth"/>。
    /// <para>
    /// 隔离方式为"注入带事务的 DbContext"：事务经 <see cref="NeatTestFactory.BeginTestScope"/> 挂到工厂实例上，
    /// 请求管线内解析出的 <c>AppDbContext</c> 会并入该事务——不依赖执行上下文传递，因此 HTTP 写请求同样可回滚。
    /// </para>
    /// </summary>
    [SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
        Justification = "SqlConnection 已由 IAsyncLifetime.DisposeAsync 释放，CA1001 未识别该释放模式。")]
    public abstract class NeatApiTestBase : IClassFixture<NeatTestFactory>, IAsyncLifetime
    {
        private SqlConnection? _connection;
        private DbTransaction? _transaction;

        protected NeatApiTestBase(NeatTestFactory factory)
        {
            Factory = factory;
        }

        /// <summary>
        /// 测试宿主工厂（类级共享）。
        /// </summary>
        protected NeatTestFactory Factory { get; }

        /// <summary>
        /// 已绑定当前测试事务的 HTTP 客户端。
        /// </summary>
        protected HttpClient Client { get; private set; }

        /// <summary>
        /// 鉴权助手（登录基线账号并设置 Bearer 头）。
        /// </summary>
        protected TestAuth Auth { get; private set; }

        public async Task InitializeAsync()
        {
            // 先确保宿主已构建（种子基线在无事务连接上提交），再开本测试的外层事务。
            Factory.WarmUp();
            Client = Factory.CreateClient();
            Auth = new TestAuth(Factory, Client);

            _connection = new SqlConnection(TestDatabase.ConnectionString);
            await _connection.OpenAsync();
            _transaction = await _connection.BeginTransactionAsync();
            Factory.BeginTestScope(_connection, _transaction);

            // 测试库基线可能残留上一次“授权类用例”写进去的权限（权限写库走真实提交，不受事务回滚约束），
            // 会让 *_WithoutPermission_ShouldReturn403 这批用例集体挂掉；每个测试开始时幂等清空 Auditor 权限。
            await ResetRolePermissionsAsync("Auditor");
        }

        public async Task DisposeAsync()
        {
            Factory.EndTestScope();
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }

            _connection?.Dispose();
            Client.Dispose();
        }

        /// <summary>
        /// 在 DI 作用域内解析服务做 arrange/act（其 AppDbContext 并入当前测试事务）。
        /// </summary>
        protected async Task WithScope(Func<IServiceProvider, Task> act)
        {
            using var scope = Factory.Services.CreateScope();
            await act(scope.ServiceProvider);
        }

        /// <summary>
        /// 把指定角色重置为"无任何权限 Claims"（幂等，供依赖"无权限账号"的用例清场）。
        /// <para>
        /// 背景：部分授权类用例会真实修改 Auditor/骑权角色并恢复，但权限写库经真实事务提交，
        /// 顺序全量跑时可能残留依赖（如 auditor 被授过 system:log:view）。
        /// 本方法在当前测试事务内先把角色清空，保证断言口径不受前置用例顺序污染。
        /// </para>
        /// </summary>
        /// <param name="roleName">角色名（如 Auditor）</param>
        protected async Task ResetRolePermissionsAsync(string roleName)
        {
            var roleId = 0;
            await WithScope(async sp =>
            {
                roleId = await sp.GetRequiredService<AppDbContext>()
                    .Set<ApplicationRole>()
                    .Where(x => x.Name == roleName)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();
            });
            if (roleId <= 0)
            {
                return;
            }

            await Auth.LoginAsSuperAdminAsync();
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{roleId}/authorize", new
            {
                roleId,
                dataScope = 3, // OrgOnly，与基线 Audit 角色一致
                menuIds = Array.Empty<string>()
            });
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());
            Client.DefaultRequestHeaders.Authorization = null;
        }

        /// <summary>
        /// 从根容器解析服务（单例等）。
        /// </summary>
        protected T GetService<T>() where T : notnull
        {
            return Factory.Services.GetRequiredService<T>();
        }
    }
}


