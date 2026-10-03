using Core.Constants;
using Core.Exceptions;
using Contracts;
using DataAccess.Database;
using Microsoft.EntityFrameworkCore;

namespace Services.Modules.Article
{
    /// <summary>
    /// 内容域的频道菜单同步实现
    /// </summary>
    /// <remarks>
    /// 内容频道（新闻/图集/下载等）创建或改名时，把对应的内容管理菜单挂到站点菜单下。
    /// 这段逻辑原本内嵌在系统内核的 <c>SiteChannelService</c> 里，抽取到这里是为了让
    /// 系统内核不再引用内容域的权限码，可以与内容模块各自独立发布。
    /// </remarks>
    public class ArticleChannelMenuProvisionService(
        AppDbContext context, IManagerMenuService navigationService) : IChannelMenuProvisioner
    {
        private readonly AppDbContext _context = context;
        private readonly IManagerMenuService _navigationService = navigationService;

        /// <inheritdoc />
        public async Task ProvisionAsync(SiteChannels channel)
        {
            //查找站点菜单
            var siteMenu = await _navigationService.QueryBySiteIdAsync(channel.SiteId)
                ?? throw new ResponseException("站点菜单不存在或已删除");

            //定义频道菜单模板，并按层级写入
            var templates = GetChannelMenuTemplates();
            await AddNavigationAsync(templates, channel, siteMenu.Name ?? string.Empty, siteMenu.Id, 0);
            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task SyncAsync(SiteChannels channel)
        {
            //查找站点菜单
            var siteMenu = await _navigationService.QueryBySiteIdAsync(channel.SiteId)
                ?? throw new ResponseException("站点菜单不存在或已删除");

            //同步菜单显示名
            var navModel = await _context.Set<ManagerMenus>()
                .FirstOrDefaultAsync(x => x.ParentId == siteMenu.Id && x.ChannelId == channel.Id);
            if (navModel != null)
            {
                navModel.Name = channel.Title ?? string.Empty;
                _context.Set<ManagerMenus>().Update(navModel);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 迭代添加导航菜单
        /// </summary>
        private async Task AddNavigationAsync(List<ChannelMenuTemplate> modelData, SiteChannels channelModel,
            string navParentName, int navParentId, int modelParentId)
        {
            var models = modelData.Where(x => x.ParentId == modelParentId).OrderBy(x => x.SortOrder);
            foreach (var modelt in models)
            {
                var navModel = new ManagerMenus
                {
                    ParentId = navParentId,
                    ChannelId = channelModel.Id,
                    Code = $"{navParentName}_{channelModel.Name}_{modelt.Name}",
                    Name = (modelParentId == 0 ? channelModel.Title : modelt.Title) ?? string.Empty,
                    SubTitle = modelt.SubTitle,
                    Icon = modelt.IconUrl,
                    LinkUrl = modelt.LinkUrl,
                    SortOrder = modelt.SortOrder,
                    IsSystem = true,
                    // 权限标识统一为「小写 + 冒号」规范：这里存基础读取权限模板，
                    // 由 ManagerMenuService 结合菜单的 ChannelId 解析为具体权限（如 article:channel_1:view）。
                    Permission = ResolveBasePermission(modelt.Controller),
                    Resource = modelt.Resource,
                    CreatedBy = channelModel.CreatedBy
                };
                await _context.Set<ManagerMenus>().AddAsync(navModel);
                await _context.SaveChangesAsync();
                await AddNavigationAsync(modelData, channelModel, navParentName, navModel.Id, modelt.Id);
            }
        }

        /// <summary>
        /// 把频道菜单模板的 Controller 名映射为「基础读取权限」（新权限码规范，含 {channelId} 占位符）。
        /// 控制器侧使用同一组常量（见 <c>Permissions.Article</c>），保证菜单权限与接口权限一一对应。
        /// </summary>
        private static string ResolveBasePermission(string? controller)
        {
            return controller switch
            {
                "Article" => Permissions.Article.Dynamic.View,
                "ArticleCategory" => Permissions.Article.Category.View,
                "ArticleLabel" => Permissions.Article.Label.View,
                "ArticleComment" => Permissions.Article.Comment.View,
                "ArticleContribute" => Permissions.Article.Contribute.View,
                _ => throw new ResponseException($"未知的频道菜单权限资源[{controller}]，请同步更新权限码映射")
            };
        }

        private static List<ChannelMenuTemplate> GetChannelMenuTemplates()
        {
            return new List<ChannelMenuTemplate>
            {
                new() { Id = 1, ParentId = 0, Name = "manage", Controller = "Article", Resource = "Show", SortOrder = 99 },
                new() { Id = 2, ParentId = 1, Name = "article", Title = "内容管理", LinkUrl = "/article/list", Controller = "Article", Resource = "Show,View,Add,Edit,Audit,Delete", SortOrder = 99 },
                new() { Id = 3, ParentId = 1, Name = "category", Title = "栏目类别", LinkUrl = "/article/category/list", Controller = "ArticleCategory", Resource = "Show,View,Add,Edit,Delete", SortOrder = 101 },
                new() { Id = 5, ParentId = 1, Name = "label", Title = "标签管理", LinkUrl = "/article/label/list", Controller = "ArticleLabel", Resource = "Show,View,Add,Edit,Delete", SortOrder = 105 },
                new() { Id = 6, ParentId = 1, Name = "comment", Title = "评论管理", LinkUrl = "/article/comment/list", Controller = "ArticleComment", Resource = "Show,View,Add,Edit,Delete", SortOrder = 107 },
                new() { Id = 7, ParentId = 1, Name = "contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", Controller = "ArticleContribute", Resource = "Show,View,Add,Edit,Delete", SortOrder = 109 }
            };
        }

        private sealed class ChannelMenuTemplate
        {
            public int Id { get; set; }
            public int ParentId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Title { get; set; }
            public string? SubTitle { get; set; }
            public string? IconUrl { get; set; }
            public string? LinkUrl { get; set; }
            public string? Controller { get; set; }
            public string? Resource { get; set; }
            public int SortOrder { get; set; }
        }
    }
}
