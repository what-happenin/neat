using Core.Constants;
using DataAccess.Database;
using DataAccess.Interceptors;
using DataAccess.Seeders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Data.Common;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 集成测试宿主工厂：以真实 SQL Server 承载，把 <c>AppDbContext</c> 注册替换为
    /// "共享连接 + 当前测试事务"，并注入测试用 JWT 密钥（否则启动校验 <c>ValidateJwtSecret</c> 会失败）。
    /// <para>不侵入生产代码：靠 <c>AppDbContext.OnConfiguring</c> 的 <c>if (IsConfigured) return;</c> 早退覆盖 Provider。</para>
    /// <para>
    /// 事务传递方式为"注入带事务的 DbContext"：测试基类在 <see cref="BeginTestScope"/> 里把连接与事务挂到本工厂实例上，
    /// 随后每次解析 Scoped <c>AppDbContext</c> 都直接读取这两个字段并 <c>UseTransaction</c>。
    /// 这样不依赖 <c>AsyncLocal</c>——<c>TestServer</c> 不会把调用方的 <c>ExecutionContext</c> 带进请求管线，
    /// 早前基于 <c>AsyncLocal</c> 的方案在 HTTP 请求内会读不到事务、导致写请求真实提交。
    /// </para>
    /// <para>
    /// 前提：集成测试保持串行（<c>AssemblyInfo</c> 已关闭并行）。工厂实例按测试类共享，
    /// 同时只允许一个测试作用域存在，越界使用会显式抛异常而不是静默串数据。
    /// </para>
    /// </summary>
    public class NeatTestFactory : WebApplicationFactory<Program>
    {
        // 测试专用 JWT 签名密钥（>=32 字节，满足启动校验；仅用于测试宿主，切勿用于生产）。
        private const string TestJwtSecretKey = "NEAT_INTEGRATION_TEST_ONLY_SECRET_KEY_0123456789_ABCDEF";

        private readonly object _startupConnectionLock = new();
        private SqlConnection? _startupConnection;

        private readonly object _testScopeLock = new();
        private DbConnection? _testConnection;
        private DbTransaction? _testTransaction;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // 集成测试宿主固定运行在 Local 环境（本机开发同款）：验证码豁免、SysUserSeeder/TestBaselineSeeder 环境匹配。
            // 重要：**不要用 Test** —— Test 是 129 测试站点（docker-compose.test.yml）的部署环境，
            // 两者语义不同；测试宿主的配置由下面的 appsettings.IntegrationTest.json 补充，不占业务环境名。
            builder.UseEnvironment("Local");
            // 追加测试专属配置（缓存前缀、存储介质、日志级别）：不依赖 appsettings.Local.json，也不污染 Test 站点。
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddJsonFile("appsettings.IntegrationTest.json", optional: true, reloadOnChange: false);
            });
            builder.UseSetting(AuthKeys.AuthenticationSecretKey, TestJwtSecretKey);
            builder.UseSetting("RequestLimits:MaxRequestBodySizeBytes", "104857600");
            // 文件存储固定本地实现：避免读取到外部队列配置（Aliyun-Oss 未配置会抛 "OSS参数不完整"，
            // 导致 Upload/FileAsset 相关用例整体 500 而非契约状态码）。
            builder.UseSetting("FileServer", "localhost");
            // 外部服务凭据显式置空：集成测试不得因本机密钥而真实调用百炼/OSS（会真实计费）。
            // 需要真实外部服务的用例，应显式用 Testcontainers/模拟，而不是隐身依赖开发密钥。
            builder.UseSetting("Aliyun:Bailian:ApiKey", string.Empty);
            builder.UseSetting("Aliyun:AccessKeyId", string.Empty);
            builder.UseSetting("Aliyun:AccessKeySecret", string.Empty);
            // 缓存：实现与前缀都固定（不依赖配置加载顺序），确保测试绝不写脏开发 Redis
            builder.UseSetting("CacheSettings:Provider", "InMemory");
            builder.UseSetting("CacheSettings:InstanceName", "Neat:Test:");
            // 关闭限流（额度拉满而非 Provider=Disabled）：
            // Disabled 会跳过策略注册，但 Controller 上 [EnableRateLimiting("StrictPolicy")] 为硬编码，
            // 中间件按名查策略会抛 "no such policy exists"。此处仅在测试宿主放大额度，策略仍注册、中间件仍走通。
            builder.UseSetting("RateLimitSettings:GlobalPermitLimit", "1000000");
            builder.UseSetting("RateLimitSettings:GlobalWindowSeconds", "60");
            foreach (var policy in new[] { "StrictPolicy", "SmsPolicy", "GeneralPolicy", "UploadPolicy", "ExternalCallbackPolicy", "OpenApiPerClient" })
            {
                builder.UseSetting($"RateLimitSettings:Policies:{policy}:PermitLimit", "1000000");
            }

            builder.ConfigureTestServices(services =>
            {
                // 补齐测试宿主（Local 环境）缺失的基线账号——SysUserSeeder 仅给 Development 播种弱口令账号，
                // 全新测试库会因此没有 superadmin/admin/auditor 等，导致全部登录用例失效（详见 TestBaselineSeeder）。
                services.AddScoped<IDataSeeder, TestBaselineSeeder>();

                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<AppDbContext>();

                services.AddScoped(sp =>
                {
                    // 有测试作用域时用当前测试的连接 + 事务；宿主启动播种等无作用域时用工厂自持连接（自动提交为基线）。
                    var (connection, transaction) = GetTestScope();
                    if (connection == null)
                    {
                        connection = GetStartupConnection();
                    }

                    var options = new DbContextOptionsBuilder<AppDbContext>()
                        .UseSqlServer(connection)
                        .Options;

                    var context = new AppDbContext(
                        options,
                        sp.GetRequiredService<IOptions<DbContextOption>>(),
                        sp.GetRequiredService<AuditInterceptor>());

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

        /// <summary>
        /// 开启一个测试作用域：把测试自持的连接与事务挂到工厂上，后续所有 Scoped <c>AppDbContext</c>
        /// （含 HTTP 请求管线内的）都会并入该事务，测试结束回滚即恢复基线。
        /// </summary>
        /// <param name="connection">测试自持连接</param>
        /// <param name="transaction">该连接上的外层事务</param>
        public void BeginTestScope(DbConnection connection, DbTransaction transaction)
        {
            lock (_testScopeLock)
            {
                if (_testConnection != null)
                {
                    // 集成测试串行执行；出现并存作用域说明并行被打开，此时隔离不再成立，必须显式失败而不是串数据。
                    throw new InvalidOperationException(
                        "检测到并发测试作用域：集成测试必须串行执行（见 IntegrationTests/AssemblyInfo.cs）。");
                }

                _testConnection = connection;
                _testTransaction = transaction;
            }
        }

        /// <summary>
        /// 结束测试作用域（回滚后调用）。
        /// </summary>
        public void EndTestScope()
        {
            lock (_testScopeLock)
            {
                _testConnection = null;
                _testTransaction = null;
            }
        }

        private (DbConnection? Connection, DbTransaction? Transaction) GetTestScope()
        {
            lock (_testScopeLock)
            {
                return (_testConnection, _testTransaction);
            }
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


