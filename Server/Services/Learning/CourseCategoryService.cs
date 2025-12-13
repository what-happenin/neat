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
using SkiaSharp;

namespace Services.Learning
{
    /// <summary>
    /// 课程分类服务实现
    /// 说明：
    /// - 对外提供分类的查询（树形）、更新、级联删除、缓存读取等能力。
    /// - 尽量保持只读查询默认走只读库，提高查询吞吐；涉及写操作时显式使用写库上下文。
    /// - 树构建在应用层内存中使用父子映射（ToLookup）完成，避免数据库递归查询开销。
    /// - 如分类数量极大（>10w），建议引入分页/延迟加载策略或改造为层级查询接口。
    /// </summary>
    public class CourseCategoryService(IDbContextFactory contentFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contentFactory, cacheService), ICourseCategoryService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取树形目录列表
        /// - parentId：从指定父级节点开始构建树（为空则从根节点开始）
        /// - enable：是否仅返回启用/禁用分类（为空则不按启用过滤）
        /// - keyword：按名称/编码/描述模糊搜索（为空则不按关键字过滤）
        /// - writeAndRead：读写分离开关（默认只读库）
        /// </summary>
        /// <param name="parentId">父级节点ID，为空表示从所有根节点构建</param>
        /// <param name="enable">启用状态过滤，可为空</param>
        /// <param name="keyword">关键字（Name/Code/Description 模糊匹配），可为空</param>
        /// <param name="writeAndRead">读写分离标识，默认 Read</param>
        /// <returns>树形 DTO 集合</returns>
        public async Task<IEnumerable<CourseCategoryDto>> GetTreeListAsync(long? parentId, bool? enable = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read, bool includeNone = false)
        {
            // 1. 选择读/写库上下文（只读查询默认走只读库）
            _context = _contextFactory.CreateContext(writeAndRead);

            // 2. 一次性取全量数据到内存（后续在内存完成组合过滤与“补齐祖先”）
            var allData = await _context.Set<CourseCategory>().ToListAsync();

            // 2.x 组合过滤：构造“种子集合”，最后仅调用一次 CollectSelfAndAncestors
            List<CourseCategory>? seedList = null;

            // 2.1 关键字种子
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                var seedsByKeyword = allData.Where(c => (c.Name != null && c.Name.Contains(kw))
                                                      || (c.Code != null && c.Code.Contains(kw))
                                                      || (c.Description != null && c.Description.Contains(kw)))
                                            .ToList();
                seedList = seedsByKeyword;
            }

            // 2.2 启用状态种子（与关键字求交集）
            if (enable.HasValue)
            {
                var seedsByEnable = allData.Where(c => c.Enable == enable.Value).ToList();
                seedList = seedList == null
                    ? seedsByEnable
                    : seedList.Join(seedsByEnable, a => a.Id, b => b.Id, (a, b) => a).ToList();
            }

            // 2.3 仅调用一次：收集“种子 + 祖先”得到最终包含的 Id 集合
            HashSet<long>? includeIds = null;
            if (seedList != null)
            {
                includeIds = seedList.Count == 0
                    ? new HashSet<long>()
                    : TreeHelper.CollectSelfAndAncestors(allData, seedList, x => x.Id, x => x.ParentId);
            }

            // 2.4 计算最终参与构树的数据集合
            var listData = includeIds == null
                ? allData
                : includeIds.Count == 0
                    ? new List<CourseCategory>()
                    : allData.Where(c => includeIds.Contains(c.Id)).ToList();

            // 4. 以 parentId 作为根起点（null 表示所有根）构建树
            var normalizedParentId = parentId.HasValue && parentId.Value == 0 ? null : parentId;
            var tree = TreeHelper.BuildTree(listData, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            // 5. 使用 AutoMapper 将实体树映射为 DTO 树
            var dtoTree = _mapper.Map<List<CourseCategoryDto>>(tree);

            // 6. 如果需要包含“无父级”虚拟节点（用于编辑表单），则在树的最前面插入
            if (includeNone)
            {
                dtoTree.Insert(0, new CourseCategoryDto
                {
                    Id = 0,
                    Name = "无父级",
                    Description = "选择此项表示该分类为一级分类",
                    ParentId = null,
                    Enable = true,
                    Children = new List<CourseCategoryDto>()
                });
            }

            return dtoTree;
        }

