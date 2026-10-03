using Microsoft.EntityFrameworkCore;
using DataAccess.Database;

namespace DataAccess.Seeders.Config
{
    public class SiteMenusSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 3; // Depends on Sites (Order 2) implicitly or structure
        public string Environment => "All";

        public async Task SeedAsync()
        {
            // 1. 如果表为空，执行全量初始化
            if (!await _context.Set<SiteMenus>().AnyAsync())
            {
                var data = new List<SiteMenus>
                {
                    new() { Id = 1, ParentId = null, Name = "默认站点", SortOrder = 99, IsActive = true, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:01"), Path = ",1,", Level = 1 },
                    // 新增：首页 (Id=8)
                    new() { Id = 8, ParentId = 1, Name = "首页", LinkUrl = "/", SortOrder = 1, IsActive = true, CreatedBy = "admin", CreatedTime = DateTime.Now, Path = ",1,8,", Level = 2 },

                    new() { Id = 2, ParentId = 1, Name = "数据整理", LinkUrl = "/data-org/import", SortOrder = 99, IsActive = true, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:02"), Path = ",1,2,", Level = 2 },
                    new() { Id = 3, ParentId = 1, Name = "新闻资讯", LinkUrl = "/news", SortOrder = 99, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:03"), Path = ",1,3,", Level = 2 },
                    new() { Id = 4, ParentId = 1, Name = "图片分享", LinkUrl = "/photo", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:04"), Path = ",1,4,", Level = 2 },
                    new() { Id = 5, ParentId = 1, Name = "视频中心", LinkUrl = "/video", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:05"), Path = ",1,5,", Level = 2 },
                    new() { Id = 6, ParentId = 1, Name = "资源下载", LinkUrl = "/down", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:06"), Path = ",1,6,", Level = 2 },
                    // 移除：购物商城 (Id=7)
                };

                await SeedHelper.InsertWithIdentityAsync(_context, data);
            }
            else
            {
                // 2. 如果表已有数据，执行增量修复 (支持“重启后端即生效”)

                // 2.1 移除 "购物商城"
                var shopMenu = await _context.Set<SiteMenus>().FirstOrDefaultAsync(static m => m.Name == "购物商城" || m.LinkUrl == "/shop");
                if (shopMenu != null)
                {
                    _context.Set<SiteMenus>().Remove(shopMenu);
                }

                // 2.2 添加或修复 "首页"
                var homeMenu = await _context.Set<SiteMenus>().FirstOrDefaultAsync(static m => m.LinkUrl == "/");
                if (homeMenu == null)
                {
                    // 创建新菜单
                    homeMenu = new SiteMenus
                    {
                        ParentId = 1,
                        Name = "首页",
                        LinkUrl = "/",
                        SortOrder = 1, // 排在最前
                        IsActive = true,
                        CreatedBy = "admin",
                        CreatedTime = DateTime.Now,
                        Level = 2,
                        Path = "" // 暂空，保存后更新
                    };
                    await _context.Set<SiteMenus>().AddAsync(homeMenu);
                    await _context.SaveChangesAsync();

                    // 更新 Path
                    homeMenu.Path = $",1,{homeMenu.Id},";
                    _context.Set<SiteMenus>().Update(homeMenu);
                }
                else
                {
                    // 确保排序正确
                    if (homeMenu.SortOrder != 1 || homeMenu.Name != "首页")
                    {
                        homeMenu.SortOrder = 1;
                        homeMenu.Name = "首页";
                        _context.Set<SiteMenus>().Update(homeMenu);
                    }
                }

                // 2.3 提交所有变更
                await _context.SaveChangesAsync();
            }
        }
    }
}
