using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Apply;
using DataAccess.Database;
using Core.Enums;

namespace DataAccess.Seeders.Content
{
    public class ApplySeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 102; // 在 ArticleSeeder (101) 之后执行
        
        /// <summary>
        /// 运行环境
        /// All: 所有环境
        /// Development: 开发环境
        /// Production: 生产环境
        /// Demo: 演示环境
        /// </summary>
        public string Environment => "All";

        public async Task SeedAsync()
        {
            var context = _context;

            // 1. 广告位
            if (!await context.Set<Adverts>().AnyAsync())
            {
                await SeedAdvertsAsync(context);
            }

            // 2. 广告内容 (幻灯片) - 增量检查
            await SeedAdvertBannersAsync(context);

            // 3. 友情链接
            if (!await context.Set<Links>().AnyAsync())
            {
                await SeedLinksAsync(context);
            }

            // 4. 留言反馈
            if (!await context.Set<Feedbacks>().AnyAsync())
            {
                await SeedFeedbacksAsync(context);
            }
        }

        private async Task SeedAdvertsAsync(AppDbContext context)
        {
            var adverts = new List<Adverts>
            {
                new() { SiteId = 1, CallIndex = "home", Title = "首页幻灯片", SortId = 1, AddBy = "seed", AddTime = DateTime.Now },
                new() { SiteId = 1, CallIndex = "sidebar-ad", Title = "侧边栏广告", SortId = 2, AddBy = "seed", AddTime = DateTime.Now },
                new() { SiteId = 1, CallIndex = "bottom-ad", Title = "底部横幅", SortId = 3, AddBy = "seed", AddTime = DateTime.Now }
            };

            await context.Set<Adverts>().AddRangeAsync(adverts);
            await context.SaveChangesAsync();
        }

        private async Task SeedAdvertBannersAsync(AppDbContext context)
        {
            // 获取首页幻灯片广告位
            var homeSlide = await context.Set<Adverts>().FirstOrDefaultAsync(a => a.CallIndex == "home");
            if (homeSlide == null) return;

            // 检查是否已存在欢迎 Banner
            if (await context.Set<AdvertBanners>().AnyAsync(b => b.AdvertId == homeSlide.Id && b.Title == "欢迎访问简序内容管理系统")) return;

            var banners = new List<AdvertBanners>();

            // 生成 1 条幻灯片数据
            banners.Add(new AdvertBanners
            {
                AdvertId = homeSlide.Id,
                Title = "欢迎访问简序内容管理系统",
                Content = "高效、灵活、安全的企业级内容管理平台",
                FilePath = "https://placehold.co/1920x600/2E8B57/FFFFFF.png?text=Neat+CMS+Banner", // 使用演示占位图
                LinkUrl = "#",
                StartTime = DateTime.Now.AddDays(-1),
                EndTime = DateTime.Now.AddYears(10),
                SortId = 1,
                Status = 1, // 开启
                AddBy = "seed",
                AddTime = DateTime.Now
            });

            await context.Set<AdvertBanners>().AddRangeAsync(banners);
            await context.SaveChangesAsync();
        }

        private async Task SeedLinksAsync(AppDbContext context)
        {
            var links = new List<Links>
            {
                new() { SiteId = 1, Title = "百度", SiteUrl = "https://www.baidu.com", LogoUrl = "https://www.baidu.com/favicon.ico", SortId = 1, IsRecom = 1, Status = 1, AddTime = DateTime.Now },
                new() { SiteId = 1, Title = "微软", SiteUrl = "https://www.microsoft.com", LogoUrl = "https://www.microsoft.com/favicon.ico", SortId = 2, IsRecom = 1, Status = 1, AddTime = DateTime.Now },
                new() { SiteId = 1, Title = "GitHub", SiteUrl = "https://github.com", LogoUrl = "https://github.com/favicon.ico", SortId = 3, IsRecom = 1, Status = 1, AddTime = DateTime.Now },
                new() { SiteId = 1, Title = "StackOverflow", SiteUrl = "https://stackoverflow.com", LogoUrl = "https://stackoverflow.com/favicon.ico", SortId = 4, IsRecom = 0, Status = 1, AddTime = DateTime.Now },
                new() { SiteId = 1, Title = "Vue.js", SiteUrl = "https://vuejs.org", LogoUrl = "https://vuejs.org/images/logo.png", SortId = 5, IsRecom = 0, Status = 1, AddTime = DateTime.Now }
            };

            await context.Set<Links>().AddRangeAsync(links);
            await context.SaveChangesAsync();
        }

        private async Task SeedFeedbacksAsync(AppDbContext context)
        {
            // 生产环境不生成模拟留言
            await Task.CompletedTask;
        }
    }
}
