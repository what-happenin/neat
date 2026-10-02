using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Member
{
    public class MemberGroupSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<MemberGroups>().AnyAsync())
            {
                return;
            }

            var data = new List<MemberGroups>
            {
                new() {
                    Id = 1,
                    Title = "普通会员",
                    Grade = 0,
                    Amount = 0,
                    Exp = 0,
                    IsUpgrade = 1,
                    IsDefault = 1,
                    Status = 0,
                    AddBy = "admin",
                    AddTime = DateTime.Parse("2024-04-01 00:00:00")
                }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
