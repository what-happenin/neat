using AutoMapper;
using Common.Emums;
using DBFactory.Database;
using IServices;
using IServices.Learning;
using Model.Models.Learning;
using Common.Extensions;
using Model.ViewModels.Learning;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Common.Helpers;
using Model.ViewModels.Common;

namespace Services.Learning
{
    /// <summary>
    /// 课程分类服务实现
    /// 
    /// 设计说明：
    /// - 树构建在应用层内存中完成，避免数据库递归查询开销
    /// - 只读查询默认走只读库，写操作显式使用写库上下文
    /// - Level/Path 维护逻辑封装在私有方法中，保持主流程清晰
    /// - 作为"树形结构最佳实践模板"，代码职责分明、易于复制
    /// </summary>
    public class CourseCategoryService(IDbContextFactory contentFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contentFactory, cacheService), ICourseCategoryService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取树形目录列表（用于后台管理表格）
        /// 支持关键字、启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        public async Task<IEnumerable<CourseCategoryDto>> GetTreeListAsync(CourseCategoryParameter query, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var allData = await _context.Set<CourseCategory>().ToListAsync();

            // 构造过滤种子集合（关键字 + 启用状态的交集）
            var seedList = BuildFilteredSeedList(allData, query.Keyword, query.IsActive);

            // 收集种子节点及其所有祖先，确保树形完整
            var includeIds = seedList == null
                ? null
                : seedList.Count == 0
                    ? new HashSet<long>()
                    : TreeHelper.CollectSelfAndAncestors(allData, seedList, x => x.Id, x => x.ParentId);

            // 计算最终参与构树的数据集合
            var listData = includeIds == null
                ? allData
                : includeIds.Count == 0
                    ? new List<CourseCategory>()
                    : allData.Where(c => includeIds.Contains(c.Id)).ToList();

            // 以 ParentId 作为根起点构建树
            var normalizedParentId = query.ParentId.HasValue && query.ParentId.Value == 0 ? null : query.ParentId;
            var tree = TreeHelper.BuildTree(listData, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            // 映射为 DTO 树
            var dtoTree = _mapper.Map<List<CourseCategoryDto>>(tree);

            // 若需要虚拟节点，插入到树的最前面
            if (query.IncludeNone)
            {
                dtoTree.Insert(0, new CourseCategoryDto
                {
                    Id = 0,
                    Name = "请选择",
                    Description = "选择此项表示该分类为一级分类",
                    ParentId = null,
                    //Enable = true,
                    IsActive = true,
                    Children = new List<CourseCategoryDto>()
                });
            }

            return dtoTree;
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段（Id、Name、ParentId、Children），性能优化
        /// </summary>
        public async Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(CourseCategoryParameter param, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            // 应用关键字过滤和数量限制
            var q = _context.Set<CourseCategory>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.Keyword))
            {
                var kw = param.Keyword.Trim();
                q = q.Where(c => (c.Name != null && c.Name.Contains(kw))
                              || (c.Code != null && c.Code.Contains(kw)));
            }

            var finalLimit = Math.Min(Math.Max(param.Limit, 1), 500);
            var take = finalLimit + 1; // 多取 1 条用于判断 HasMore
            var pulled = await q.Take(take).ToListAsync();
            var hasMore = pulled.Count > finalLimit;
            var allData = hasMore ? pulled.Take(finalLimit).ToList() : pulled;

            // 以 ParentId 作为根起点构建轻量级树
            var normalizedParentId = param.ParentId.HasValue && param.ParentId.Value == 0 ? null : param.ParentId;
            var tree = TreeHelper.BuildTree(allData, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            // 映射为轻量级 DTO 树
            var dtoTree = _mapper.Map<List<OptionTreeDto>>(tree);

            // 若需要虚拟节点
            if (param.IncludeNone)
            {
                dtoTree.Insert(0, new OptionTreeDto
                {
                    Id = 0,
                    Name = "请选择",
                    ParentId = null,
                    Children = new List<OptionTreeDto>()
                });
            }

            return new OptionsResult<OptionTreeDto>
            {
                Items = dtoTree,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 新增分类
        /// 自动初始化 Level 和 Path 字段
        /// </summary>
        public async Task<CourseCategory> AddAsync(CourseCategory category)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            // 1) 读取父级并校验
            CourseCategory? parent = null;
            if (category.ParentId.HasValue)
            {
                parent = await _context.Set<CourseCategory>().FindAsync(category.ParentId);
                if (parent == null)
                {
                    throw new ResponseException($"父级分类[{category.ParentId}]不存在");
                }
            }

            // 2) 先确定 Level，再保存获取自增 Id
            category.Level = (parent?.Level ?? 0) + 1;
            // Path 依赖 Id，需待保存后再计算

            await _context.Set<CourseCategory>().AddAsync(category);
            await SaveAsync(); // 保存后 EF 会为 Id 赋值

            // 3) 计算 Path 并二次保存
            category.Path = parent != null ? $"{parent.Path}{category.Id}," : $",{category.Id},";
            await SaveAsync();

            await RemoveCacheAsync<CourseCategory>(true);
            return category;
        }

        /// <summary>
        /// 更新一条分类记录
        /// 若父级变更，自动重算 Level/Path 并递归更新所有子节点
        /// </summary>
        public async Task<bool> UpdateAsync(long id, CourseCategoryReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<CourseCategory>().FindAsync(id)
                        ?? throw new ResponseException($"分类[{id}]不存在或已删除");

            // 在映射前保留旧的父级ID，用于比较父级是否发生变更
            var oldParentId = model.ParentId;
            _mapper.Map(reqDto, model);

            // 若父级发生变化，需要重算 Level/Path 并递归更新子节点层级信息
            if (oldParentId != reqDto.ParentId)
            {
                await UpdateNodePathAsync(model, reqDto.ParentId);
            }

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }
            return result;
        }

