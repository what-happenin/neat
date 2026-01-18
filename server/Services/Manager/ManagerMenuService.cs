using Common.Enums;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using Model.Entities;
using Model.Dtos.Manager;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using AutoMapper;
using Services.System;

using Microsoft.Extensions.Logging;

namespace Services.Manager
{
    /// <summary>
    /// 导航菜单接口实现
    /// </summary>
    public class ManagerMenuService(IDbContextFactory contentFactory, ICacheService cacheService, IUserService userService, IMapper mapper, ILogger<ManagerMenuService> logger)
        : BaseService(contentFactory, cacheService), IManagerMenuService
    {
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<ManagerMenuService> _logger = logger;

        /// <summary>
        /// 通过站点ID查找导航菜单
        /// </summary>
        public async Task<ManagerMenus?> QueryBySiteIdAsync(int siteId, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库

            //兼容MYSQL的写法
            var s = await _context.Set<Sites>().FirstOrDefaultAsync(x => x.Id == siteId);
            if (s == null)
            {
                throw new ResponseException("无法查询到当前站点信息");
            }
            // Use Code (Identifier) instead of Name (Display)
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;
            var n = await _context.Set<ManagerMenus>()
                .Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.Code == "site_" + s.DirPath);
            return n;
        }

        /// <summary>
        /// 获取菜单详情 (忽略全局过滤器)
        /// </summary>
        public async Task<ManagerMenus?> GetAsync(int id)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;
            return await _context.Set<ManagerMenus>().FindAsync(id);
        }

        /// <summary>
        /// 返回所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<ManagerMenusDto>> QueryListAsync(ManagerMenuParameter param, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;

            var query = _context.Set<ManagerMenus>()
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // Filter by Status
            if (param.Status != -1)
            {
                bool isActive = param.Status == 0;
                query = query.Where(x => x.IsActive == isActive);
            }

            // Filter by Keyword (Name/Display Name or Code/Identifier)
            if (!string.IsNullOrWhiteSpace(param.Keyword))
            {
                query = query.Where(x => x.Name.Contains(param.Keyword) || x.Code.Contains(param.Keyword));
            }

            // Filter Hidden Menus (IsHidden)
            // 默认情况下，如果不显式指定 IsIncludeHidden=true，则过滤掉 IsHidden=true 的菜单
            // 这样满足：
            // 1. 角色授权列表 (默认不传) -> 过滤隐藏菜单
            // 2. 左侧导航菜单 (默认不传) -> 过滤隐藏菜单
            // 3. 菜单管理列表 (前端已修改传 true) -> 显示所有菜单
            if (!param.IsIncludeHidden)
            {
                query = query.Where(x => !x.IsHidden);
            }
            
            // Filter by ParentId (Subtree)
            long? rootId = null;
            if (param.ParentId.HasValue && param.ParentId.Value > 0)
            {
                var parent = await _context.Set<ManagerMenus>().FindAsync(param.ParentId.Value);
                if (parent != null)
                {
                    query = query.Where(x => x.Path.StartsWith(parent.Path));
                    rootId = param.ParentId.Value;
                }
                else
                {
                    return [];
                }
            }

            var allList = await query
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            var dtoList = _mapper.Map<List<ManagerMenusDto>>(allList);

            // Use TreeHelper
            // If filtering caused breaks in hierarchy, TreeHelper behavior determines result.
            // If rootId is specified, we build from there.
            // If rootId is null (0), we build from roots.
            
            return TreeHelper.BuildTree(dtoList, rootId, x => x.ParentId == 0 ? (long?)null : (long?)x.ParentId, x => (long)x.Id, (p, c) => p.Children = c, x => x.SortOrder);
        }

        /// <summary>
        /// 返回当前用户所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<ManagerMenusClientDto>> QueryListAsync(WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            // 1. 先获取用户信息，避免长时间占用 DbContext 或上下文冲突
            //检查用户是否超管
            bool isSuperAdmin = await _userService.IsSuperAdminAsync();
            List<Claim> claims = await _userService.GetRoleClaimsAsync();
            
            _logger.LogInformation($"[MenuDebug] IsSuperAdmin: {isSuperAdmin}, Claims Count: {claims.Count}");

            // 2. 创建数据库上下文进行查询
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;

            var allList = await _context.Set<ManagerMenus>()
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            _logger.LogInformation($"[MenuDebug] Total Menus in DB: {allList.Count}");

            // Filter logic
            var filteredList = allList.Where(m => 
            {
                if (isSuperAdmin) return true;

                // 1. 新版权限检查 (Permission字段)
                if (!string.IsNullOrEmpty(m.Permission))
                {
                    // 检查用户是否拥有该资源前缀的任意权限
                    // 例如: 数据库存的是 "system:home:view.Add"，菜单Permission是 "system:home:view"
                    // 所以需要匹配 "system:home:view." 前缀
                    // 同时也兼容完全匹配的情况
                    // 使用 IgnoreCase 忽略大小写差异
                    bool hasPermission = claims.Any(c => 
                        string.Equals(c.Value, m.Permission, StringComparison.OrdinalIgnoreCase) || 
                        c.Value.StartsWith(m.Permission + ".", StringComparison.OrdinalIgnoreCase));
                    
                    if (hasPermission) {
                         _logger.LogInformation($"[MenuDebug] Menu Allowed: {m.Name} ({m.Permission})");
                    } else {
                         _logger.LogInformation($"[MenuDebug] Menu Denied: {m.Name} ({m.Permission})");
                    }
                    return hasPermission;
                }

                // 2. 无权限标识的菜单 (通常为目录或公开菜单)
                // 直接放行，以免阻断子菜单的树形构建 (TreeHelper 从 root=0 开始构建，如果父节点被过滤，子节点也会丢失)
                // (前端通常会自动隐藏无子节点的目录)
                _logger.LogInformation($"[MenuDebug] Menu Passed (No Permission): {m.Name}");
                return true;
            }).ToList();

            _logger.LogInformation($"[MenuDebug] Filtered Menus Count: {filteredList.Count}");

            var dtoList = _mapper.Map<List<ManagerMenusClientDto>>(filteredList);
            
            return TreeHelper.BuildTree(dtoList, 0, x => (long?)x.ParentId, x => (long)x.Id, (p, c) => p.Children = c);
        }

        /// <summary>
        /// 返回指定角色所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<ManagerMenuRolesDto>> QueryListByRoleIdAsync(int roleId, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;

            //获取角色的Claim
            List<Claim> claims = [];
            if (roleId > 0)
            {
                claims = await _userService.GetRoleClaimsAsync(roleId);
            }

            var allList = await _context.Set<ManagerMenus>()
                
                .Where(x => !x.IsDeleted && x.IsHidden == false)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            // Manual Map & Process
            var dtoList = new List<ManagerMenuRolesDto>();
            foreach (var m in allList)
            {
                // if (!m.IsActive) continue; // Allow seeing inactive menus in authorization? Usually yes.

                var dto = new ManagerMenuRolesDto
                {
                    Id = m.Id,
                    ParentId = m.ParentId ?? 0, 
                    Code = m.Code,
                    Name = m.Name,
                    Permission = m.Permission,
                    Resource = []
                };

                // Resource Logic (Auto-generate standard CRUD actions if Permission is set)
                if (!string.IsNullOrEmpty(m.Permission))
                {
                     // Determine available actions from Resource field or default
                     IEnumerable<ActionType> actions;
                     
                     if (!string.IsNullOrEmpty(m.Resource))
                     {
                         // Parse actions from DB Resource field (e.g. "show,view,delete")
                         var actionList = new List<ActionType>();
                         var parts = m.Resource.Split(',', StringSplitOptions.RemoveEmptyEntries);
                         foreach (var part in parts)
                         {
                             if (Enum.TryParse<ActionType>(part.Trim(), true, out var actionType))
                             {
                                 actionList.Add(actionType);
                             }
                         }
                         actions = actionList.Distinct();
                     }
                     else
                     {
                         // Default fallback for legacy/unconfigured menus
                         actions = new[] { ActionType.Show, ActionType.View, ActionType.Add, ActionType.Edit, ActionType.Delete };
                     }

                     // HOTFIX: Ensure 'sys_role' menu always has 'Auth' action available for assignment
                     // This allows 'Authorize' permission to be granted via checkbox instead of a hidden tree node
                     if (m.Code == "sys_role" && !actions.Contains(ActionType.Auth))
                     {
                         actions = actions.Append(ActionType.Auth);
                     }
                     
                     foreach (var action in actions)
                    {
                        var actionName = action.ToString().ToLower();
                        
                        // New Logic: Generate proper permission string
                        string permString;
                        
                        // Treat Show/View as the base read permission
                        if (action == ActionType.Show || action == ActionType.View)
                        {
                            permString = m.Permission;
                        }
                        else
                        {
                            // For Add/Edit/Delete, derive from base permission
                            if (m.Permission.EndsWith(":view", StringComparison.OrdinalIgnoreCase))
                            {
                                // system:user:view -> system:user:add
                                permString = m.Permission.Substring(0, m.Permission.Length - 5) + ":" + actionName;
                            }
                            else
                            {
                                // system:root -> system:root:add
                                permString = $"{m.Permission}:{actionName}";
                            }
                        }
                        
                        bool isSelected = false;
                        // Check if claim exists
                        if (claims.Any(x => x.Value == permString))
                        {
                            isSelected = true;
                        }
                        
                        dto.Resource.Add(new ManagerMenuResourcesDto
                        {
                            Name = actionName, // e.g. "view"
                            Title = action.DisplayName(), // e.g. "查看"
                            Permission = permString,
                            IsSelected = isSelected
                        });
                    }
                }
                
                dtoList.Add(dto);
            }

            return TreeHelper.BuildTree(dtoList, 0, x => (long?)x.ParentId, x => (long)x.Id, (p, c) => p.Children = c);
        }

        /// <summary>
        /// 根据导航类别查询模型列表
        /// </summary>
        public async Task<IEnumerable<ManagerMenuModels>> QueryModelAsync(NavType navType, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库
            var result = await _context.Set<ManagerMenuModels>()
                .Where(x => x.NavType == navType.ToString()).ToListAsync();
            return result;
        }

        /// <summary>
        /// 新增菜单 (自动计算Path/Level)
        /// </summary>
        public async Task<ManagerMenus> AddAsync(ManagerMenus menu)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;

            // 1. 校验父节点
            ManagerMenus? parent = null;
            if (menu.ParentId > 0)
            {
                parent = await _context.Set<ManagerMenus>().FindAsync(menu.ParentId)
                    ?? throw new ResponseException($"父级菜单[{menu.ParentId}]不存在");
            }

            // 2. 校验标识重复 (Code)
            if (string.IsNullOrEmpty(menu.Code))
            {
                 throw new ResponseException("菜单标识(Name/Code)不可为空");
            }
            
            var exists = await _context.Set<ManagerMenus>().AnyAsync(x => x.Code == menu.Code);
            if (exists) throw new ResponseException($"菜单标识[{menu.Code}]已存在");

            // 3. 计算 Level
            menu.Level = (parent?.Level ?? 0) + 1;

            // 4. 保存获取 ID
            await base.AddAsync(menu);

            // 5. 计算并更新 Path
            // Path format: ,1,5,
            menu.Path = parent != null ? $"{parent.Path}{menu.Id}," : $",{menu.Id},";
            
            await SaveAsync(); // 二次保存 Path

            return menu;
        }

        /// <summary>
        /// 更新菜单 (自动处理Path变更)
        /// </summary>
        public async Task<bool> UpdateAsync(ManagerMenus menu)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;
            
            // Re-fetch the existing entity from the current context to ensure tracking and original values
            var existing = await _context.Set<ManagerMenus>().FindAsync(menu.Id)
                ?? throw new ResponseException($"菜单[{menu.Id}]不存在");

            // Check System Menu Constraints
            if (existing.IsSystem)
            {
                // Prevent modification of critical fields for system menus
                // Allowed: Name (Display), SortOrder, Icon, Description, IsActive
                // Disallowed: Code, Permission, RouterPath, Component, ParentId, LinkUrl, Controller, Resource
                
                if (existing.Code != menu.Code) throw new ResponseException("系统菜单标识(Code)不可修改");
                if (existing.Permission != menu.Permission) throw new ResponseException("系统菜单权限标识(Permission)不可修改");
                if (existing.RouterPath != menu.RouterPath) throw new ResponseException("系统菜单路由路径(RouterPath)不可修改");
                if (existing.Component != menu.Component) throw new ResponseException("系统菜单组件路径(Component)不可修改");
                // if (existing.ParentId != menu.ParentId) throw new ResponseException("系统菜单父节点不可修改"); // Optional: Allow moving if needed, but risky
            }

            var oldParentId = existing.ParentId;
            var oldPath = existing.Path;

            // 1. 校验标识重复 (如果修改了 Code)
            if (menu.Code != existing.Code)
            {
                 var exists = await _context.Set<ManagerMenus>().AnyAsync(x => x.Code == menu.Code && x.Id != menu.Id);
                 if (exists) throw new ResponseException($"菜单标识[{menu.Code}]已存在");
            }

            // Update properties
            existing.Name = menu.Name;
            existing.SubTitle = menu.SubTitle; 
            existing.Code = menu.Code;
            existing.Permission = menu.Permission;
            existing.Icon = menu.Icon;
            existing.LinkUrl = menu.LinkUrl;
            existing.Component = menu.Component;
            existing.RouterPath = menu.RouterPath;
            existing.SortOrder = menu.SortOrder;
            existing.IsActive = menu.IsActive;
            existing.Description = menu.Description;
            existing.Controller = menu.Controller; // Legacy
            existing.Resource = menu.Resource; // Legacy
            // Note: IsSystem should not be changeable via update usually, or only by super admin. Assuming mapped.

            // 2. 处理父级变更 -> 级联更新 Path
            if (menu.ParentId != oldParentId)
            {
                if (menu.ParentId == menu.Id) throw new ResponseException("父级不能是自己");

                existing.ParentId = menu.ParentId;
                // ((Model.Abstractions.Entities.CategoryEntity<int>)existing).ParentId = menu.ParentId; // Sync base - No longer needed as shadowing property removed

                // 校验新父级不能是自己的子孙
                if (menu.ParentId > 0)
                {
                    var newParent = await _context.Set<ManagerMenus>().FindAsync(menu.ParentId)
                         ?? throw new ResponseException($"父级菜单[{menu.ParentId}]不存在");
                    
                    if (newParent.Path != null && newParent.Path.StartsWith(oldPath ?? "UNKNOWN"))
                    {
                        throw new ResponseException("不能将节点移动到自己的子节点下");
                    }

                    existing.Level = newParent.Level + 1;
                    existing.Path = $"{newParent.Path}{existing.Id},";
                }
                else
                {
                    existing.Level = 1;
                    existing.Path = $",{existing.Id},";
                }

                // 级联更新子孙节点的 Path 和 Level
                await UpdateChildrenPathAsync(existing.Id, oldPath, existing.Path, existing.Level);
            }

            // Using base.UpdateAsync might attach 'menu' which conflicts with 'existing'. 
            // Since we updated 'existing' which is tracked, we just need to Save.
            // But base.UpdateAsync usually does _dbSet.Update(entity) + Save.
            // Here we should call SaveAsync directly or use base.UpdateAsync(existing).
            
            _context.Set<ManagerMenus>().Update(existing);
            return await SaveAsync();
        }

        /// <summary>
        /// 级联更新子孙节点的 Path 和 Level
        /// </summary>
        private async Task UpdateChildrenPathAsync(int parentId, string? oldParentPath, string newParentPath, int newParentLevel)
        {
            if (string.IsNullOrEmpty(oldParentPath)) return;

            // 查找所有以 oldParentPath 开头的子孙节点（不含自己）
            var children = await _context.Set<ManagerMenus>()
                .Where(x => x.Path != null && x.Path.StartsWith(oldParentPath) && x.Id != parentId)
                .ToListAsync();

            foreach (var child in children)
            {
                if (child.Path != null)
                {
                    var suffix = child.Path.Substring(oldParentPath.Length);
                    child.Path = $"{newParentPath}{suffix}";
                    
                    // 重新计算 Level: 简单粗暴根据逗号数量
                    child.Level = child.Path.Count(c => c == ',') - 1;
                }
            }
        }

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<ManagerMenus, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;

            var listData = await _context.Set<ManagerMenus>().Where(x => !x.IsDeleted).ToListAsync();//查询所有数据
            var list = await _context.Set<ManagerMenus>().Where(x => !x.IsDeleted).Where(funcWhere).ToListAsync();
            if (list == null || list.Count == 0)
            {
                return false;
            }
            foreach (var modelt in list)
            {
                // 系统菜单保护
                if (modelt.IsSystem)
                {
                    throw new ResponseException($"菜单[{modelt.Name}]是系统内置菜单，禁止删除");
                }
                await DeleteChilds(listData, modelt.Id);//删除子节点
                _context.Remove(modelt);//删除当前节点
            }
            return await this.SaveAsync();
        }

        #region 辅助私有方法
        /// <summary>
        /// 迭代循环删除
        /// </summary>
        private async Task DeleteChilds(IEnumerable<ManagerMenus> listData, int parentId)
        {
            if (_context == null)
            {
                throw new ResponseException("请先连接数据库");
            }
            // In Memory: ParentId is shadowed (int), so it works.
            IEnumerable<ManagerMenus> models = listData.Where(x => x.ParentId == parentId);
            foreach (var modelt in models)
            {
                await DeleteChilds(listData, modelt.Id);//迭代
                _context.Remove(modelt);
            }
        }
        #endregion
    }
}
