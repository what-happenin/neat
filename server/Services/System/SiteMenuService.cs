using AutoMapper;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using DBFactory.Database;
using IServices;
using Model.Entities.System;
using Model.Dtos.System;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Model.Dtos.Common;
using Services;

namespace Services.System
{
    /// <summary>
    /// 站点菜单接口实现
    /// </summary>
    public class SiteMenuService(IDbContextFactory contentFactory, ICacheService cacheService, IMapper mapper) : BaseService(contentFactory, cacheService), ISiteMenuService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取菜单树列表
        /// </summary>
        public async Task<IEnumerable<SiteMenusDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<SiteMenus>().AsNoTracking().AsQueryable();

            // 1. 获取全量数据
            var allData = await query.OrderBy(x => x.SortOrder).ToListAsync();

            // 2. 内存过滤
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                var seeds = allData.Where(c => (c.Name != null && c.Name.Contains(kw))
                                            || (c.SubTitle != null && c.SubTitle.Contains(kw))).ToList();

                // 补全祖先
                var includeIds = TreeHelper.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            if (isActive.HasValue)
            {
                var seeds = allData.Where(x => x.IsActive == isActive.Value).ToList();
                var includeIds = TreeHelper.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            // 3. 构建树
            var dtoList = _mapper.Map<List<SiteMenusDto>>(allData);
            var dtoTree = TreeHelper.BuildTree(dtoList, parentId, x => x.ParentId, x => x.Id, (n, c) => n.Children = c, x => x.SortOrder);
            
            return dtoTree;
        }

