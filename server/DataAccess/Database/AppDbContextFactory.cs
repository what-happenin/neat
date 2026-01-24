using Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataAccess.Database
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            /*
            AppDbContext 有两个构造函数（一个用于依赖注入，一个用于多数据源手动创建），导致 EF Core 在设计时无法确定使用哪一个。 解决 ：我在 server/DataAccess/Database 目录下创建了 AppDbContextFactory.cs ，实现了 IDesignTimeDbContextFactory 接口。这明确告诉 EF Core 工具在设计时（如生成迁移）如何创建 AppDbContext 实例，从而解决了多构造函数歧义的问题。
            */
            
            // Build configuration
            var basePath = Directory.GetCurrentDirectory();
            // 如果当前目录没有 appsettings.json，尝试查找 server/Web 目录（适应从根目录运行迁移的情况）
            if (!File.Exists(Path.Combine(basePath, "appsettings.json")) &&
                Directory.Exists(Path.Combine(basePath, "server", "Web")))
            {
                basePath = Path.Combine(basePath, "server", "Web");
            }

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            // Get connection string
            var connectionString = configuration.GetSection("ConnectionStrings")["WriteConnection"];

            if (string.IsNullOrEmpty(connectionString))
            {
                 // Fallback for development environment
                 connectionString = "server=192.168.233.130,1433;Encrypt=False;uid=sa;pwd=123456;database=EDUA;TrustServerCertificate=true;";
            }

            // Use the constructor designed for manual configuration (DBType, connectionString, AuditInterceptor)
            return new AppDbContext(DBType.SqlServer, connectionString);
        }
    }
}
