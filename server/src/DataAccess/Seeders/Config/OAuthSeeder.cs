using DataAccess.Database;
using Domain.Entities.OAuth;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seeders.Config
{
    /// <summary>
    /// 第三方登录默认配置种子（幂等）：
    /// 1. 系统设置 <c>OAuthLogin</c>：登录页总开关默认关闭；
    /// 2. <c>OAuthProvider</c> 补 github / google 两行（禁用 + 空凭据，由管理员在配置页填）。
    /// </summary>
    public class OAuthSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 12;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            await EnsureLoginSwitchAsync();
            await EnsureProvidersAsync();
            await _context.SaveChangesAsync();
        }

        private async Task EnsureLoginSwitchAsync()
        {
            var type = ConfigType.OAuthLogin.ToString();
            var exists = await _context.Set<SystemConfig>().IgnoreQueryFilters().AnyAsync(x => x.Type == type);
            if (exists)
            {
                return;
            }

            _context.Set<SystemConfig>().Add(new SystemConfig
            {
                Type = type,
                JsonData = "{\"LoginPageEnabled\":false}"
            });
        }

        private async Task EnsureProvidersAsync()
        {
            var providers = new (string Provider, string Title, int Sort)[]
            {
                ("github", "GitHub", 10),
                ("google", "Google", 11)
            };

            foreach (var item in providers)
            {
                var exists = await _context.Set<OAuthProviders>().IgnoreQueryFilters()
                    .AnyAsync(x => x.Provider == item.Provider && x.Type == "web");
                if (exists)
                {
                    continue;
                }

                _context.Set<OAuthProviders>().Add(new OAuthProviders
                {
                    Provider = item.Provider,
                    Type = "web",
                    Title = item.Title,
                    SortOrder = item.Sort,
                    Status = EnableStatus.Disabled
                });
            }
        }
    }
}
