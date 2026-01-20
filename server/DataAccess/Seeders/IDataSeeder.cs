using System.Threading.Tasks;
using DataAccess.Database;

namespace DataAccess.Seeders
{
    public interface IDataSeeder
    {
        // 优先级（越小越先执行，例如 基础数据=10, 业务数据=100）
        int Order { get; }
        
        // 环境限制（例如 "Development", "Production" 或 "All"）
        string Environment { get; }
        
        // 执行种子数据逻辑
        Task SeedAsync();
    }
}
