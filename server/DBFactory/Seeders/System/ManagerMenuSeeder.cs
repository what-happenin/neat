using Microsoft.EntityFrameworkCore;
using DBFactory.Seeders;
using Model.Entities.Manager;
using DBFactory.Database;

namespace DBFactory.Seeders.System;

public class ManagerMenuSeeder(AppDbContext context) : IDataSeeder
{
    private readonly AppDbContext _context = context;

    public int Order => 2;
    public string Environment => "All";

    public async Task SeedAsync()
    {
        if (await _context.Set<ManagerMenuModels>().AnyAsync()) return;

        var data = new List<ManagerMenuModels>
        {
            new() { Id = 1, ParentId = 0, NavType = "Channel", Name = "manage", Title = "频道管理", Controller = "Article", Resource = "Show", SortId = 99 },
            new() { Id = 2, ParentId = 1, NavType = "Channel", Name = "article", Title = "内容管理", LinkUrl = "/article/list", Controller = "Article", Resource = "Show,View,Add,Edit,Audit,Delete", SortId = 99 },
            new() { Id = 3, ParentId = 1, NavType = "Channel", Name = "category", Title = "栏目类别", LinkUrl = "/article/category/list", Controller = "ArticleCategory", Resource = "Show,View,Add,Edit,Delete", SortId = 101 },
            new() { Id = 5, ParentId = 1, NavType = "Channel", Name = "label", Title = "标签管理", LinkUrl = "/article/label/list", Controller = "ArticleLabel", Resource = "Show,View,Add,Edit,Delete", SortId = 105 },
            new() { Id = 6, ParentId = 1, NavType = "Channel", Name = "comment", Title = "评论管理", LinkUrl = "/article/comment/list", Controller = "ArticleComment", Resource = "Show,View,Add,Edit,Delete", SortId = 107 },
            new() { Id = 7, ParentId = 1, NavType = "Channel", Name = "contribute", Title = "投稿管理", LinkUrl = "/article/contribute/list", Controller = "ArticleContribute", Resource = "Show,View,Add,Edit,Delete", SortId = 109 }
        };

        await SeedHelper.InsertWithIdentityAsync(_context, data);
    }
}
