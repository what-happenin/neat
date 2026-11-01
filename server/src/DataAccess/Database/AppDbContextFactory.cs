using Core.Enums;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DataAccess.Database
{
    /// <summary>
    /// 设计时 DbContext 工厂（供 dotnet ef 生成/执行迁移使用）
    /// </summary>
    /// <remarks>
    /// [L0 设计时设施]
    /// 1. AppDbContext 有多个构造函数，需由本工厂显式指定设计时实例化方式
    /// 2. 配置目录按"当前目录 → 向上查找 server/src/Web"定位，避免 dotnet ef 切换工作目录后读不到 appsettings
    /// 3. 取不到连接串时直接抛异常，禁止静默落到兜底库（历史上曾误建出 EDUA 库）
    /// </remarks>
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        /// <summary>
        /// 设计时配置根目录（相对仓库根）
        /// </summary>
        private const string WebProjectRelativePath = "server/src/Web";

        /// <summary>
        /// 设计时连接串环境变量（优先级低于 appsettings 中的 ConnectionStrings:DefaultConnection）
        /// </summary>
        private const string ConnectionEnvKey = "NEAT_DESIGNTIME_CONNECTION";

        /// <summary>
        /// 创建设计时使用的 AppDbContext
        /// </summary>
        /// <param name="args">命令行参数（未使用）</param>
        /// <returns>已配置连接串的 AppDbContext</returns>
        public AppDbContext CreateDbContext(string[] args)
        {
            var basePath = ResolveConfigPath();

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                // 本地运行库连接串一般放在 appsettings.Local.json（已被 .gitignore 忽略，加载顺序最后、会覆盖默认）
                .AddJsonFile("appsettings.Local.json", optional: true)
                .Build();

            var connectionString = configuration.GetSection("ConnectionStrings")["DefaultConnection"];
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = Environment.GetEnvironmentVariable(ConnectionEnvKey);
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"未找到设计时数据库连接串。请在 {Path.Combine(basePath, "appsettings.Local.json")} 配置 " +
                    $"ConnectionStrings:DefaultConnection，或设置环境变量 {ConnectionEnvKey}。");
            }

            return new AppDbContext(DBType.SqlServer, connectionString);
        }

        /// <summary>
        /// 定位 appsettings 所在目录：先取当前目录，再分别从当前目录与程序集目录向上查找 Web 项目目录
        /// </summary>
        /// <returns>包含 appsettings.json 的目录绝对路径</returns>
        private static string ResolveConfigPath()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            if (File.Exists(Path.Combine(currentDirectory, "appsettings.json")))
            {
                return currentDirectory;
            }

            var fromCurrent = FindWebProjectDirectory(new DirectoryInfo(currentDirectory));
            if (fromCurrent != null)
            {
                return fromCurrent;
            }

            var fromAssembly = FindWebProjectDirectory(new DirectoryInfo(AppContext.BaseDirectory));
            if (fromAssembly != null)
            {
                return fromAssembly;
            }

            // 兜底返回当前目录：后续会因取不到连接串而抛出明确异常，不会静默连错库
            return currentDirectory;
        }

        /// <summary>
        /// 从指定目录逐级向上查找含 appsettings.json 的 Web 项目目录
        /// </summary>
        /// <param name="start">起始目录</param>
        /// <returns>命中的目录路径，未命中返回 null</returns>
        private static string? FindWebProjectDirectory(DirectoryInfo? start)
        {
            var relativePath = WebProjectRelativePath.Replace('/', Path.DirectorySeparatorChar);

            for (var directory = start; directory != null; directory = directory.Parent)
            {
                var candidate = Path.Combine(directory.FullName, relativePath);
                if (File.Exists(Path.Combine(candidate, "appsettings.json")))
                {
                    return candidate;
                }
            }

            return null;
        }
    }
}
