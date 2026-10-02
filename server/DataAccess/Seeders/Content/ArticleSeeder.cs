using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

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

            // 3. 文章数据 (改为增量检查)
            await SeedArticlesAsync(context);
        }

        private async Task SeedLabelsAsync(AppDbContext context)
        {
            if (await context.Set<ArticleLabels>().AnyAsync())
            {
                return;
            }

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
            if (await context.Set<ArticleCategorys>().AnyAsync())
            {
                return;
            }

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
            var relations = new List<ArticleCategoryRelations>();
            var labelRelations = new List<ArticleLabelRelations>();

            // 获取分类和标签
            var categories = await context.Set<ArticleCategorys>().ToListAsync();
            var topLabel = await context.Set<ArticleLabels>().FirstOrDefaultAsync(l => l.Title == "置顶");

            // 1. 欢迎文章 (封面图使用 placehold.co 生成)
            if (!await context.Set<Articles>().AnyAsync(a => a.CallIndex == "welcome-to-neat"))
            {
                var welcomeArticle = new Articles
                {
                    SiteId = 1,
                    ChannelId = 1,
                    CallIndex = "welcome-to-neat",
                    Title = "欢迎使用简序内容管理系统",
                    Source = "官方",
                    Author = "Admin",
                    // 绿色主题封面 (800x400)
                    ImgUrl = "https://placehold.co/800x400/2E8B57/FFFFFF.png?text=Hello+Neat",
                    SeoTitle = "欢迎使用简序",
                    SeoKeyword = "简序,CMS",
                    SeoDescription = "简序内容管理系统正式上线。",
                    Zhaiyao = "简序内容管理系统是一款高效、灵活的内容管理平台，致力于让数据回归有序。",
                    Content = @"
                        <p>欢迎使用简序（Neat）内容管理系统！这是一个专为企业打造的高效内容管理平台。</p>
                        <h3>核心特性</h3>
                        <ul>
                            <li><strong>智能整理 (Smart Refine)</strong>: 快速将非结构化文件清洗为标准数据。</li>
                            <li><strong>结构化管理</strong>: 灵活的分类与元数据管理。</li>
                            <li><strong>多端协同</strong>: 完美适配 PC 与移动端操作。</li>
                        </ul>
                        <p><img src='https://placehold.co/800x400/2E8B57/FFFFFF.png?text=Neat+Dashboard' alt='Dashboard' /></p>
                        <p>您可以在后台轻松管理文章、产品、图片和视频等内容。</p>",
                    SortId = 99,
                    Click = 100,
                    Status = 0,
                    IsComment = 0,
                    AddBy = "seed",
                    AddTime = DateTime.Now,
                    UpdateBy = "seed",
                    UpdateTime = DateTime.Now
                };

                await context.Set<Articles>().AddAsync(welcomeArticle);
                await context.SaveChangesAsync(); // 保存以获取 ID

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
            }

            // 2. 生成一些占位文章 (每个分类1篇，确保页面有内容)
            var sampleTitles = new Dictionary<string, (string Title, string Text)>
            {
                { "industry-news", ("2025年企业数字化转型趋势分析", "Digital+Trends") },
                { "products", ("Neat CMS 核心版 v1.0 功能概览", "Neat+Core") },
                { "solutions", ("中小企业官网建设一站式解决方案", "Solutions") },
                { "faq", ("如何快速部署和配置系统？", "FAQ") },
                { "guide", ("初次使用指南：从登录到发布文章", "Guide") },
                { "software", ("Neat 客户端工具 v1.0", "Client+Tool") },
                { "documents", ("用户操作手册.pdf", "Manual") }
            };

            foreach (var kvp in sampleTitles)
            {
                var callIndex = $"{kvp.Key}-sample";
                if (await context.Set<Articles>().AnyAsync(a => a.CallIndex == callIndex))
                {
                    continue;
                }

                var cat = categories.FirstOrDefault(c => c.CallIndex == kvp.Key);
                if (cat != null)
                {
                    var art = new Articles
                    {
                        SiteId = 1,
                        ChannelId = cat.ChannelId,
                        CallIndex = callIndex,
                        Title = kvp.Value.Title,
                        Source = "简序",
                        Author = "Admin",
                        // 根据标题生成对应的占位图
                        ImgUrl = $"https://placehold.co/600x400/2E8B57/FFFFFF.png?text={kvp.Value.Text}",
                        SeoTitle = kvp.Value.Title,
                        SeoKeyword = "测试,样例",
                        SeoDescription = "这是一个系统自动生成的演示数据。",
                        Zhaiyao = "这是一篇示例内容，用于展示分类下的列表效果...",
                        Content = $@"
                            <p><strong>{kvp.Value.Title}</strong></p>
                            <p>这是属于【{cat.Title}】分类的示例内容。</p>
                            <p><img src='https://placehold.co/800x400/eeeeee/333333.png?text={kvp.Value.Text}+Detail' alt='Detail' /></p>
                            <p>您可以在后台编辑或删除此文章。</p>",
                        SortId = 0,
                        Click = 0,
                        Status = 0,
                        IsComment = 0,
                        AddBy = "seed",
                        AddTime = DateTime.Now,
                        UpdateBy = "seed",
                        UpdateTime = DateTime.Now
                    };

                    await context.Set<Articles>().AddAsync(art);
                    await context.SaveChangesAsync();

                    relations.Add(new ArticleCategoryRelations { ArticleId = art.Id, CategoryId = cat.Id });
                }
            }

            if (relations.Any() || labelRelations.Any())
            {
                if (relations.Any())
                {
                    await context.Set<ArticleCategoryRelations>().AddRangeAsync(relations);
                }

                if (labelRelations.Any())
                {
                    await context.Set<ArticleLabelRelations>().AddRangeAsync(labelRelations);
                }

                await context.SaveChangesAsync();
            }
        }

    }
}
