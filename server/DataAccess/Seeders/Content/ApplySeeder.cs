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
    public class ApplySeeder : IDataSeeder
    {
        private readonly IDbContextFactory _contextFactory;

        public ApplySeeder(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public int Order => 102; // 在 ArticleSeeder (101) 之后执行
        
        /// <summary>
        /// 运行环境
        /// All: 所有环境
        /// Development: 开发环境
        /// Production: 生产环境
        /// Demo: 演示环境
        /// </summary>
        public string Environment => "Development";

        public async Task SeedAsync()
        {
            using var context = _contextFactory.CreateContext(WriteRoRead.Write);

            // 1. 广告位
            if (!await context.Set<Adverts>().AnyAsync())
            {
                await SeedAdvertsAsync(context);
            }

            // 2. 广告内容 (幻灯片)
            if (!await context.Set<AdvertBanners>().AnyAsync())
            {
                await SeedAdvertBannersAsync(context);
            }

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

            var banners = new List<AdvertBanners>();
            var baseImgUrl = "https://picsum.photos/1920/600?random=";

            // 生成 8 条幻灯片数据
            for (int i = 1; i <= 8; i++)
            {
                banners.Add(new AdvertBanners
                {
                    AdvertId = homeSlide.Id,
                    Title = $"首页精彩轮播图 - 第{i}期",
                    Content = $"这里是第 {i} 张轮播图的描述信息，展示了我们最新的产品动态。",
                    FilePath = $"{baseImgUrl}slide{i}",
                    LinkUrl = "#",
                    StartTime = DateTime.Now.AddDays(-1),
                    EndTime = DateTime.Now.AddYears(1),
                    SortId = i,
                    Status = 1, // 开启
                    AddBy = "seed",
                    AddTime = DateTime.Now
                });
            }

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
            var feedbacks = new List<Feedbacks>
            {
                new() 
                { 
                    SiteId = 1, 
                    Content = "系统界面非常简洁美观，使用体验很好！希望能增加更多自定义主题功能。", 
                    AddBy = "UserA", 
                    AddTime = DateTime.Now.AddDays(-5), 
                    ReplyContent = "感谢您的反馈，自定义主题功能已列入开发计划，敬请期待！", 
                    ReplyBy = "Admin", 
                    ReplyTime = DateTime.Now.AddDays(-4), 
                    Status = 1 
                },
                new() 
                { 
                    SiteId = 1, 
                    Content = "在移动端浏览文章时，偶尔会出现排版错乱的问题，请检查一下兼容性。", 
                    AddBy = "UserB", 
                    AddTime = DateTime.Now.AddDays(-3), 
                    ReplyContent = "收到，我们会尽快安排测试人员复现并修复该问题。", 
                    ReplyBy = "Admin", 
                    ReplyTime = DateTime.Now.AddDays(-2), 
                    Status = 1 
                },
                new() 
                { 
                    SiteId = 1, 
                    Content = "请问如何申请成为内容创作者？找不到入口。", 
                    AddBy = "UserC", 
                    AddTime = DateTime.Now.AddDays(-1), 
                    ReplyContent = "", 
                    ReplyBy = "", 
                    ReplyTime = null, 
                    Status = 0 // 未审核/未回复
                }
            };

            await context.Set<Feedbacks>().AddRangeAsync(feedbacks);
            await context.SaveChangesAsync();
        }
    }
}
