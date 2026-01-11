using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Model.Entities.Manager;
using DBFactory.Database;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 10; // System data
        public string Environment => "All";

        public async Task SeedAsync()
        {
            // 开启 IDENTITY_INSERT 以便插入指定 ID
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // SQL Server 需要显式开启 IDENTITY_INSERT
                    var isSqlServer = _context.Database.IsSqlServer();
                    if (isSqlServer)
                    {
                        await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [system].[ManagerMenu] ON");
                    }

                    // 递归同步逻辑 (实际上是扁平列表的幂等更新)
                    foreach (var menu in Menus)
                    {
                        var existingMenu = await _context.Set<ManagerMenus>().FirstOrDefaultAsync(m => m.Id == menu.Id);
                        
                        if (existingMenu == null)
                        {
                            // 不存在则插入
                            // 确保审计字段有值（虽然 ManagerMenus 没有继承 FullAuditableEntity，但有 AddBy/AddTime）
                            if (string.IsNullOrEmpty(menu.AddBy)) menu.AddBy = "system_seed";
                            if (menu.AddTime == default) menu.AddTime = DateTime.Now;

                            await _context.Set<ManagerMenus>().AddAsync(menu);
                        }
                        else
                        {
                            // 存在则更新 (覆盖所有属性以确保一致性)
                            existingMenu.ParentId = menu.ParentId;
                            existingMenu.ChannelId = menu.ChannelId;
                            existingMenu.Name = menu.Name;
                            existingMenu.Title = menu.Title;
                            existingMenu.SubTitle = menu.SubTitle;
                            existingMenu.IconUrl = menu.IconUrl;
                            existingMenu.LinkUrl = menu.LinkUrl;
                            existingMenu.SortId = menu.SortId;
                            existingMenu.Status = menu.Status;
                            existingMenu.IsSystem = menu.IsSystem;
                            existingMenu.Remark = menu.Remark;
                            existingMenu.Controller = menu.Controller;
                            existingMenu.Resource = menu.Resource;
                            // 不更新 AddBy/AddTime 以保留原始创建信息
                            
                            _context.Set<ManagerMenus>().Update(existingMenu);
                        }
                    }
                    
                    await _context.SaveChangesAsync();

                    if (isSqlServer)
                    {
                        await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [system].[ManagerMenu] OFF");
                    }

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