        /// <summary>
        /// 删除分类（非级联）
        /// 规则：
        /// - 若存在子分类，禁止删除并提示
        /// - 若已被课程关联，禁止删除并提示
        /// - 否则仅删除匹配到的当前分类节点
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<CourseCategory, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var targets = await _context.Set<CourseCategory>().Where(funcWhere).ToListAsync();
            if (!targets.Any()) return false;

            foreach (var category in targets)
            {
                // 1) 子类校验
                var hasChildren = await _context.Set<CourseCategory>().AnyAsync(c => c.ParentId == category.Id);
                if (hasChildren)
                {
                    var name = string.IsNullOrWhiteSpace(category.Name) ? category.Id.ToString() : category.Name!;
                    throw new ResponseException($"分类[{name}]存在子分类，不允许删除");
                }

                // 2) 课程关联校验
                var hasCourses = await _context.Set<Model.Models.Course>().AnyAsync(c => c.CategoryId == category.Id);
                if (hasCourses)
                {
                    var name = string.IsNullOrWhiteSpace(category.Name) ? category.Id.ToString() : category.Name!;
                    throw new ResponseException($"分类[{name}]已关联课程，不允许删除");
                }
            }

            _context.RemoveRange(targets);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }
            return result;
        }

        #region 私有辅助方法

        /// <summary>
        /// 构造过滤种子集合（关键字 + 启用状态的交集）
        /// </summary>
        private List<CourseCategory>? BuildFilteredSeedList(List<CourseCategory> allData, string? keyword, bool? isActive)
        {
            List<CourseCategory>? seedList = null;

            // 关键字过滤
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                seedList = allData.Where(c => (c.Name != null && c.Name.Contains(kw))
                                           || (c.Code != null && c.Code.Contains(kw))
                                           || (c.Description != null && c.Description.Contains(kw)))
                                  .ToList();
            }

            // 启用状态过滤（与关键字求交集）
            if (isActive.HasValue)
            {
                var seedsByEnable = allData.Where(c => c.IsActive == isActive.Value).ToList();
                seedList = seedList == null
                    ? seedsByEnable
                    : seedList.Join(seedsByEnable, a => a.Id, b => b.Id, (a, b) => a).ToList();
            }

            return seedList;
        }

        /// <summary>
        /// 更新节点的 Level 和 Path，并递归更新所有子节点
        /// Path 格式为 ",1,3,5," 便于快速查询祖先链和子树
        /// </summary>
        private async Task UpdateNodePathAsync(CourseCategory node, long? newParentId)
        {
            var ctx = _context ?? throw new Exception("_context 未初始化");
            var parent = newParentId.HasValue ? await ctx.Set<CourseCategory>().FindAsync(newParentId) : null;

            // 重算当前节点的 Level 和 Path
            node.Level = (parent?.Level ?? 0) + 1;
            node.Path = parent != null ? $"{parent.Path}{node.Id}," : $",{node.Id},";

            // 递归更新所有子节点
            await UpdateChildrenPathAsync(node);
        }

        /// <summary>
        /// 递归更新所有子节点的 Level 和 Path
        /// </summary>
        private async Task UpdateChildrenPathAsync(CourseCategory parentNode)
        {
            var ctx = _context ?? throw new Exception("_context 未初始化");
            var children = await ctx.Set<CourseCategory>().Where(c => c.ParentId == parentNode.Id).ToListAsync();

            foreach (var child in children)
            {
                child.Level = parentNode.Level + 1;
                child.Path = $"{parentNode.Path}{child.Id},";
                await UpdateChildrenPathAsync(child);
            }
        }

        /// <summary>
        /// 递归收集指定节点的所有子孙节点（不含自身）
        /// </summary>
        private List<CourseCategory> CollectDescendants(List<CourseCategory> allCategories, long parentId)
        {
            var children = allCategories.Where(c => c.ParentId == parentId).ToList();
            var descendants = new List<CourseCategory>(children);

            foreach (var child in children)
            {
                descendants.AddRange(CollectDescendants(allCategories, child.Id));
            }

            return descendants;
        }

        #endregion
    }
}
