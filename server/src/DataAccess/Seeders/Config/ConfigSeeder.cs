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
                new() { Id = 1, Type = "SiteBase", JsonData = "{\"WebName\":\"简序 · Neat\",\"WebUrl\":\"https://neatu.com\",\"WebVersion\":\"NEAT 1.0.0\",\"WebCompany\":\"NEAT\",\"WebAddress\":\"\",\"WebTel\":\"\",\"WebFax\":\"\",\"WebMail\":\"\",\"WebIcpRecord\":\"\",\"WebStatus\":0,\"WebCloseReason\":\"\"}" },
                new() { Id = 3, Type = "AccountRegister", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1}" }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
