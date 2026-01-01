using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Model.Entities.Article;
using DBFactory.Database;
using Common.Enums;

namespace DBFactory.Seeders
{
    public class ArticleSeeder : IDataSeeder
    {
        private readonly IDbContextFactory _contextFactory;

        public ArticleSeeder(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public int Order => 101; // 在 DemoDataSeeder (100) 之后执行
        
        /// <summary>
        /// 运行环境
        /// All: 所有环境
        /// Development: 开发环境
        /// Production: 生产环境 (通常不建议在生产环境自动播种演示数据)
        /// Demo: 演示环境
        /// </summary>
        public string Environment => "Development"; 

        public async Task SeedAsync()
        {
            using var context = _contextFactory.CreateContext(WriteRoRead.Write);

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
                new() { Title = "公司新闻", CallIndex = "company-news", ChannelId = 1, SiteId = 1, ParentId = 0, SortId = 99, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "行业动态", CallIndex = "industry-news", ChannelId = 1, SiteId = 1, ParentId = 0, SortId = 100, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                // 子分类
                new() { Title = "官方公告", CallIndex = "official-notices", ChannelId = 1, SiteId = 1, ParentId = 0, SortId = 101, Status = 0, AddBy = "seed", AddTime = DateTime.Now }, // 暂时先放一级，等插入后再更新ParentId，或者直接依赖ID顺序

                // 图片分享 (ChannelId=2)
                new() { Title = "团队建设", CallIndex = "team-building", ChannelId = 2, SiteId = 1, ParentId = 0, SortId = 99, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "办公环境", CallIndex = "office-env", ChannelId = 2, SiteId = 1, ParentId = 0, SortId = 100, Status = 0, AddBy = "seed", AddTime = DateTime.Now },

                // 视频中心 (ChannelId=3)
                new() { Title = "产品演示", CallIndex = "product-demo", ChannelId = 3, SiteId = 1, ParentId = 0, SortId = 99, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "视频教程", CallIndex = "tutorials", ChannelId = 3, SiteId = 1, ParentId = 0, SortId = 100, Status = 0, AddBy = "seed", AddTime = DateTime.Now },

                // 资源下载 (ChannelId=4)
                new() { Title = "常用软件", CallIndex = "software", ChannelId = 4, SiteId = 1, ParentId = 0, SortId = 99, Status = 0, AddBy = "seed", AddTime = DateTime.Now },
                new() { Title = "文档资料", CallIndex = "documents", ChannelId = 4, SiteId = 1, ParentId = 0, SortId = 100, Status = 0, AddBy = "seed", AddTime = DateTime.Now }
            };

            await context.Set<ArticleCategorys>().AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // 更新 "官方公告" 的 ParentId 为 "公司新闻" 的 ID
            var companyNews = await context.Set<ArticleCategorys>().FirstOrDefaultAsync(c => c.CallIndex == "company-news");
            var notices = await context.Set<ArticleCategorys>().FirstOrDefaultAsync(c => c.CallIndex == "official-notices");
            if (companyNews != null && notices != null)
            {
                notices.ParentId = companyNews.Id;
                context.Set<ArticleCategorys>().Update(notices);
                await context.SaveChangesAsync();
            }
        }

        private async Task SeedArticlesAsync(AppDbContext context)
        {
            var articles = new List<Articles>();
            var relations = new List<ArticleCategoryRelations>();
            var labelRelations = new List<ArticleLabelRelations>(); // 标签关联
            var albums = new List<ArticleAlbums>(); // 相册数据
            var rand = new Random();

            // 获取所有分类和标签
            var categories = await context.Set<ArticleCategorys>().ToListAsync();
            var hotLabel = await context.Set<ArticleLabels>().FirstOrDefaultAsync(l => l.Title == "热门");
            
            // 基础数据
            var channels = new[] { 1, 2, 3, 4 };
            var baseImgUrl = "https://picsum.photos/800/600?random=";
            var videoUrl = "https://media.w3.org/2010/05/sintel/trailer.mp4"; // 示例视频

            foreach (var channelId in channels)
            {
                // 该频道下的分类
                var channelCats = categories.Where(c => c.ChannelId == channelId).ToList();
                
                // 生成 5 条数据
                for (int i = 1; i <= 5; i++)
                {
                    // 为所有文章生成随机封面图，确保看起来完整
                    var hasImage = true; 
                    var currentImgUrl = $"{baseImgUrl}{channelId}{i}";
                    
                    var title = GetTitle(channelId, i);
                    var article = new Articles
                    {
                        SiteId = 1,
                        ChannelId = channelId,
                        CallIndex = $"article-{channelId}-{i}-{Guid.NewGuid().ToString("N")[..6]}",
                        Title = title,
                        Source = "本站原创",
                        Author = "Admin",
                        LinkUrl = "",
                        ImgUrl = currentImgUrl, 
                        VideoUrl = (channelId == 3) ? videoUrl : "", // 视频频道
                        SeoTitle = title,
                        SeoKeyword = "测试,文章,种子数据",
                        SeoDescription = $"{title} - 这是一个测试文章的描述信息。",
                        Zhaiyao = $"{title} - 这是内容摘要，用于列表页显示...",
                        Content = GetContent(title, i),
                        SortId = 99,
                        Click = rand.Next(100, 5000),
                        Status = 0, // 正常
                        IsComment = 1,
                        AddBy = "seed",
                        AddTime = DateTime.Now.AddDays(-rand.Next(1, 30)), // 过去30天内
                        UpdateBy = "seed",
                        UpdateTime = DateTime.Now
                    };

                    articles.Add(article);
                }
            }

            await context.Set<Articles>().AddRangeAsync(articles);
            await context.SaveChangesAsync();

            // 建立分类关联 和 相册数据
            foreach (var article in articles)
            {
                var channelCats = categories.Where(c => c.ChannelId == article.ChannelId).ToList();
                if (channelCats.Any())
                {
                    // 随机关联一个分类
                    var cat = channelCats[rand.Next(channelCats.Count)];
                    relations.Add(new ArticleCategoryRelations
                    {
                        ArticleId = article.Id,
                        CategoryId = cat.Id
                    });
                }

                // 为图片频道 (ChannelId=2) 或 随机文章生成相册数据 (8张)
                if (article.ChannelId == 2 || rand.Next(3) == 0)
                {
                    for (int j = 1; j <= 8; j++)
                    {
                        albums.Add(new ArticleAlbums
                        {
                            ArticleId = article.Id,
                            ThumbPath = $"{baseImgUrl}album-{article.Id}-{j}",
                            OriginalPath = $"{baseImgUrl}album-{article.Id}-{j}",
                            Remark = $"图片描述 {j}",
                            SortId = j,
                            AddTime = DateTime.Now
                        });
                    }
                }

                // 添加热门标签关联 (确保首页 Banner 能显示数据)
                // 假设 Banner 查询 labelId=1 (热门)
                if (hotLabel != null && (article.ChannelId == 1 || article.ChannelId == 2) && (article.SortId == 99 || rand.Next(2) == 0))
                {
                     // 这里简单处理：为每个频道的前几条或者随机几条添加标签
                     // 为了保证 banner 有数据，我们为每条都添加，或者随机添加
                     labelRelations.Add(new ArticleLabelRelations
                     {
                         ArticleId = article.Id,
                         LabelId = hotLabel.Id
                     });
                }
            }

            await context.Set<ArticleCategoryRelations>().AddRangeAsync(relations);
            await context.Set<ArticleLabelRelations>().AddRangeAsync(labelRelations);
            await context.Set<ArticleAlbums>().AddRangeAsync(albums);
            await context.SaveChangesAsync();
        }

        private string GetTitle(int channelId, int index)
        {
            if (index == 1) return "数字整理的艺术：如何利用CMS高效管理内容资源"; // 指定的一篇完整文章标题

            return channelId switch
            {
                1 => $"[新闻] 2025年度第{index}次重大会议纪要",
                2 => $"[图片] 精彩瞬间：团队建设活动第{index}季",
                3 => $"[视频] 产品核心功能演示 - 第{index}部分",
                4 => $"[下载] 常用工具包 v{index}.0.0",
                _ => $"测试文章标题 {index}"
            };
        }

        private string GetContent(string title, int index)
        {
            // 为第一篇文章生成特定的丰富内容
            if (index == 1)
            {
                return $@"
                    <p><strong>{title}</strong></p>
                    <p>在数字化转型的浪潮中，内容管理系统（CMS）已成为企业信息架构的核心。本文将深入探讨如何通过科学的“数字整理”方法论，提升内容资产的价值。</p>
                    
                    <h3>一、数字资产的分类与标签</h3>
                    <p>混乱的数据是负债，有序的数据是资产。通过建立多维度的分类体系（如文章分类、标签系统），我们可以快速定位和重用高价值内容。</p>
                    <p><img src=""https://picsum.photos/800/400?random=101"" alt=""数字资产分类图示"" style=""max-width:100%;"" /></p>
                    <p class=""image-caption"">图1：多维度内容分类架构示意图</p>

                    <h3>二、多媒体内容的融合呈现</h3>
                    <p>现代内容不再局限于纯文本。图片、视频、附件的有机结合，能显著提升用户的阅读体验。以下是我们的产品演示视频：</p>
                    <p>
                        <video controls=""controls"" width=""100%"" poster=""https://picsum.photos/800/400?random=102"">
                            <source src=""https://media.w3.org/2010/05/sintel/trailer.mp4"" type=""video/mp4"" />
                            您的浏览器不支持 HTML5 视频播放。
                        </video>
                    </p>
                    <p class=""video-caption"">视频1：CMS 多媒体管理功能演示</p>

                    <h3>三、可视化数据的力量</h3>
                    <p>通过数据看板，管理者可以实时掌握内容发布进度、用户访问热度等关键指标。良好的视觉呈现让数据会说话。</p>
                    <p><img src=""https://picsum.photos/800/400?random=103"" alt=""数据可视化看板"" style=""max-width:100%;"" /></p>
                    
                    <h3>四、团队协作与流程优化</h3>
                    <p>高效的数字整理离不开团队的协作。定义清晰的审稿流程、版本控制机制，是保证内容质量的关键。</p>
                    <p><img src=""https://picsum.photos/800/400?random=104"" alt=""团队协作流程"" style=""max-width:100%;"" /></p>

                    <h3>五、总结</h3>
                    <p>数字整理不是一蹴而就的工作，而是一个持续优化的过程。借助强大的 CMS 工具，我们能够让信息流动起来，创造更大的价值。</p>
                    <p>
                        <ul>
                            <li>关键点 1：建立标准化的分类体系</li>
                            <li>关键点 2：重视多媒体素材的管理</li>
                            <li>关键点 3：利用数据驱动内容优化</li>
                        </ul>
                    </p>
                ";
            }

            return $@"
                <p><strong>{title}</strong></p>
                <p>这是一篇自动生成的测试文章内容。</p>
                <p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.</p>
                <p>
                    <ul>
                        <li>测试点 1：内容显示是否正常</li>
                        <li>测试点 2：样式渲染是否正确</li>
                        <li>测试点 3：图片和视频是否加载</li>
                    </ul>
                </p>
                <p>更多详情请联系管理员。</p>
            ";
        }
    }
}
