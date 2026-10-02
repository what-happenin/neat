using AutoMapper;
using Core.Constants;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;
using Domain.Entities;
using Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Services;

namespace Services.System
{
    /// <summary>
    /// 站点频道接口实现
    /// </summary>
    public class SiteChannelService(AppDbContext context, ICacheService cacheService,
        IManagerMenuService navigationService, IUserService userService, IMapper mapper)
        : BaseService(context, cacheService), ISiteChannelService
    {
        private readonly IManagerMenuService _navigationService = navigationService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 添加频道(含菜单导航)
        /// </summary>
        public async Task<SiteChannels> AddAsync(SiteChannelsEditDto modelDto)
        {
            //连接数据库

            if (modelDto.Name == null)
            {
                throw new ResponseException($"频道英文名称不能为空");
            }
            //检查频道名称是否重复(同一点站点频道名不能重复)
            if (await _context.Set<SiteChannels>().FirstOrDefaultAsync(
                x => x.SiteId == modelDto.SiteId
                && x.Name != null
                && x.Name.ToLower().Equals(modelDto.Name.ToLower())) != null)
            {
                throw new ResponseException($"频道名称[{modelDto.Name}]已重复", ErrorCode.RepeatField);
            }
            //检查站点信息是否正确
            if (await _context.Set<Sites>().FirstOrDefaultAsync(x => x.Id == modelDto.SiteId) == null)
            {
                throw new ResponseException($"站点不存在或已删除");
            }
            //联合查询站点菜单
            var navModel = await _navigationService.QueryBySiteIdAsync(modelDto.SiteId)
                ?? throw new ResponseException("站点菜单不存在或已删除");

            // 定义频道菜单模板 (原 ManagerMenuModels 数据)
            var modelList = GetChannelMenuTemplates();

            //映射成实体
            var model = _mapper.Map<SiteChannels>(modelDto);
            model.AddBy = _userService.GetUserName();
            model.AddTime = DateTime.Now;

            //开启事务
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    //1.添加频道
                    await _context.Set<SiteChannels>().AddAsync(model);
                    await this.SaveAsync();
                    //2.查找菜单模型，添加相应的导航
                    await AddNavigation(modelList, model, navModel.Name ?? string.Empty, navModel.Id, 0);
                    //提交事务
                    await transaction.CommitAsync();
                }
                catch
                {
                    //回滚事务
                    await transaction.RollbackAsync();
                    throw new ResponseException("保存频道时发生意外错误");
                }
            }

            //删除频道和菜单缓存
            await this.RemoveCacheAsync<SiteChannels>();
            await this.RemoveCacheAsync<ManagerMenus>();

