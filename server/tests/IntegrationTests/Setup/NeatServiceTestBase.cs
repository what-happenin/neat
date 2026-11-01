using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 服务级核心功能测试基类（对应 train-center-java 的 TransactionalApplicationTests）：
    /// 不启 HTTP，直接在 DI 作用域内解析 Service 测试；同样每个测试外层事务回滚。
    /// 适用于难以从 HTTP 观测的纯逻辑（JWT 签发校验、组织树 Path 维护、密码哈希兼容等）。
    /// <para>隔离方式与 <see cref="NeatApiTestBase"/> 一致：事务挂到工厂实例上，由 Scoped <c>AppDbContext</c> 注入。</para>
    /// </summary>
    [SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
        Justification = "SqlConnection 已由 IAsyncLifetime.DisposeAsync 释放，CA1001 未识别该释放模式。")]
    public abstract class NeatServiceTestBase : IClassFixture<NeatTestFactory>, IAsyncLifetime
    {
        private SqlConnection? _connection;
        private DbTransaction? _transaction;

        protected NeatServiceTestBase(NeatTestFactory factory)
        {
            Factory = factory;
        }

        /// <summary>
        /// 测试宿主工厂（类级共享）。
        /// </summary>
        protected NeatTestFactory Factory { get; }

        public async Task InitializeAsync()
        {
            Factory.WarmUp();
            _connection = new SqlConnection(TestDatabase.ConnectionString);
            await _connection.OpenAsync();
            _transaction = await _connection.BeginTransactionAsync();
            Factory.BeginTestScope(_connection, _transaction);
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
        }

        /// <summary>
        /// 在 DI 作用域内执行（无返回值）。
        /// </summary>
        protected async Task WithScope(Func<IServiceProvider, Task> act)
        {
            using var scope = Factory.Services.CreateScope();
            await act(scope.ServiceProvider);
        }

        /// <summary>
        /// 在 DI 作用域内执行并返回结果。
        /// </summary>
        protected async Task<T> WithScope<T>(Func<IServiceProvider, Task<T>> act)
        {
            using var scope = Factory.Services.CreateScope();
            return await act(scope.ServiceProvider);
        }
    }
}


