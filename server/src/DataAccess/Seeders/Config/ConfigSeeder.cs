using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    public class ConfigSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<SystemConfig>().AnyAsync())
            {
                return;
            }

            var data = new List<SystemConfig>
            {
                new() { Id = 1, Type = "SiteBase", JsonData = "{\"WebName\":\"简序 · Neat\",\"WebUrl\":\"https://neatu.cn\",\"WebVersion\":\"NEAT 1.0.0\",\"WebCompany\":\"NEAT\",\"WebAddress\":\"\",\"WebTel\":\"\",\"WebFax\":\"\",\"WebMail\":\"\",\"WebIcpRecord\":\"\",\"WebStatus\":0,\"WebCloseReason\":\"\",\"SeoTitle\":\"简序 · Neat\",\"SeoKeywords\":\"Neat,管理平台\",\"SeoDescription\":\"简序 Neat 一体化管理平台\"}" },
                new() { Id = 3, Type = "AccountRegister", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1}" },
                // 安全策略（含全局默认密码与强制首次改密开关）：与 SysUserSeeder 基线账号密码保持一致，避免"种子只种账号、忘种配置"
                new() { Id = 4, Type = "SecurityPolicy", JsonData = "{\"PasswordComplexityLevel\":\"MEDIUM\",\"MaxFailedAttempts\":5,\"LockMinutes\":15,\"MaxSessions\":20,\"DefaultPassword\":\"Qwe!23\",\"EnableForcePasswordChange\":true}" }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
