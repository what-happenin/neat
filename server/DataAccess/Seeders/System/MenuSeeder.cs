using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Manager;
using DataAccess.Database;

namespace DataAccess.Seeders.System
{
    public partial class MenuSeeder(AppDbContext context) : IDataSeeder
    {
        private readonly AppDbContext _context = context;

        public int Order => 10; // System data
        public string Environment => "All";

        /// <summary>
        /// 获取所有后台菜单数据 (使用 MenuNode 构建器模式)
        /// </summary>
        private static List<MenuNode> Menus
        {
            get
            {
                var list = new List<MenuNode>();
                list.AddRange(GetHomeMenus());
                list.AddRange(GetContentMenus());
                list.AddRange(GetAppMenus());
                #region 教学菜单 (Learning)
                list.AddRange(GetLearningMenus());
                #endregion
                #region 测评菜单 (Testing)
                list.AddRange(GetAssessmentMenus());
                #endregion
                #region 数据菜单 (DataOrg)
                list.AddRange(GetDataMenus());
                #endregion
                list.AddRange(GetMemberMenus());
                list.AddRange(GetSystemMenus());
                return list;
            }
        }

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
                        await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [ManagerMenu] ON");
                    }

                    // 递归同步逻辑 (删除不存在的，更新存在的，插入新增的)
                    var existingMenus = await _context.Set<ManagerMenus>().IgnoreQueryFilters().ToListAsync();
                    var existingIds = existingMenus.Select(m => m.Id).ToList();
                    
                    // Convert MenuNodes to ManagerMenus entities
                    var newMenus = new List<ManagerMenus>();
                    foreach (var node in Menus)
                    {
                        newMenus.AddRange(node.ToEntities());
                    }
                    
                    var newMenuIds = newMenus.Select(m => m.Id).ToList();

                    // 1. 删除不再存在的菜单
                    var idsToDelete = existingIds.Except(newMenuIds).ToList();
                    if (idsToDelete.Count > 0)
                    {
                        var menusToDelete = existingMenus.Where(m => idsToDelete.Contains(m.Id)).ToList();
                        _context.Set<ManagerMenus>().RemoveRange(menusToDelete);
                    }

                    // 2. 更新或插入
                    foreach (var menu in newMenus)
                    {
                        var existingMenu = existingMenus.FirstOrDefault(m => m.Id == menu.Id);
                        
                        if (existingMenu == null)
                        {
                            // 不存在则插入
                            await _context.Set<ManagerMenus>().AddAsync(menu);
                        }
                        else
                        {
                            // 存在则更新
                            existingMenu.ParentId = menu.ParentId;
                            // Update base CategoryEntity properties
                            ((Domain.Abstractions.Entities.CategoryEntity<int>)existingMenu).ParentId = ((Domain.Abstractions.Entities.CategoryEntity<int>)menu).ParentId;
                            
                            existingMenu.ChannelId = menu.ChannelId;
                            existingMenu.Name = menu.Name; // Title -> Name
                            existingMenu.Code = menu.Code;
                            existingMenu.Permission = menu.Permission;
                            
                            // Legacy properties (mapped to new ones or kept for compatibility)
                            // existingMenu.Title = menu.Title; // Title is Name now
                            // existingMenu.SubTitle = menu.SubTitle; 
                            
                            existingMenu.Icon = menu.Icon;
                            existingMenu.LinkUrl = menu.LinkUrl;
                            existingMenu.Component = menu.Component;
                            existingMenu.RouterPath = menu.RouterPath;
                            
                            existingMenu.SortOrder = menu.SortOrder;
                            existingMenu.IsActive = menu.IsActive;
                            existingMenu.IsHidden = menu.IsHidden;
                            existingMenu.IsSystem = menu.IsSystem;
                            existingMenu.Description = menu.Description;
                            
                            existingMenu.Level = menu.Level;
                            existingMenu.Path = menu.Path;
                            
                            // Legacy mapping
                            existingMenu.Controller = menu.Controller;
                            existingMenu.Resource = menu.Resource;
                            
                            _context.Set<ManagerMenus>().Update(existingMenu);
                        }
                    }
                    
                    await _context.SaveChangesAsync();

                    if (isSqlServer)
                    {
                        await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [ManagerMenu] OFF");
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
