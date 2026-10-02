using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    public class NotifyTemplatesSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<NotifyTemplate>().AnyAsync())
            {
                return;
            }

            var data = new List<NotifyTemplate>
            {
                new() {
                    Id = 1,
                    Type = 2,
                    CallIndex = "usercode",
                    TemplateId = "usercode",
                    Title = "手机验证码",
                    Content = "{\"code\":\"{code}\",\"valid\":\"{valid}\"}",
                    IsSystem = 0
                },
                new() {
                    Id = 2,
                    Type = 1,
                    CallIndex = "usercode",
                    Title = "您的邮箱验证码",
                    Content = "您本次的邮箱验证码为{code}，{valid}分钟内有效。本邮件来自于{webname}，请勿回复！",
                    IsSystem = 0
                }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
