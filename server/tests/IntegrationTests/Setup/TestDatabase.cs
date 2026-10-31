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
    /// 连接串优先取环境变量 <c>NEAT_TEST_DB</c>（CI 或多实例隔离时用），
    /// 否则回落**本机默认实例**的 <c>Neat_Test</c> 库（Windows 认证，免密码，不入库任何凭据）。
    /// 与开发库 <c>Neat</c> 同实例不同库，依靠“不同库名 + 每用例事务回滚”隔离。
    /// </para>
    /// <para>
    /// 想改用 LocalDB 或远端库：设 <c>NEAT_TEST_DB</c>（如
    /// <c>Server=(localdb)\\MSSQLLocalDB;Database=Neat_Test;Integrated Security=True</c>），无需改代码。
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

        /// <summary>
        /// 测试库连接串（已确保开启 MARS）。
        /// </summary>
        public static string ConnectionString => ConnectionStringLazy.Value;

        /// <summary>
        /// 对测试库执行一次 EF 迁移（幂等，进程内仅首次生效）。
        /// </summary>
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
                DefaultConnection = ConnectionString
            });

            using var context = new AppDbContext(options, dbOptions, new AuditInterceptor());
            EnsureSchemaNotStale(context);
            context.Database.Migrate();
        }

        /// <summary>
        /// 预检：测试库中记录的迁移必须仍存在于当前程序集。
        /// <para>
        /// 迁移历史被重建过（例如 <c>InitialCreate</c> 重新生成）时，旧测试库会出现"记录对不上、
        /// 但 EF 认为无需迁移"的错位，表现为一堆 <c>Invalid column name</c> 的迷惑错误；
        /// 这里提前给出可执行的处置建议。
        /// </para>
        /// </summary>
        private static void EnsureSchemaNotStale(AppDbContext context)
        {
            if (!context.Database.CanConnect())
            {
                return; // 新库：交给 Migrate 创建
            }

            var known = context.Database.GetMigrations().ToHashSet(StringComparer.OrdinalIgnoreCase);
            var unknown = context.Database.GetAppliedMigrations().Where(x => !known.Contains(x)).ToList();
            if (unknown.Count > 0)
            {
                throw new InvalidOperationException(
                    $"测试库结构过期：库中记录的迁移 [{string.Join(", ", unknown)}] 在当前程序集中已不存在。" +
                    $"请删除测试库（默认 {ConnectionString}）后重跑，让迁移全新执行一次。");
            }
        }

        private static string BuildConnectionString()
        {
            var fromEnv = Environment.GetEnvironmentVariable("NEAT_TEST_DB");
            var cs = string.IsNullOrWhiteSpace(fromEnv)
                ? "Server=localhost;Database=Neat_Test;Integrated Security=True;TrustServerCertificate=True;"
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


