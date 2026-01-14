using AutoMapper;
using DBFactory.Database;
using IServices;
using IServices.System;
using Model.Dtos.System;
using Model.Entities.System;
using Common.Enums;
using Common.Infrastructure.Cache;
using Common.Helpers;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Common.Extensions;
using DBFactory.Abstractions;

namespace Services.System
{
    /// <summary>
    /// 组织架构服务实现
    /// 
    /// 设计说明：
    /// - 树形结构管理：采用后端构建树 (TreeHelper) + 路径枚举 (Materialized Path)
    /// - 路径规范：Path 格式为 ",1,5," (首尾逗号)，便于 StartsWith 查询子孙
    /// - 权限控制：严格遵循 DataScope 过滤，但特定管理接口可能需要绕过过滤器 (BypassQueryFilters)
    /// </summary>
    public class SysOrgService(IDbContextFactory contentFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contentFactory, cacheService), ISysOrgService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取组织树列表
        /// </summary>
        public async Task<IEnumerable<SysOrgDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            if (_context is IDataPermissionContext dataContext)
            {
                dataContext.BypassQueryFilters = true;
            }
            var query = _context.Set<SysOrg>().AsNoTracking().AsQueryable();

            // 1. 获取全量数据 (对于组织表，数据量通常不大，全量加载性能可控)
            // 如果数据量巨大，需改为类似 QuestionCategoryService 的"搜索种子 + 祖先补全"策略
            // 这里为了简单和通用性，暂采用内存过滤，但如果是搜索模式，建议先过滤再补全
            
            var allData = await query.OrderBy(x => x.SortOrder).ToListAsync();

            // 2. 内存过滤
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                var seeds = allData.Where(c => (c.Name != null && c.Name.Contains(kw))
                                            || (c.Code != null && c.Code.Contains(kw))).ToList();

                // 补全祖先
                var includeIds = TreeHelper.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            if (isActive.HasValue)
            {
                // 状态过滤：采用“种子+祖先”策略，确保树形结构完整
                // 如果仅简单过滤，会导致子节点符合条件但父节点不符合时，子节点变成孤儿（根节点）或丢失路径
                
                var seeds = allData.Where(x => x.IsActive == isActive.Value).ToList();
                var includeIds = TreeHelper.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            // 3. 构建树 (直接使用 DTO 构建，避免 Entity 缺少 Children 属性的问题)
            // 先映射为 DTO List，再 BuildTree。
            
            var dtoList = _mapper.Map<List<SysOrgDto>>(allData);
            var dtoTree = TreeHelper.BuildTree(dtoList, parentId, x => x.ParentId, x => x.Id, (n, c) => n.Children = c, x => x.SortOrder);

            return dtoTree;
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        public async Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            if (_context is IDataPermissionContext dataContext)
            {
                dataContext.BypassQueryFilters = true;
            }
            var query = _context.Set<SysOrg>().AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(c => c.Name.Contains(kw) || c.Code.Contains(kw));
            }

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            // 限制数量
            var finalLimit = Math.Min(Math.Max(limit, 1), 500);
            var take = finalLimit + 1;
            // 添加排序，确保截取的数据是预期顺序
            query = query.OrderBy(c => c.SortOrder); 
            var pulled = await query.Take(take).ToListAsync();
            var hasMore = pulled.Count > finalLimit;
            var allData = hasMore ? pulled.Take(finalLimit).ToList() : pulled;

            // 构建树
            // 1. 先映射为 SysOrgDto，确保有 Children 属性，且包含 SortOrder
            var dtoList = _mapper.Map<List<SysOrgDto>>(allData);
            
