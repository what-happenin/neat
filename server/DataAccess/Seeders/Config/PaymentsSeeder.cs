using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    public class PaymentsSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<Payments>().AnyAsync())
            {
                return;
            }

            var data = new List<Payments>
            {
                new() { Id = 1, Title = "线下", Type = 0, SortId = 99, Status = 0 },
                new() { Id = 2, Title = "余额", Remark = "使用预存款扣款", Type = 1, PayUrl = "/balancepay", SortId = 99, Status = 0 },
                new() { Id = 3, Title = "微信", Remark = "欢迎使用微信支付", Type = 2, PayUrl = "/wechatpay/", NotifyUrl = "/wechatpay/notify", SortId = 99, Status = 0 },
                new() { Id = 4, Title = "支付宝", Remark = "推荐使用支付宝支付", Type = 3, PayUrl = "/alipay/", NotifyUrl = "/alipay/notify", SortId = 99, Status = 0 }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
