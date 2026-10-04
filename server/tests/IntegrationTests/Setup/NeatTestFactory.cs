using Core.Constants;
using DataAccess.Database;
using DataAccess.Interceptors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 集成测试宿主工厂：以真实 SQL Server 承载，把 <c>AppDbContext</c> 注册替换为
    /// "共享连接 + 当前测试事务"，并注入测试用 JWT 密钥（否则启动校验 <c>ValidateJwtSecret</c> 会失败）。
    /// <para>不侵入生产代码：靠 <c>AppDbContext.OnConfiguring</c> 的 <c>if (IsConfigured) return;</c> 早退覆盖 Provider。</para>
    /// </summary>
    public class NeatTestFactory : WebApplicationFactory<Program>
    {
        // 测试专用 JWT 签名密钥（>=32 字节，满足启动校验；仅用于测试宿主，切勿用于生产）。
        private const string TestJwtSecretKey = "NEAT_INTEGRATION_TEST_ONLY_SECRET_KEY_0123456789_ABCDEF";

        private readonly object _startupConnectionLock = new();
        private SqlConnection? _startupConnection;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // 集成测试宿主固定运行在 Local 环境：与开发环境一样豁免验证码，但不启用 Swagger / 代码生成等开发专属中间件。
            builder.UseEnvironment("Local");
            builder.UseSetting(AuthKeys.AuthenticationSecretKey, TestJwtSecretKey);
            builder.UseSetting("RequestLimits:MaxRequestBodySizeBytes", "104857600");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<AppDbContext>();

                services.AddScoped(sp =>
                {
                    // 有测试上下文时用当前测试的连接+事务；宿主启动播种等无上下文时用工厂自持连接（自动提交为基线）。
                    var connection = TestDbScope.Connection ?? GetStartupConnection();
                    var options = new DbContextOptionsBuilder<AppDbContext>()
                        .UseSqlServer(connection)
                        .Options;

                    var context = new AppDbContext(
                        options,
                        sp.GetRequiredService<IOptions<DbContextOption>>(),
                        sp.GetRequiredService<AuditInterceptor>());

                    var transaction = TestDbScope.Transaction;
                    if (transaction != null)
                    {
                        context.Database.UseTransaction(transaction);
                    }

                    return context;
                });
            });
        }

        /// <summary>
        /// 强制构建宿主（触发 Program 启动与数据种子）。此时无测试事务，种子写入基线并随库常驻。幂等：宿主只构建一次。
        /// </summary>
        public void WarmUp()
        {
            _ = Services;
        }

        private SqlConnection GetStartupConnection()
        {
            if (_startupConnection != null)
            {
                return _startupConnection;
            }

            lock (_startupConnectionLock)
            {
                if (_startupConnection == null)
                {
                    // 迁移延迟到首次创建启动连接（即种子阶段解析 AppDbContext）时执行。
                    // 不能在 ConfigureWebHost 里提前跑：那会过早加载 Microsoft.Data.SqlClient，
                    // 被 AddAutoMapper 的全程序集扫描触发 ReflectionTypeLoadException(SqlGuidCaster)。
                    // 此时宿主已完成服务注册（AddAutoMapper 已执行），加载 SqlClient 安全。
                    TestDatabase.EnsureMigrated();
                    var connection = new SqlConnection(TestDatabase.ConnectionString);
                    connection.Open();
                    _startupConnection = connection;
                }
            }

            return _startupConnection;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _startupConnection?.Dispose();
            }
        }
    }
}


