using Core.Enums;
using DataAccess.Database;
using DataAccess.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 测试库来源与迁移。
    /// <para>
    /// 连接串优先取环境变量 <c>NEAT_TEST_DB</c>（可指向 docker-compose 的 neat-sqlserver），
    /// 否则回落本地 LocalDB 的 <c>Neat_Test</c> 库。迁移在进程内只执行一次。
    /// </para>
    /// <para>
    /// 为什么用真实 SQL Server 而非 InMemory：只有真实关系库支持事务回滚、迁移、外键约束，
    /// 以及 <c>AppDbContext</c> 上的数据权限全局查询过滤器——这些正是集成测试要验证的行为。
    /// </para>
    /// </summary>
    public static class TestDatabase
    {
        private static readonly Lazy<string> ConnectionStringLazy = new(BuildConnectionString);
        private static int _migrated;

        /// <summary>测试库连接串（已确保开启 MARS）。</summary>
        public static string ConnectionString => ConnectionStringLazy.Value;

        /// <summary>对测试库执行一次 EF 迁移（幂等，进程内仅首次生效）。</summary>
        public static void EnsureMigrated()
        {
            if (Interlocked.Exchange(ref _migrated, 1) == 1)
            {
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            var dbOptions = Options.Create(new DbContextOption
            {
                DBType = DBType.SqlServer,
                WriteConnection = ConnectionString
            });

            using var context = new AppDbContext(options, dbOptions, new AuditInterceptor());
            context.Database.Migrate();
        }

        private static string BuildConnectionString()
        {
            var fromEnv = Environment.GetEnvironmentVariable("NEAT_TEST_DB");
            var cs = string.IsNullOrWhiteSpace(fromEnv)
                ? "Server=(localdb)\\MSSQLLocalDB;Database=Neat_Test;Integrated Security=True;TrustServerCertificate=True;"
                : fromEnv;

            // 同一连接上会并存多个 Scoped DbContext，必须开启 MARS，避免"连接已有活动结果集"错误。
            if (!cs.Contains("MultipleActiveResultSets", StringComparison.OrdinalIgnoreCase))
            {
                cs = cs.TrimEnd(';') + ";MultipleActiveResultSets=True;";
            }

            return cs;
        }
    }
}


