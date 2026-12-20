using Core.Enums;
using Core.Constants;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Core.Extensions;
using DataAccess.Repositories;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using AutoMapper;

using Microsoft.Extensions.Logging;

using Microsoft.AspNetCore.Identity;
using Domain.Entities.Identity;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 后台菜单接口实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责后台菜单管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class MenuService(Repository repository, ICacheService cacheService, ICurrentUserService currentUserService, IMapper mapper, ILogger<MenuService> logger, RoleManager<ApplicationRole> roleManager, ITextProvider textProvider)
        : BaseService(repository, cacheService), IMenuService
    {
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<MenuService> _logger = logger;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly ITextProvider _textProvider = textProvider;


        /// <summary>
        /// 获取菜单详情 (忽略全局过滤器)
        /// </summary>
        public async Task<Menus?> GetAsync(int id)
        {
            _repository.BypassQueryFilters();

            return await _repository.FindAsync<Menus>(id);
        }

        /// <summary>
        /// 返回所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<MenusDto>> QueryListAsync(MenuParameter param)
        {
            //连接数据库
            _repository.BypassQueryFilters();

            var query = _repository.Query<Menus>()
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // 按父级ID预过滤 (子树) - 仅做范围限制
            long? rootId = null;
            if (param.ParentId.HasValue && param.ParentId.Value > 0)
            {
                var parent = await _repository.FindAsync<Menus>(param.ParentId.Value);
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
            var includeIds = TreeExtensions.CollectSelfAndAncestors(allData, seedList, x => x.Id, x => x.ParentId == 0 ? null : x.ParentId);

            // 4. 过滤最终数据
            var listData = allData.Where(x => includeIds.Contains(x.Id)).ToList();

            var dtoList = _mapper.Map<List<MenusDto>>(listData);

            // 5. 构建树
            return TreeExtensions.BuildTree(dtoList, rootId, x => x.ParentId == 0 ? null : x.ParentId, x => x.Id, (p, c) => p.Children = c, x => x.SortOrder);
        }

        /// <summary>
        /// 返回当前用户所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<MenusClientDto>> QueryListAsync()
        {
            // 1. 先获取用户信息，避免长时间占用 DbContext 或上下文冲突
            //检查用户是否超管
            bool isSuperAdmin = await _currentUserService.IsSuperAdminAsync();
            List<Claim> claims = await _currentUserService.GetRoleClaimsAsync();

            _logger.LogInformation("[MenuDebug] IsSuperAdmin: {IsSuperAdmin}, Claims Count: {ClaimsCount}", isSuperAdmin, claims.Count);

            // 只读演示用户判定：与前端 permission store 的 isReadOnly 口径一致（权限码全为 view 类）。
            // 只读用户放行全部菜单（含 Permission 为 add/edit 的隐藏编辑页路由），
            // 让演示账号能进入编辑页查看表单、提交时由后端 403 拦截返回「您没有权限执行此操作」，
            // 而不是因路由未注册跳 404（按钮可见可点、操作后由后端兜底鉴权）。
            bool isReadOnlyUser = !isSuperAdmin && claims.Count > 0 && claims.All(c => IsViewOnlyPermission(c.Value));

            // 2. 创建数据库上下文进行查询
            //连接数据库
            _repository.BypassQueryFilters();

            var allList = await _repository.Query<Menus>()
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            _logger.LogInformation("[MenuDebug] Total Menus in DB: {MenuCount}", allList.Count);

            // 过滤逻辑
            var filteredList = allList.Where(m =>
            {
                if (isSuperAdmin || isReadOnlyUser)
                {
                    return true;
                }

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
                    // 权限码约定为冒号拼接：{域}:{资源}:{动作}（如 "system:home:view"）
                    // 这里做前缀匹配，兼容完全匹配与带动作后缀两种情况；使用 IgnoreCase 忽略大小写
                    bool hasPermission = claims.Any(c =>
                        string.Equals(c.Value, checkPermission, StringComparison.OrdinalIgnoreCase) ||
                        c.Value.StartsWith(checkPermission + ".", StringComparison.OrdinalIgnoreCase));

                    if (hasPermission)
                    {
                        _logger.LogInformation("[MenuDebug] Menu Allowed: {MenuName} ({Permission})", m.Name, checkPermission);
                    }
                    else
                    {
                        _logger.LogInformation("[MenuDebug] Menu Denied: {MenuName} ({Permission})", m.Name, checkPermission);
                    }
                    return hasPermission;
                }

                // 2. 无权限标识的菜单 (通常为目录或公开菜单)
                // 直接放行，以免阻断子菜单的树形构建 (TreeHelper 从 root=0 开始构建，如果父节点被过滤，子节点也会丢失)
                // (前端通常会自动隐藏无子节点的目录)
                _logger.LogInformation("[MenuDebug] Menu Passed (No Permission): {MenuName}", m.Name);
                return true;
            }).ToList();

            _logger.LogInformation("[MenuDebug] Filtered Menus Count: {MenuCount}", filteredList.Count);

            var dtoList = _mapper.Map<List<MenusClientDto>>(filteredList);

            return TreeExtensions.BuildTree(dtoList, 0, x => x.ParentId, x => x.Id, (p, c) => p.Children = c);
        }

        /// <summary>
        /// 返回指定角色所有菜单目录树
        /// </summary>
        public async Task<IEnumerable<MenuRolesDto>> QueryListByRoleIdAsync(int roleId)
        {
            //连接数据库
            _repository.BypassQueryFilters();

            //获取角色的Claim
            List<Claim> claims = [];
            if (roleId > 0)
            {
                var role = await _roleManager.FindByIdAsync(roleId.ToString());
                if (role != null)
                {
                    var roleClaims = await _roleManager.GetClaimsAsync(role);
                    claims.AddRange(roleClaims);
                }
            }

            var allList = await _repository.Query<Menus>()

                .Where(x => !x.IsDeleted && !x.IsHidden)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            // 手动映射与处理
            var dtoList = new List<MenuRolesDto>();
            foreach (var m in allList)
            {
                // if (!m.IsActive) continue; // 允许在授权中查看未激活的菜单？通常是的。

                var dto = new MenuRolesDto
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
                    // 从 Resource 字段解析可用动作；未配置时回退默认集（CRUD + auth）
                    var actions = ParseResourceActions(m.Resource);

                    // 解析动态权限基准 (处理 :channelId)
                    var resolvedBasePermission = m.Permission;
                    if (m.ChannelId > 0)
                    {
                        resolvedBasePermission = resolvedBasePermission.Replace(":channelId", m.ChannelId.ToString())
                                                                     .Replace("{channelId}", m.ChannelId.ToString());
                    }

                    // 统一拼接规则：view/show 视为基础读取（权限码即菜单自身权限串）；
                    // 其余动作若菜单权限以 ":view" 结尾则替换末尾 ":view" 再拼动作（identity:role:view -> identity:role:edit），
                    // 否则直接在串后追加 ":动作"。
                    foreach (var action in actions)
                    {
                        var isBaseRead = action is "view" or "show";
                        string permString = isBaseRead
                            ? resolvedBasePermission
                            : resolvedBasePermission.EndsWith(":view", StringComparison.OrdinalIgnoreCase)
                                ? resolvedBasePermission[..^5] + ":" + action
                                : resolvedBasePermission + ":" + action;

                        var isSelected = claims.Any(x => x.Value == permString);

                        dto.Resource.Add(new MenuResourcesDto
                        {
                            Name = action,
                            Title = PermissionActions.GetTitle(action),
                            Permission = permString,
                            IsSelected = isSelected
                        });
                    }
                }

                dtoList.Add(dto);
            }

            return TreeExtensions.BuildTree(dtoList, 0, x => x.ParentId, x => x.Id, (p, c) => p.Children = c);
        }

        /// <summary>
        /// 从菜单 <c>Resource</c> 字段解析可用动作标识（逗号分隔，如 "show,view,delete"）。
        /// 未配置时回退默认动作集（CRUD + auth）；动作标识不做合法性强校验（开放模型允许注册表外动作）。
        /// <para><c>show</c> 与 <c>view</c> 在当前授权模型下都映射到基础读取权限，前端若同时展示会造成重复，
        /// 因此这里统一规范为 <c>view</c> 后再去重。</para>
        /// </summary>
        private static IEnumerable<string> ParseResourceActions(string? resource)
        {
            if (string.IsNullOrWhiteSpace(resource))
            {
                return new[] { "view", "add", "edit", "delete", "auth" };
            }

            return resource.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim().ToLowerInvariant())
                .Distinct()
                .Where(p => !string.IsNullOrEmpty(p))
                .Select(static p => p == "show" ? "view" : p)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// 是否为「纯只读」权限码：以 :view / .view 结尾，或为只读页码白名单
        /// （与 AuditorRoleClaimSeeder.ReadOnlyPagePermissions / 前端 isReadOnly 口径一致：
        /// 动作名即页面本身、语义只读的 devtool 页码）。
        /// 用于只读演示用户菜单放行判定：全部权限码均只读 → 视为只读用户。
        /// </summary>
        private static bool IsViewOnlyPermission(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            var lowered = value.ToLowerInvariant();
            // 剔除非权限声明（claim 可能混入身份类声明，如 role name 等）
            if (!lowered.Contains(':'))
            {
                return false;
            }
            return lowered.EndsWith(":view", StringComparison.Ordinal)
                || lowered.EndsWith(".view", StringComparison.Ordinal)
                || lowered == "system:devtool:codegen"
                || lowered == "system:devtool:components";
        }


        /// <summary>
        /// 新增菜单 (自动计算Path/Level)
        /// </summary>
        public async Task<Menus> AddAsync(Menus menu)
        {
            _repository.BypassQueryFilters();

            // 1. 校验父节点
            Menus? parent = null;
            if (menu.ParentId > 0)
            {
                parent = await _repository.FindAsync<Menus>(menu.ParentId)
                    ?? throw new ResponseException(_textProvider.Get("Identity.Menu.ParentNotFound", menu.ParentId));
            }

            // 2. 校验标识重复 (Code)
            if (string.IsNullOrEmpty(menu.Code))
            {
                throw new ResponseException(_textProvider.Get("Identity.Menu.CodeRequired"));
            }

            var exists = await _repository.ExistsAsync<Menus>(x => x.Code == menu.Code);
            if (exists)
            {
                throw new ResponseException(_textProvider.Get("Identity.Menu.CodeExists", menu.Code));
            }

            // 3. 计算 Level
            menu.Level = (parent?.Level ?? 0) + 1;

            // 4. 保存获取 ID
            await _repository.AddAsync(menu);

            // 5. 计算并更新 Path
            // Path 格式: ,1,5,
            menu.Path = parent != null ? $"{parent.Path}{menu.Id}," : $",{menu.Id},";

            await SaveAsync(); // 二次保存 Path

            return menu;
        }

        /// <summary>
        /// 更新菜单 (自动处理Path变更)
        /// </summary>
        /// <remarks>
        /// 显式逐字段回写：新增字段必须同步加入下方"更新属性"的赋值清单，
        /// 否则前端已提交的字段会被静默丢弃（历史教训：Redirect/IsKeepAlive/IsAffix/Badge/IsHidden/ChannelId 曾漏回写）。
        /// </remarks>
        public async Task<bool> UpdateAsync(Menus menu)
        {
            _repository.BypassQueryFilters();

            // 从当前上下文重新获取现有实体以确保跟踪和原始值
            var existing = await _repository.FindAsync<Menus>(menu.Id)
                ?? throw new ResponseException(_textProvider.Get("Identity.Menu.NotFound", menu.Id));

            // 检查系统菜单约束
            if (existing.IsSystem)
            {
                // 防止修改系统菜单的关键字段
                // 允许: Name (显示名称), SortOrder (排序), Icon (图标), Description (描述), IsActive (激活状态)
                // 禁止: Code, Permission, RouterPath, Component, ParentId, LinkUrl, Controller, Resource

                if (existing.Code != menu.Code)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.CodeImmutable"));
                }

                if (existing.Permission != menu.Permission)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.PermissionImmutable"));
                }

                if (existing.RouterPath != menu.RouterPath)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.RouterPathImmutable"));
                }

                if (existing.Component != menu.Component)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.ComponentImmutable"));
                }

                // M4: 系统菜单父级锁——恢复校验，防止系统菜单被挂到任意节点破坏核心结构
                if (existing.ParentId != menu.ParentId)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.ParentImmutable"));
                }
            }

            var oldParentId = existing.ParentId;
            var oldPath = existing.Path;

            // 1. 校验标识重复 (如果修改了 Code)
            if (menu.Code != existing.Code)
            {
                var exists = await _repository.ExistsAsync<Menus>(x => x.Code == menu.Code && x.Id != menu.Id);
                if (exists)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.CodeExists", menu.Code));
                }
            }

            // 更新属性（M1：显式逐字段回写，补全 Redirect/IsKeepAlive/IsAffix/Badge/IsHidden/ChannelId）
            existing.Name = menu.Name;
            existing.NameKey = menu.NameKey;
            existing.SubTitle = menu.SubTitle;
            existing.Code = menu.Code;
            existing.Permission = menu.Permission;
            existing.Icon = menu.Icon;
            existing.LinkUrl = menu.LinkUrl;
            existing.Component = menu.Component;
            existing.RouterPath = menu.RouterPath;
            existing.Redirect = menu.Redirect;
            existing.SortOrder = menu.SortOrder;
            existing.IsActive = menu.IsActive;
            existing.Description = menu.Description;
            existing.IsKeepAlive = menu.IsKeepAlive;
            existing.IsAffix = menu.IsAffix;
            existing.Badge = menu.Badge;
            existing.IsHidden = menu.IsHidden;
            existing.ChannelId = menu.ChannelId;
            existing.Resource = menu.Resource; // 动作清单（新授权动作来源，M3 保留）
            // M3：Controller 遗留字段已在实体删除，此处不再回写
            // 注意: IsSystem 通常不能通过更新进行更改，或者只能由超级管理员更改。假设已映射。

            // 2. 处理父级变更 -> 级联更新 Path
            if (menu.ParentId != oldParentId)
            {
                if (menu.ParentId == menu.Id)
                {
                    throw new ResponseException(_textProvider.Get("Common.MoveIntoSelf"));
                }

                existing.ParentId = menu.ParentId;
                // ((Domain.Abstractions.Entities.CategoryEntity<int>)existing).ParentId = menu.ParentId; // 同步基类 - 不再需要，因为隐藏属性已移除

                // 校验新父级不能是自己的子孙
                if (menu.ParentId > 0)
                {
                    var newParent = await _repository.FindAsync<Menus>(menu.ParentId)
                         ?? throw new ResponseException(_textProvider.Get("Identity.Menu.ParentNotFound", menu.ParentId));

                    if (newParent.Path != null && newParent.Path.StartsWith(oldPath ?? "UNKNOWN"))
                    {
                        throw new ResponseException(_textProvider.Get("Common.MoveIntoChild"));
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

            await _repository.UpdateAsync(existing, autoSave: false);
            return await SaveAsync();
        }

        /// <summary>
        /// 级联更新子孙节点的 Path 和 Level
        /// </summary>
        private async Task UpdateChildrenPathAsync(int parentId, string? oldParentPath, string newParentPath, int newParentLevel)
        {
            if (string.IsNullOrEmpty(oldParentPath))
            {
                return;
            }

            // 查找所有以 oldParentPath 开头的子孙节点（不含自己）
            var children = await _repository.Query<Menus>()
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
        public async Task<bool> DeleteAsync(Expression<Func<Menus, bool>> funcWhere)
        {
            _repository.BypassQueryFilters();

            var listData = await _repository.Query<Menus>().Where(static x => !x.IsDeleted).ToListAsync();//查询所有数据
            var list = await _repository.Query<Menus>().Where(static x => !x.IsDeleted).Where(funcWhere).ToListAsync();
            if (list == null || list.Count == 0)
            {
                return false;
            }
            foreach (var modelt in list)
            {
                // 系统菜单保护
                if (modelt.IsSystem)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Menu.SystemMenuCannotDelete", modelt.Name));
                }
                await DeleteChilds(listData, modelt.Id);//删除子节点
                await _repository.DeleteAsync(modelt, autoSave: false);//删除当前节点
            }
            return await SaveAsync();
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByCodeAsync(string code)
        {
            var identifier = code.ToLower();
            return await _repository.ExistsAsync<Menus>(x => x.Code != null && x.Code.ToLower() == identifier);
        }

        #region 辅助私有方法
        /// <summary>
        /// 迭代循环删除
        /// </summary>
        private async Task DeleteChilds(IEnumerable<Menus> listData, int parentId)
        {
            // 内存中: ParentId 被隐藏 (int)，所以有效。
            IEnumerable<Menus> models = listData.Where(x => x.ParentId == parentId);
            foreach (var modelt in models)
            {
                await DeleteChilds(listData, modelt.Id);//迭代
                await _repository.DeleteAsync(modelt, autoSave: false);
            }
        }
        #endregion
    }
}
