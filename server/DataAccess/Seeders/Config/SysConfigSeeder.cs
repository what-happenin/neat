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
                new() { Id = 1, Type = "SysConfig", JsonData = "{\"WebName\":\"简序 · Neat - 数字资产智能整理\",\"WebCompany\":\"简序科技\",\"WebAddress\":\"\"}" },
                new() { Id = 2, Type = "OrderConfig", JsonData = "{\"DistributionStatus\":0,\"DistributionType\":[0,1,2,3]}" },
                new() { Id = 3, Type = "MemberConfig", JsonData = "{\"RegStatus\":0,\"RegVerify\":0,\"RegMsgStatus\":1}" }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
