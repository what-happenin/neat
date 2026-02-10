using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Article;
using DataAccess.Database;
using Core.Enums;

namespace DataAccess.Seeders.Content
{
    public class ArticleSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 101; // 在 DemoDataSeeder (100) 之后执行
        
        /// <summary>
        /// 运行环境
        /// All: 所有环境
        /// Development: 开发环境
        /// Production: 生产环境 (通常不建议在生产环境自动播种演示数据)
        /// Demo: 演示环境
        /// </summary>
        public string Environment => "All"; 

        public async Task SeedAsync()
        {
            var context = _context;

            // 1. 文章标签
            if (!await context.Set<ArticleLabels>().AnyAsync())
            {
                await SeedLabelsAsync(context);
            }

            // 2. 文章分类
            if (!await context.Set<ArticleCategorys>().AnyAsync())
            {
                await SeedCategoriesAsync(context);
            }

            // 3. 文章数据
            if (!await context.Set<Articles>().AnyAsync())
            {
                await SeedArticlesAsync(context);
            }
        }

        private async Task SeedLabelsAsync(AppDbContext context)
        {
            var labels = new List<ArticleLabels>
            {
                new() { Title = "热门", SortId = 99, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "推荐", SortId = 100, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "置顶", SortId = 101, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "最新", SortId = 102, Status = 0, AddBy = "seed", AddTime = DateTime.Now }
            };

            await context.Set<ArticleLabels>().AddRangeAsync(labels);
            await context.SaveChangesAsync();
        }

        private async Task SeedCategoriesAsync(AppDbContext context)
        {
            var categories = new List<ArticleCategorys>
            {
                // 新闻资讯 (ChannelId=1)
                new() { Title = "公司新闻", CallIndex = "company-news", ChannelId = 1, SiteId = 1, ParentId = 0, SortId = 1, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "行业动态", CallIndex = "industry-news", ChannelId = 1, SiteId = 1, ParentId = 0, SortId = 2, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                
                // 产品中心 (ChannelId=2) - 原图片分享
                new() { Title = "核心产品", CallIndex = "products", ChannelId = 2, SiteId = 1, ParentId = 0, SortId = 1, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "解决方案", CallIndex = "solutions", ChannelId = 2, SiteId = 1, ParentId = 0, SortId = 2, Status = 0, AddBy = "seed", AddTime = DateTime.Now },

                // 技术支持 (ChannelId=3) - 原视频中心
                new() { Title = "常见问题", CallIndex = "faq", ChannelId = 3, SiteId = 1, ParentId = 0, SortId = 1, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "操作指南", CallIndex = "guide", ChannelId = 3, SiteId = 1, ParentId = 0, SortId = 2, Status = 0, AddBy = "seed", AddTime = DateTime.Now },

                // 资源下载 (ChannelId=4)
                new() { Title = "常用软件", CallIndex = "software", ChannelId = 4, SiteId = 1, ParentId = 0, SortId = 1, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "文档资料", CallIndex = "documents", ChannelId = 4, SiteId = 1, ParentId = 0, SortId = 2, Status = 0, AddBy = "seed", AddTime = DateTime.Now }
            };

            await context.Set<ArticleCategorys>().AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        private async Task SeedArticlesAsync(AppDbContext context)
        {
            var articles = new List<Articles>();
            var relations = new List<ArticleCategoryRelations>();
            var labelRelations = new List<ArticleLabelRelations>();
            
            // 获取分类和标签
            var categories = await context.Set<ArticleCategorys>().ToListAsync();
            var topLabel = await context.Set<ArticleLabels>().FirstOrDefaultAsync(l => l.Title == "置顶");

            // 1. 欢迎文章
            var welcomeArticle = new Articles
            {
                SiteId = 1, ChannelId = 1, CallIndex = "welcome-to-neat",
                Title = "欢迎使用简序内容管理系统",
                Source = "官方", Author = "Admin",
                ImgUrl = "", // 留空
                SeoTitle = "欢迎使用简序", SeoKeyword = "简序,CMS", SeoDescription = "简序内容管理系统正式上线。",
                Zhaiyao = "简序内容管理系统是一款高效、灵活的内容管理平台...",
                Content = "<p>欢迎使用简序内容管理系统！这是一个专为企业打造的高效内容管理平台。</p><p>您可以在后台轻松管理文章、产品、图片和视频等内容。</p>",
                SortId = 99, Click = 100, Status = 0, IsComment = 0,
                AddBy = "seed", AddTime = DateTime.Now, UpdateBy = "seed", UpdateTime = DateTime.Now
            };
            articles.Add(welcomeArticle);

            await context.Set<Articles>().AddRangeAsync(articles);
            await context.SaveChangesAsync();

            // 关联分类 (公司新闻)
            var newsCat = categories.FirstOrDefault(c => c.CallIndex == "company-news");
            if (newsCat != null)
            {
                relations.Add(new ArticleCategoryRelations { ArticleId = welcomeArticle.Id, CategoryId = newsCat.Id });
            }
            // 关联标签
            if (topLabel != null)
            {
                labelRelations.Add(new ArticleLabelRelations { ArticleId = welcomeArticle.Id, LabelId = topLabel.Id });
            }

            await context.Set<ArticleCategoryRelations>().AddRangeAsync(relations);
            await context.Set<ArticleLabelRelations>().AddRangeAsync(labelRelations);
            await context.SaveChangesAsync();
        }

    }
}
