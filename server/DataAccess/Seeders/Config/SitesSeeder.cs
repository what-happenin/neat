using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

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
                    Title = "简序 · Neat - 数字资产智能整理工作台",
                    IsDefault = 1,
                    Company = "简序科技",
                    Address = "",
                    Tel = "",
                    Email = "support@neat.tools",
                    Crod = "浙ICP备18047156号",
                    Copyright = "版权所有 © 2024-2026 简序 · Neat. All Rights Reserved. 浙公网安备33070202666835号",
                    SeoTitle = "简序 · Neat - 数字资产智能整理,数据清洗,文件整理,知识体系构建",
                    SeoKeyword = "简序,Neat,数据整理,数据清洗,Excel处理,AI数据分析,数字资产管理",
                    SeoDescription = "简序（Neat）是一个将杂乱数据与非结构化内容，轻松整理为清晰、有序、可复用结构的轻量整理工具。",
                    SortId = 99,
                    AddBy = "admin",
                    AddTime = DateTime.Parse("2024-04-01 09:30:54")
                }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