        /// <summary>
        /// 从缓存中返回目录树
        /// </summary>
        public async Task<IEnumerable<SiteMenusDto>> GetTreeAsync(string cacheKey, long? parentId)
        {
            string className = typeof(SiteMenus).Name;
            string classKey = $"{className}:List:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                return await GetTreeAsync(null, null, parentId);
            }) ?? [];
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        public async Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var query = _context.Set<SiteMenus>().AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(c => c.Name.Contains(kw) || (c.SubTitle != null && c.SubTitle.Contains(kw)));
            }

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            // 限制数量
            var finalLimit = Math.Min(Math.Max(limit, 1), 500);
            var take = finalLimit + 1;
            query = query.OrderBy(c => c.SortOrder); 
            var pulled = await query.Take(take).ToListAsync();
            var hasMore = pulled.Count > finalLimit;
            var allData = hasMore ? pulled.Take(finalLimit).ToList() : pulled;

            // 构建树
            var dtoList = _mapper.Map<List<SiteMenusDto>>(allData);
            
            var normalizedParentId = parentId.HasValue && parentId.Value == 0 ? null : parentId;
            var tree = TreeHelper.BuildTree(dtoList, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            var dtoTree = _mapper.Map<List<OptionTreeDto>>(tree);

            return new OptionsResult<OptionTreeDto>
            {
                Items = dtoTree,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 根据条件删除数据(迭代删除)
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<SiteMenus, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            
            // 1. 查找符合条件的节点
            var targets = await _context.Set<SiteMenus>().Where(funcWhere).ToListAsync();
            if (targets.Count == 0) return false;

            // 2. 查找所有需要删除的节点 ID (包含子孙)
            var allIdsToDelete = new HashSet<long>();
            foreach (var target in targets)
            {
                allIdsToDelete.Add(target.Id);
                // 如果有 Path，使用 Path 高效查找子孙
                if (!string.IsNullOrEmpty(target.Path))
                {
                    var children = await _context.Set<SiteMenus>()
                        .Where(x => x.Path != null && x.Path.StartsWith(target.Path) && x.Id != target.Id)
                        .Select(x => x.Id)
                        .ToListAsync();
                    foreach (var childId in children) allIdsToDelete.Add(childId);
                }
            }

            // 3. 执行批量删除
            // EF Core 7+ 支持 ExecuteDelete，但为了兼容性和级联效果，这里先用传统方式或根据项目版本
            // 既然 BaseService 里没有 ExecuteDelete 封装，我们用 RemoveRange
            var entitiesToDelete = await _context.Set<SiteMenus>().Where(x => allIdsToDelete.Contains(x.Id)).ToListAsync();
            _context.RemoveRange(entitiesToDelete);

            var result = await this.SaveAsync();
            
            // 删除缓存
            if (result)
            {
                await this.RemoveCacheAsync<SiteMenus>(true);
            }
            return result;
        }

        /// <summary>
        /// 创建菜单
        /// </summary>
        public async Task<SiteMenus> AddAsync(SiteMenusEditDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = _mapper.Map<SiteMenus>(reqDto);

            // 1. 校验父节点
            SiteMenus? parent = null;
            if (entity.ParentId.HasValue && entity.ParentId.Value > 0)
            {
                parent = await _context.Set<SiteMenus>().FindAsync(entity.ParentId.Value)
                    ?? throw new ResponseException($"父级菜单[{entity.ParentId}]不存在");
            }
            else
            {
                entity.ParentId = null;
            }

            // 2. 校验同级名称重复
            var exists = await _context.Set<SiteMenus>().AnyAsync(x => x.ParentId == entity.ParentId && x.Name == entity.Name);
            if (exists) throw new ResponseException($"同级下已存在名称为[{entity.Name}]的菜单");

            // 3. 计算 Level
            entity.Level = (parent?.Level ?? 0) + 1;

            // 4. 保存获取 ID
            await _context.Set<SiteMenus>().AddAsync(entity);
            await this.SaveAsync();

            // 5. 计算并更新 Path
            entity.Path = parent != null ? $"{parent.Path}{entity.Id}," : $",{entity.Id},";
            await SaveAsync(); // 二次保存 Path

            // 清除缓存
            await this.RemoveCacheAsync<SiteMenus>(true);

            return entity;
        }

        /// <summary>
        /// 更新菜单
        /// </summary>
        public async Task<bool> UpdateAsync(long id, SiteMenusEditDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<SiteMenus>().FindAsync(id)
                ?? throw new ResponseException($"菜单[{id}]不存在");

            var oldParentId = entity.ParentId;
            var oldPath = entity.Path;

            _mapper.Map(reqDto, entity);

            // 规范化 ParentId
            if (entity.ParentId == 0) entity.ParentId = null;
            if (entity.ParentId == id) throw new ResponseException("父级不能是自己");

            // 1. 校验同级名称重复 (排除自己)
            var exists = await _context.Set<SiteMenus>().AnyAsync(x => x.ParentId == entity.ParentId && x.Name == entity.Name && x.Id != id);
            if (exists) throw new ResponseException($"同级下已存在名称为[{entity.Name}]的菜单");

            // 2. 处理父级变更 -> 级联更新 Path
            if (oldParentId != entity.ParentId)
            {
                if (entity.ParentId.HasValue)
                {
                    var newParent = await _context.Set<SiteMenus>().FindAsync(entity.ParentId.Value)
                         ?? throw new ResponseException($"父级菜单[{entity.ParentId}]不存在");
                    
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

                await UpdateChildrenPathAsync(id, oldPath, entity.Path, entity.Level);
            }

            var result = await this.SaveAsync();
            if (result)
            {
                await this.RemoveCacheAsync<SiteMenus>(true);
            }
            return result;
        }

        private async Task UpdateChildrenPathAsync(long parentId, string? oldParentPath, string newParentPath, int newParentLevel)
        {
            if (string.IsNullOrEmpty(oldParentPath)) return;

            var children = await _context.Set<SiteMenus>()
                .Where(x => x.Path != null && x.Path.StartsWith(oldParentPath) && x.Id != parentId)
                .ToListAsync();

            foreach (var child in children)
            {
                if (child.Path != null)
                {
                    var suffix = child.Path.Substring(oldParentPath.Length);
                    child.Path = $"{newParentPath}{suffix}";
                    child.Level = child.Path.Count(c => c == ',') - 1;
                }
            }
        }
    }
}
