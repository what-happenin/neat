using Core.Enums;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Extensions;
using Core.Helpers;
using DataAccess.Database;
using Contracts;
using Domain.Entities;
using Domain.Dtos.Manager;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using AutoMapper;
using Services.System;

using Microsoft.Extensions.Logging;

namespace Services.Manager
{
    /// <summary>
    /// 后台菜单接口实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责后台菜单管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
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
            // 使用代码(标识符)代替名称(显示名称)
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

            // 按父级ID预过滤 (子树) - 仅做范围限制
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

            // 1. 获取全量数据 (对于菜单表，数据量不大，全量加载后内存处理以支持树形补全  注意如果是数据量的表处理 需要单独重新优化。)
            var allData = await query
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            // 2. 构造过滤种子集合
            var seeds = allData.AsEnumerable();

            // 按状态过滤
            if (param.Status != -1)
            {
                bool isActive = param.Status == 1;
                seeds = seeds.Where(x => x.IsActive == isActive);
            }

            // 按关键字过滤
            if (!string.IsNullOrWhiteSpace(param.Keyword))
            {
                seeds = seeds.Where(x => x.Name.Contains(param.Keyword) || x.Code.Contains(param.Keyword));
            }

            // 过滤隐藏菜单
            // 如果 IsIncludeHidden=false，则严格排除 Hidden 菜单 (无论是否有关键字)
            if (!param.IsIncludeHidden)
            {
                seeds = seeds.Where(x => !x.IsHidden);
            }

            var seedList = seeds.ToList();

            // 3. 收集种子节点及其所有祖先 (确保树形结构完整)
            var includeIds = TreeHelper.CollectSelfAndAncestors(allData, seedList, x => x.Id, x => x.ParentId == 0 ? (long?)null : (long?)x.ParentId);

            // 4. 过滤最终数据
            var listData = allData.Where(x => includeIds.Contains(x.Id)).ToList();

            var dtoList = _mapper.Map<List<ManagerMenusDto>>(listData);

            // 5. 构建树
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

