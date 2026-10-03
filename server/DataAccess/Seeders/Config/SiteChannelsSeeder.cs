using Microsoft.EntityFrameworkCore;
using DataAccess.Database;
using Domain.Enums.System;

namespace DataAccess.Seeders.Config
{
    public class SiteChannelsSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 3; // Depends on Sites (Order 2)
        public string Environment => "All";

        public async Task SeedAsync()
        {
            if (await _context.Set<SiteChannels>().AnyAsync())
            {
                return;
            }

            var data = new List<SiteChannels>
            {
                new() { Id = 1, SiteId = 1, Name = "news", Title = "新闻资讯", IsComment = true, IsAlbum = false, IsAttach = false, IsContribute = true, SortOrder = 99, Status = EnableStatus.Enabled, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:01") },
                new() { Id = 2, SiteId = 1, Name = "photo", Title = "图片分享", IsComment = true, IsAlbum = true, IsAttach = false, IsContribute = true, SortOrder = 100, Status = EnableStatus.Enabled, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:02") },
                new() { Id = 3, SiteId = 1, Name = "video", Title = "视频中心", IsComment = true, IsAlbum = false, IsAttach = false, IsContribute = true, SortOrder = 101, Status = EnableStatus.Enabled, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:03") },
                new() { Id = 4, SiteId = 1, Name = "down", Title = "资源下载", IsComment = true, IsAlbum = false, IsAttach = true, IsContribute = true, SortOrder = 102, Status = EnableStatus.Enabled, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:04") },
                new() { Id = 5, SiteId = 1, Name = "content", Title = "公司介绍", IsComment = false, IsAlbum = false, IsAttach = false, IsContribute = false, SortOrder = 103, Status = EnableStatus.Enabled, CreatedBy = "admin", CreatedTime = DateTime.Parse("2024-06-23 00:00:05") }
            };

            await SeedHelper.InsertWithIdentityAsync(_context, data);
        }
    }
}
