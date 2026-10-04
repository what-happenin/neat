using IntegrationTests.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// HTTP 集成测试基类（对应 train-center-java 的 WebIntegrationTests）：
    /// 每个测试开启一个外层事务、结束回滚，库始终回到基线；暴露 <see cref="Client"/> / <see cref="WithScope"/> / <see cref="Auth"/>。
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

        /// <summary>测试宿主工厂（类级共享）。</summary>
        protected NeatTestFactory Factory { get; }

        /// <summary>已绑定当前测试事务的 HTTP 客户端。</summary>
        protected HttpClient Client { get; private set; }

        /// <summary>鉴权助手（登录基线账号并设置 Bearer 头）。</summary>
        protected TestAuth Auth { get; private set; }

        public async Task InitializeAsync()
        {
            // 先确保宿主已构建（种子基线在无事务连接上提交），再开本测试的外层事务。
            Factory.WarmUp();
            Client = Factory.CreateClient();
            Auth = new TestAuth(Factory, Client);

            _connection = new SqlConnection(TestDatabase.ConnectionString);
            await _connection.OpenAsync();
            _transaction = _connection.BeginTransaction();
            TestDbScope.Set(_connection, _transaction);
        }

        public async Task DisposeAsync()
        {
            TestDbScope.Clear();
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }

            _connection?.Dispose();
            Client.Dispose();
        }

        /// <summary>在 DI 作用域内解析服务做 arrange/act（其 AppDbContext 并入当前测试事务）。</summary>
        protected async Task WithScope(Func<IServiceProvider, Task> act)
        {
            using var scope = Factory.Services.CreateScope();
            await act(scope.ServiceProvider);
        }

        /// <summary>从根容器解析服务（单例等）。</summary>
        protected T GetService<T>() where T : notnull
        {
            return Factory.Services.GetRequiredService<T>();
        }
    }
}