            return model;
        }

        /// <summary>
        /// 修改一条记录
        /// </summary>
        public async Task<bool> UpdateAsync(int id, SiteChannelsEditDto modelDto)
        {
            //连接数据库

            //检查数据是否存在
            var model = await _context.Set<SiteChannels>().Include(x => x.Fields).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new ResponseException($"数据不存在或已删除");

            //频道名称不可更改
            if (model.Name != modelDto.Name)
            {
                throw new ResponseException($"频道名称不可更改", ErrorCode.ParamError);
            }
            //所属站点不可更改
            if (model.SiteId != modelDto.SiteId)
            {
                throw new ResponseException($"所属站点不可更改", ErrorCode.ParamError);
            }
            //联合查询站点菜单
            var siteNavModel = await _navigationService.QueryBySiteIdAsync(modelDto.SiteId)
                ?? throw new ResponseException("站点菜单不存在或已删除");

            //修改菜单
            var navModel = await _context.Set<ManagerMenus>()
                .FirstOrDefaultAsync(x => x.ParentId == siteNavModel.Id && x.ChannelId == model.Id);
            if (navModel != null)
            {
                navModel.Name = modelDto.Title ?? string.Empty;
                _context.Set<ManagerMenus>().Update(navModel);
            }
            //将DTO映射到源数据,修改站点信息
            _mapper.Map(modelDto, model);
            _context.Set<SiteChannels>().Update(model);
            //保存到数据库
            var result = await this.SaveAsync();

            //删除频道和菜单缓存
            if (result)
            {
                await this.RemoveCacheAsync<SiteChannels>(true);
                await this.RemoveCacheAsync<ManagerMenus>(true);
            }

            return result;
        }

        /// <summary>
        /// 删除频道(含扩展字段及菜单)
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<SiteChannels, bool>> funcWhere)
        {
            //连接数据库

            var list = await _context.Set<SiteChannels>()
                .Include(x => x.Fields).Where(funcWhere).ToListAsync();
            if (list == null)
            {
                return false;
            }

            foreach (var modelt in list)
            {
                //删除菜单
                var navModel = await _context.Set<ManagerMenus>().FirstOrDefaultAsync(x => x.ChannelId == modelt.Id);
                if (navModel != null)
                {
                    _context.Set<ManagerMenus>().Remove(navModel);
                }
                //加入追踪列表
                _context.Set<SiteChannels>().Attach(modelt);
            }
            //删除频道
            _context.Set<SiteChannels>().RemoveRange(list);
            //一次保存到数据库
            var result = await this.SaveAsync();

            //删除频道和菜单缓存
            if (result)
            {
                await this.RemoveCacheAsync<SiteChannels>(true);
                await this.RemoveCacheAsync<ManagerMenus>(true);
            }

            return result;
        }

        /// <summary>
        /// 迭代添加导航菜单(私有方法)
        /// </summary>
        private async Task AddNavigation(IEnumerable<ChannelMenuTemplate> modelData, SiteChannels channelModel,
            string navParentName, int navParentId, int modelParentId)
        {
            if (_context == null)
            {
                throw new ResponseException($"请选连接数据库");
            }
            ManagerMenus navModel;//创建导航菜单
            //查找并排序
            var models = modelData.Where(x => x.ParentId == modelParentId).OrderBy(x => x.SortId);
            foreach (var modelt in models)
            {
                //实例化菜单
                navModel = new ManagerMenus
                {
                    ParentId = navParentId,
                    ChannelId = channelModel.Id,
                    Code = $"{navParentName}_{channelModel.Name}_{modelt.Name}",
                    Name = (modelParentId == 0 ? channelModel.Title : modelt.Title) ?? string.Empty,
                    SubTitle = modelt.SubTitle,
                    Icon = modelt.IconUrl,
                    LinkUrl = modelt.LinkUrl,
                    SortOrder = modelt.SortId,
                    IsSystem = true,
                    // 权限标识统一为「小写 + 冒号」规范：存基础读取权限模板，
                    // 由 ManagerMenuService 结合菜单的 ChannelId 解析为具体权限（如 article:channel_1:view）；
                    // 旧写法 "{Controller}@{channelId}.{Resource}" 属已废弃的 Resource@param.Method 格式，
                    // 既无法被角色授权逻辑接受，也无法与控制器上的动态权限模板匹配。
                    Permission = ResolveBasePermission(modelt.Controller),
                    Resource = modelt.Resource,
                    CreatedBy = channelModel.AddBy
                };
                //保存导航菜单
                await _context.Set<ManagerMenus>().AddAsync(navModel);
                await this.SaveAsync();
                //迭代循环查找并添加，直到结束
                await AddNavigation(modelData, channelModel, navParentName, navModel.Id, modelt.Id);
            }
        }

        /// <summary>
        /// 把频道菜单模板的 Controller 名映射为「基础读取权限」（新权限码规范，含 {channelId} 占位符）。
        /// 控制器侧使用同一组常量（见 <c>Permissions.Article</c>），保证菜单权限与接口权限一一对应。
        /// </summary>
        private static string ResolveBasePermission(string? controller) => controller switch
        {
            "Article" => Permissions.Article.Dynamic.View,
            "ArticleCategory" => Permissions.Article.Category.View,
            "ArticleLabel" => Permissions.Article.Label.View,
            "ArticleComment" => Permissions.Article.Comment.View,
            "ArticleContribute" => Permissions.Article.Contribute.View,
            _ => throw new ResponseException($"未知的频道菜单权限资源[{controller}]，请同步更新权限码映射")
        };

        private static List<ChannelMenuTemplate> GetChannelMenuTemplates()
        {
            return new List<ChannelMenuTemplate>
            {
                new() { Id = 1, ParentId = 0, Name = "manage", Controller = "Article", Resource = "Show", SortId = 99 },
                new() { Id = 2, ParentId = 1, Name = "article", Title = "内容管理", LinkUrl = "/article/list", Controller = "Article", Resource = "Show,View,Add,Edit,Audit,Delete", SortId = 99 },
                new() { Id = 3, ParentId = 1, Name = "category", Title = "栏目类别", LinkUrl = "/article/category/list", Controller = "ArticleCategory", Resource = "Show,View,Add,Edit,Delete", SortId = 101 },
                new() { Id = 5, ParentId = 1, Name = "label", Title = "标签管理", LinkUrl = "/article/label/list", Controller = "ArticleLabel", Resource = "Show,View,Add,Edit,Delete", SortId = 105 },
                new() { Id = 6, ParentId = 1, Name = "comment", Title = "评论管理", LinkUrl = "/article/comment/list", Controller = "ArticleComment", Resource = "Show,View,Add,Edit,Delete", SortId = 107 },
                new() { Id = 7, ParentId = 1, Name = "contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", Controller = "ArticleContribute", Resource = "Show,View,Add,Edit,Delete", SortId = 109 }
            };
        }

        private class ChannelMenuTemplate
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
            public int SortId { get; set; }
        }
    }
}
