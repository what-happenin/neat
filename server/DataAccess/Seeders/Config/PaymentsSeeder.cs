using Microsoft.EntityFrameworkCore;
using DataAccess.Database;
using Domain.Enums.System;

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
                new() { Id = 1, Title = "线下", Type = PaymentType.Offline, SortOrder = 99, Status = EnableStatus.Enabled },
                new() { Id = 2, Title = "余额", Remark = "使用预存款扣款", Type = PaymentType.Balance, PayUrl = "/balancepay", SortOrder = 99, Status = EnableStatus.Enabled },
                new() { Id = 3, Title = "微信", Remark = "欢迎使用微信支付", Type = PaymentType.WeChat, PayUrl = "/wechatpay/", NotifyUrl = "/wechatpay/notify", SortOrder = 99, Status = EnableStatus.Enabled },
                new() { Id = 4, Title = "支付宝", Remark = "推荐使用支付宝支付", Type = PaymentType.Alipay, PayUrl = "/alipay/", NotifyUrl = "/alipay/notify", SortOrder = 99, Status = EnableStatus.Enabled }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