            // 2. 以 ParentId 为根构建
            var normalizedParentId = parentId.HasValue && parentId.Value == 0 ? null : parentId;
            var tree = TreeHelper.BuildTree(dtoList, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            // 3. 映射为 OptionTreeDto
            var dtoTree = _mapper.Map<List<Model.Dtos.Common.OptionTreeDto>>(tree);

            return new Model.Dtos.Common.OptionsResult<Model.Dtos.Common.OptionTreeDto>
            {
                Items = dtoTree,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        public async Task<SysOrgDto?> GetAsync(long id)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var entity = await _context.Set<SysOrg>().FindAsync(id);
            return _mapper.Map<SysOrgDto>(entity);
        }

        /// <summary>
        /// 创建组织
        /// </summary>
        public async Task<SysOrg> AddAsync(SysOrgReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = _mapper.Map<SysOrg>(reqDto);

            // 1. 校验父节点
            SysOrg? parent = null;
            if (entity.ParentId.HasValue && entity.ParentId.Value > 0)
            {
                parent = await _context.Set<SysOrg>().FindAsync(entity.ParentId.Value)
                    ?? throw new ResponseException($"父级组织[{entity.ParentId}]不存在");
            }
            else
            {
                entity.ParentId = null; // 规范化根节点 ParentId
            }

            // 2. 校验同级名称重复
            var exists = await _context.Set<SysOrg>().AnyAsync(x => x.ParentId == entity.ParentId && x.Name == entity.Name);
            if (exists) throw new ResponseException($"同级下已存在名称为[{entity.Name}]的组织");

            // 3. 计算 Level
            entity.Level = (parent?.Level ?? 0) + 1;

            // 4. 保存获取 ID
            await base.AddAsync(entity);

            // 5. 计算并更新 Path
            entity.Path = parent != null ? $"{parent.Path}{entity.Id}," : $",{entity.Id},";
            await SaveAsync(); // 二次保存 Path

            return entity;
        }

        /// <summary>
        /// 更新组织
        /// </summary>
        public async Task<bool> UpdateAsync(long id, SysOrgReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<SysOrg>().FindAsync(id)
                ?? throw new ResponseException($"组织[{id}]不存在");

            var oldParentId = entity.ParentId;
            var oldPath = entity.Path;

            _mapper.Map(reqDto, entity);
            
            // 规范化 ParentId
            if (entity.ParentId == 0) entity.ParentId = null;
            if (entity.ParentId == id) throw new ResponseException("父级不能是自己");

            // 1. 校验同级名称重复 (排除自己)
            var exists = await _context.Set<SysOrg>().AnyAsync(x => x.ParentId == entity.ParentId && x.Name == entity.Name && x.Id != id);
            if (exists) throw new ResponseException($"同级下已存在名称为[{entity.Name}]的组织");

            // 2. 处理父级变更 -> 级联更新 Path
            if (oldParentId != entity.ParentId)
            {
                // 校验新父级不能是自己的子孙
                if (entity.ParentId.HasValue)
                {
                    var newParent = await _context.Set<SysOrg>().FindAsync(entity.ParentId.Value)
                         ?? throw new ResponseException($"父级组织[{entity.ParentId}]不存在");
                    
                    if (newParent.Path != null && newParent.Path.StartsWith(oldPath ?? "UNKNOWN"))
                    {
                        throw new ResponseException("不能将节点移动到自己的子节点下");
                    }

                    entity.Level = newParent.Level + 1;
                    entity.Path = $"{newParent.Path}{entity.Id},";
                }
                else
                {
                    entity.Level = 1;
                    entity.Path = $",{entity.Id},";
                }

                // 级联更新子孙节点的 Path 和 Level
                await UpdateChildrenPathAsync(id, oldPath, entity.Path, entity.Level);
            }

            return await base.UpdateAsync(entity);
        }

        /// <summary>
        /// 删除组织
        /// </summary>
        public async Task<bool> DeleteAsync(long id)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<SysOrg>().FindAsync(id);
            if (entity == null) return false;

            // 1. 校验是否有子节点
            var hasChildren = await _context.Set<SysOrg>().AnyAsync(x => x.ParentId == id);
            if (hasChildren) throw new ResponseException($"组织[{entity.Name}]下存在子组织，禁止删除");

            // 2. 校验是否有用户关联 (SysUserOrg 或 ApplicationUser.OrgId)
            var hasUsers = await _context.Set<ApplicationUser>().AnyAsync(u => u.OrgId == id);
            if (hasUsers) throw new ResponseException($"组织[{entity.Name}]下存在关联用户，禁止删除");

            // 3. 执行删除
            _context.Remove(entity);
            return await SaveAsync();
        }

        #region 私有辅助方法

        /// <summary>
        /// 级联更新子孙节点的 Path 和 Level
        /// </summary>
        /// <param name="parentId">当前节点ID</param>
        /// <param name="oldParentPath">旧的完整 Path</param>
        /// <param name="newParentPath">新的完整 Path</param>
        /// <param name="newParentLevel">新的 Level</param>
        private async Task UpdateChildrenPathAsync(long parentId, string? oldParentPath, string newParentPath, int newParentLevel)
        {
            if (string.IsNullOrEmpty(oldParentPath)) return;

            // 查找所有以 oldParentPath 开头的子孙节点（不含自己，因为自己已经更新了）
            // 注意：这里需要精确匹配子孙。oldParentPath 应该是 ",1,5," 格式
            var children = await _context.Set<SysOrg>()
                .Where(x => x.Path != null && x.Path.StartsWith(oldParentPath) && x.Id != parentId)
                .ToListAsync();

            foreach (var child in children)
            {
                // 替换 Path 前缀
                // 例如: OldPath=",1,5,", NewPath=",1,8,5,", ChildPath=",1,5,12," -> ",1,8,5,12,"
                if (child.Path != null)
                {
                    var suffix = child.Path.Substring(oldParentPath.Length);
                    child.Path = $"{newParentPath}{suffix}";
                    
                    // 重新计算 Level: 
                    // ChildLevel = ParentLevel + (ChildDepth - ParentDepth)
                    // 或者简单点：根据 Path 的逗号数量计算？
                    // 最稳妥：相对层级差不变
                    // child.Level = child.Level + (newParentLevel - oldParentLevel); // 这里的 oldParentLevel 没传进来，略麻烦
                    
                    // 简单粗暴：根据 Path 计算 Level (逗号数 - 1)
                    child.Level = child.Path.Count(c => c == ',') - 1;
                }
            }
        }

        #endregion
    }
}
