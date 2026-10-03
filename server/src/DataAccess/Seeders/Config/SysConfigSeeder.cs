using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    public class SysConfigSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<SysConfig>().AnyAsync())
            {
                return;
            }

            var data = new List<SysConfig>
            {
                new() { Id = 1, Type = "SiteBase", JsonData = "{\"WebName\":\"NEAT 底座\",\"WebUrl\":\"https://neatu.com\",\"WebVersion\":\"NEAT 1.0.0\",\"WebCompany\":\"NEAT\",\"WebAddress\":\"\",\"WebTel\":\"\",\"WebFax\":\"\",\"WebMail\":\"\",\"WebIcpRecord\":\"\",\"WebStatus\":0,\"WebCloseReason\":\"\"}" },
                new() { Id = 2, Type = "OrderConfig", JsonData = "{\"DistributionStatus\":0,\"DistributionType\":[0,1,2,3]}" },
                new() { Id = 3, Type = "AccountRegister", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1}" }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
