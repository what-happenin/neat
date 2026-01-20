using Microsoft.EntityFrameworkCore;
using DataAccess.Seeders;
using Domain.Entities.System;
using DataAccess.Database;

namespace DataAccess.Seeders.Config;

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
            new() { Id = 1, ParentId = null, Name = "默认站点", SortOrder = 99, IsActive = true, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:01"), Path = ",1,", Level = 1 },
            new() { Id = 2, ParentId = 1, Name = "数据整理", LinkUrl = "/data-org/import", SortOrder = 99, IsActive = true, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:02"), Path = ",1,2,", Level = 2 },
            new() { Id = 3, ParentId = 1, Name = "新闻资讯", LinkUrl = "/news", SortOrder = 99, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:03"), Path = ",1,3,", Level = 2 },
            new() { Id = 4, ParentId = 1, Name = "图片分享", LinkUrl = "/photo", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:04"), Path = ",1,4,", Level = 2 },
            new() { Id = 5, ParentId = 1, Name = "视频中心", LinkUrl = "/video", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:05"), Path = ",1,5,", Level = 2 },
            new() { Id = 6, ParentId = 1, Name = "资源下载", LinkUrl = "/down", SortOrder = 100, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:06"), Path = ",1,6,", Level = 2 },
            new() { Id = 7, ParentId = 1, Name = "购物商城", LinkUrl = "/shop", SortOrder = 99, IsActive = false, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:07"), Path = ",1,7,", Level = 2 }
        };

        await SeedHelper.InsertWithIdentityAsync(_context, data);
    }
}
