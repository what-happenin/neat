using Microsoft.EntityFrameworkCore;
using DataAccess.Database;
using Domain.Enums.System;

namespace DataAccess.Seeders.Config
{
    public class SitesSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 2;
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<Sites>().AnyAsync())
            {
                return;
            }

            var data = new List<Sites>
            {
                new() {
                    Id = 1,
                    Name = "default",
                    DirPath = "main",
                    Title = "NEAT 底座 - 默认站点",
                    IsDefault = true,
                    Company = "NEAT",
                    Address = "",
                    Tel = "",
                    Email = "",
                    IcpRecord = "",
                    Copyright = "版权所有 © 2024-2026 NEAT. All Rights Reserved.",
                    SeoTitle = "NEAT 底座 - 默认站点",
                    SeoKeyword = "NEAT,底座,管理系统",
                    SeoDescription = "NEAT 底座默认站点配置，可在后台系统设置中按需修改。",
                    SortOrder = 99,
                    Status = EnableStatus.Enabled,
                    CreatedBy = "admin",
                    CreatedTime = DateTime.Parse("2024-04-01 09:30:54")
                }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