            // 过滤逻辑
            var filteredList = allList.Where(m => 
            {
                if (isSuperAdmin) return true;

                    // 1. 新版权限检查 (Permission字段)
                if (!string.IsNullOrEmpty(m.Permission))
                {
                    // 解析动态权限 (处理 :channelId 占位符)
                    var checkPermission = m.Permission;
                    if (m.ChannelId > 0)
                    {
                        checkPermission = checkPermission.Replace(":channelId", m.ChannelId.ToString())
                                                       .Replace("{channelId}", m.ChannelId.ToString());
                    }

                    // 检查用户是否拥有该资源前缀的任意权限
                    // 例如: 数据库存的是 "system:home:view.Add"，菜单Permission是 "system:home:view"
                    // 所以需要匹配 "system:home:view." 前缀
                    // 同时也兼容完全匹配的情况
                    // 使用 IgnoreCase 忽略大小写差异
                    bool hasPermission = claims.Any(c => 
                        string.Equals(c.Value, checkPermission, StringComparison.OrdinalIgnoreCase) || 
                        c.Value.StartsWith(checkPermission + ".", StringComparison.OrdinalIgnoreCase));
                    
                    if (hasPermission) {
                         _logger.LogInformation($"[MenuDebug] Menu Allowed: {m.Name} ({checkPermission})");
                    } else {
                         _logger.LogInformation($"[MenuDebug] Menu Denied: {m.Name} ({checkPermission})");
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

            // 手动映射与处理
            var dtoList = new List<ManagerMenuRolesDto>();
            foreach (var m in allList)
            {
                // if (!m.IsActive) continue; // 允许在授权中查看未激活的菜单？通常是的。

                var dto = new ManagerMenuRolesDto
                {
                    Id = m.Id,
                    ParentId = m.ParentId ?? 0, 
                    Code = m.Code,
                    Name = m.Name,
                    Permission = m.Permission,
                    Resource = []
                };

                // 资源逻辑 (如果设置了权限，自动生成标准 CRUD 操作)
                if (!string.IsNullOrEmpty(m.Permission))
                {
                     // 从 Resource 字段或默认值确定可用操作
                     IEnumerable<ActionType> actions;
                     
                     if (!string.IsNullOrEmpty(m.Resource))
                     {
                         // 解析数据库 Resource 字段中的操作 (例如 "show,view,delete")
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
                         // 旧版/未配置菜单的默认回退
                         actions = new[] { ActionType.Show, ActionType.View, ActionType.Add, ActionType.Edit, ActionType.Delete };
                     }

                     // 紧急修复: 确保 'sys_role' 菜单始终有 'Auth' 操作可用于分配
                     // 这允许通过复选框授予 'Authorize' 权限，而不是隐藏的树节点
                     if (m.Code == "sys_role" && !actions.Contains(ActionType.Auth))
                     {
                         actions = actions.Append(ActionType.Auth);
                     }
                     
                     // 解析动态权限基准 (处理 :channelId)
                     var resolvedBasePermission = m.Permission;
                     if (m.ChannelId > 0)
                     {
                         resolvedBasePermission = resolvedBasePermission.Replace(":channelId", m.ChannelId.ToString())
                                                                      .Replace("{channelId}", m.ChannelId.ToString());
                     }

                     foreach (var action in actions)
                    {
                        var actionName = action.ToString().ToLower();
                        
                        // 新逻辑: 生成正确的权限字符串
                        string permString;
                        
                        // 将 Show/View 视为基础读取权限
                        if (action == ActionType.Show || action == ActionType.View)
                        {
                            permString = resolvedBasePermission;
                        }
                        else
                        {
                            // 对于 Add/Edit/Delete，从基础权限派生
                            if (resolvedBasePermission.EndsWith(":view", StringComparison.OrdinalIgnoreCase))
                            {
                                // 例如: system:user:view -> system:user:add
                                permString = resolvedBasePermission.Substring(0, resolvedBasePermission.Length - 5) + ":" + actionName;
                            }
                            else
                            {
                                // 例如: system:root -> system:root:add
                                permString = $"{resolvedBasePermission}:{actionName}";
                            }
                        }
                        
                        bool isSelected = false;
                        // 检查 Claim 是否存在
                        if (claims.Any(x => x.Value == permString))
                        {
                            isSelected = true;
                        }
                        
                        dto.Resource.Add(new ManagerMenuResourcesDto
                        {
                            Name = actionName, // 例如 "view"
                            Title = action.DisplayName(), // 例如 "查看"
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
            // Path 格式: ,1,5,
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
            
            // 从当前上下文重新获取现有实体以确保跟踪和原始值
            var existing = await _context.Set<ManagerMenus>().FindAsync(menu.Id)
                ?? throw new ResponseException($"菜单[{menu.Id}]不存在");

            // 检查系统菜单约束
            if (existing.IsSystem)
            {
                // 防止修改系统菜单的关键字段
                // 允许: Name (显示名称), SortOrder (排序), Icon (图标), Description (描述), IsActive (激活状态)
                // 禁止: Code, Permission, RouterPath, Component, ParentId, LinkUrl, Controller, Resource
                
                if (existing.Code != menu.Code) throw new ResponseException("系统菜单标识(Code)不可修改");
                if (existing.Permission != menu.Permission) throw new ResponseException("系统菜单权限标识(Permission)不可修改");
                if (existing.RouterPath != menu.RouterPath) throw new ResponseException("系统菜单路由路径(RouterPath)不可修改");
                if (existing.Component != menu.Component) throw new ResponseException("系统菜单组件路径(Component)不可修改");
                // if (existing.ParentId != menu.ParentId) throw new ResponseException("系统菜单父节点不可修改"); // 可选: 如果需要允许移动，但这有风险
            }

            var oldParentId = existing.ParentId;
            var oldPath = existing.Path;

            // 1. 校验标识重复 (如果修改了 Code)
            if (menu.Code != existing.Code)
            {
                 var exists = await _context.Set<ManagerMenus>().AnyAsync(x => x.Code == menu.Code && x.Id != menu.Id);
                 if (exists) throw new ResponseException($"菜单标识[{menu.Code}]已存在");
            }

            // 更新属性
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
            existing.Controller = menu.Controller; // 遗留字段
            existing.Resource = menu.Resource; // 遗留字段
            // 注意: IsSystem 通常不能通过更新进行更改，或者只能由超级管理员更改。假设已映射。

            // 2. 处理父级变更 -> 级联更新 Path
            if (menu.ParentId != oldParentId)
            {
                if (menu.ParentId == menu.Id) throw new ResponseException("父级不能是自己");

                existing.ParentId = menu.ParentId;
                // ((Domain.Abstractions.Entities.CategoryEntity<int>)existing).ParentId = menu.ParentId; // 同步基类 - 不再需要，因为隐藏属性已移除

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

            // 使用 base.UpdateAsync 可能会附加与 'existing' 冲突的 'menu'。
            // 由于我们更新了被跟踪的 'existing'，只需要保存即可。
            // 但 base.UpdateAsync 通常执行 _dbSet.Update(entity) + Save。
            // 这里应该直接调用 SaveAsync 或使用 base.UpdateAsync(existing)。
            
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
            // 内存中: ParentId 被隐藏 (int)，所以有效。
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
