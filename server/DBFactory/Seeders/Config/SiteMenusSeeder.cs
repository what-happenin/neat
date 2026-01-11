using Microsoft.EntityFrameworkCore;
using DBFactory.Seeders;
using Model.Entities.System;
using DBFactory.Database;

namespace DBFactory.Seeders.Config;

public class SiteMenusSeeder(AppDbContext context) : IDataSeeder
{
    private readonly AppDbContext _context = context;

    public int Order => 3; // Depends on Sites (Order 2) implicitly or structure
    public string Environment => "All";

    public async Task SeedAsync()
    {
        if (await _context.Set<SiteMenus>().AnyAsync()) return;

        var data = new List<SiteMenus>
        {
            new() { Id = 1, ParentId = 0, Title = "默认站点", SortId = 99, Status = 0, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:01") },
            new() { Id = 2, ParentId = 1, Title = "数据整理", LinkUrl = "/data-org/import", SortId = 99, Status = 0, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:02") },
            new() { Id = 3, ParentId = 1, Title = "新闻资讯", LinkUrl = "/news", SortId = 99, Status = 1, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:03") },
            new() { Id = 4, ParentId = 1, Title = "图片分享", LinkUrl = "/photo", SortId = 100, Status = 1, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:04") },
            new() { Id = 5, ParentId = 1, Title = "视频中心", LinkUrl = "/video", SortId = 100, Status = 1, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:05") },
            new() { Id = 6, ParentId = 1, Title = "资源下载", LinkUrl = "/down", SortId = 100, Status = 1, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:06") },
            new() { Id = 7, ParentId = 1, Title = "购物商城", LinkUrl = "/shop", SortId = 99, Status = 1, AddBy = "admin", AddTime = DateTime.Parse("2024-06-23 00:00:07") }
        };

        await SeedHelper.InsertWithIdentityAsync(_context, data);
    }
}