        /// <summary>
        /// 更新一条分类记录
        /// 规则：
        /// - 普通字段直接覆盖映射
        /// - 若父级变更，需重算当前节点 Level/Path，并递归更新所有子节点的 Level/Path
        /// - 成功后清理相关缓存
        /// </summary>
        /// <param name="id">分类主键ID</param>
        /// <param name="reqDto">请求 DTO</param>
        /// <returns>是否保存成功</returns>
        public async Task<bool> UpdateAsync(long id, CourseCategoryReqDto reqDto)
        {
            // 1. 写库上下文（涉及修改）
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            // 2. 读取目标实体（找不到则抛错）
            var model = await _context.Set<CourseCategory>().FindAsync(id)
                        ?? throw new ResponseException($"分类[{id}]不存在或已删除");

            // 3. 将请求 DTO 映射到实体对象（仅覆盖字段，不会立即保存）
            _mapper.Map(reqDto, model);

            // 4. 若父级发生变化，需要重算 Level/Path 并递归更新子节点层级信息
            if (model.ParentId != reqDto.ParentId)
            {
                var parent = await _context.Set<CourseCategory>().FindAsync(reqDto.ParentId);
                // Level：父级 Level + 1；Root 的 Level 从 1 开始（此处设为 (parent?.Level ?? 0) + 1）
                model.Level = (parent?.Level ?? 0) + 1;
                // Path：形如 ",1,3,5," 的路径，便于快速判断祖先链与层级查询
                model.Path = parent != null ? $"{parent.Path}{model.Id}," : $",{model.Id},";

                // 递归更新所有子节点的 Level 和 Path，保持层级信息一致
                await UpdateChildrenPathAsync(model);
            }

            // 5. 持久化改动并根据结果清理缓存（确保下次读取命中新数据）
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件级联删除分类
        /// 步骤：
        /// 1) 根据 where 条件查询首批待删分类
        /// 2) 基于完整分类表递归收集所有子孙节点（避免遗漏）
        /// 3) Distinct 去重后批量删除并保存
        /// 4) 成功后清理缓存
        /// </summary>
        /// <param name="funcWhere">删除条件表达式</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> DeleteCascadeAsync(Expression<Func<CourseCategory, bool>> funcWhere)
        {
            // 1. 写库上下文（涉及删除）
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            // 2. 查询符合条件的首批分类
            var categoriesToDelete = await _context.Set<CourseCategory>().Where(funcWhere).ToListAsync();
            if (!categoriesToDelete.Any())
            {
                return false; // 无任何匹配项，直接返回
            }

            // 3. 预先取出全量分类，用于在内存中递归查找子孙节点
            var allCategories = await _context.Set<CourseCategory>().ToListAsync();
            var fullDeleteList = new List<CourseCategory>();

            // 4. 对每一个命中的分类，收集其所有子孙节点
            foreach (var category in categoriesToDelete)
            {
                fullDeleteList.Add(category);
                var children = GetChildren(allCategories, category.Id);
                fullDeleteList.AddRange(children);
            }

            // 5. 去重后批量删除
            _context.RemoveRange(fullDeleteList.Distinct());
            var result = await SaveAsync();

            // 6. 成功则清缓存
            if (result)
            {
                await RemoveCacheAsync<CourseCategory>(true);
            }

            return result;
        }

        /// <summary>
        /// 获取树形目录列表（带缓存）
        /// 说明：缓存 key 引入完整的请求路径与查询串，保证不同筛选维度下的缓存互不干扰。
        /// </summary>
        /// <param name="cacheKey">调用方生成的唯一键（可使用 Host+Path+Query 组合）</param>
        /// <param name="parentId">父级ID，可空</param>
        /// <returns>树形 DTO 集合（来自缓存或实时构建）</returns>
        public async Task<IEnumerable<CourseCategoryDto>> GetTreeListByCacheAsync(string cacheKey, long? parentId)
        {
            string className = typeof(CourseCategory).Name;
            string classKey = $"{className}:Tree:{cacheKey}"; // 形如：CourseCategory:Tree:{host}{path}{query}

            // 通过缓存服务包装：若命中直接返回；否则执行委托并写入缓存
            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                // 注意：此处未传 enable/keyword，表明与客户端或管理端具体用法解耦
                var list = await GetTreeListAsync(parentId);
                return list;
            }) ?? [];
        }

        /// <summary>
        /// 获取客户端树形目录列表（带缓存，仅包含启用分类）
        /// 说明：与管理端区分开，默认只返回 Enable=true 的分类，便于客户端直接使用。
        /// </summary>
        /// <param name="cacheKey">调用方生成的唯一键（可使用 Host+Path+Query 组合）</param>
        /// <param name="parentId">父级ID，可空</param>
        /// <returns>客户端友好的树形 DTO 集合</returns>
        public async Task<IEnumerable<CourseCategoryClientDto>> GetClientTreeListByCacheAsync(string cacheKey, long? parentId)
        {
            string className = typeof(CourseCategory).Name;
            string classKey = $"{className}:ClientTree:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                // 1) 只读库中仅查询启用的分类
                _context = _contextFactory.CreateContext(WriteRoRead.Read);
                var listData = await _context.Set<CourseCategory>().Where(c => c.Enable).ToListAsync();

                // 2) 构建树（parentId 为起点）
                var tree = TreeHelper.BuildTree(listData, parentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

                // 3) 映射为客户端 DTO
                return _mapper.Map<IEnumerable<CourseCategoryClientDto>>(tree);
            }) ?? [];
        }

        #region 辅助私有方法

        /// <summary>
        /// 获取指定节点的所有子孙节点（不含自身）
        /// 用途：级联删除时，先收集完整的删除集合，避免遗漏孤儿节点。
        /// </summary>
        /// <param name="allCategories">全量分类集合（建议调用处缓存，避免重复查询）</param>
        /// <param name="parentId">父节点ID</param>
        /// <returns>所有子孙节点集合</returns>
        private List<CourseCategory> GetChildren(List<CourseCategory> allCategories, long parentId)
        {
            // 1) 取直接子节点
            var children = allCategories.Where(c => c.ParentId == parentId).ToList();

            // 2) 递归收集所有间接子节点
            var grandChildren = new List<CourseCategory>();
            foreach (var child in children)
            {
                grandChildren.AddRange(GetChildren(allCategories, child.Id));
            }

            // 3) 合并并返回
            children.AddRange(grandChildren);
            return children;
        }

        /// <summary>
        /// 递归更新所有子节点的 Level 与 Path
        /// 触发时机：当某节点父级变更后，需要调用以保持整棵子树的层级信息一致。
        /// </summary>
        /// <param name="parentCategory">已更新好 Level/Path 的父节点</param>
        private async Task UpdateChildrenPathAsync(CourseCategory parentCategory)
        {
            var ctx =_context ?? throw new Exception("_context 未初始化");
            // 1) 查询当前父节点的直接子节点
            var children = await ctx.Set<CourseCategory>().Where(c => c.ParentId == parentCategory.Id).ToListAsync();

            // 2) 为每个子节点重算 Level/Path，并递归处理其后代
            foreach (var child in children)
            {
                child.Level = parentCategory.Level + 1;
                child.Path = $"{parentCategory.Path}{child.Id},";
                await UpdateChildrenPathAsync(child);
            }
        }

        #endregion
    }
}
