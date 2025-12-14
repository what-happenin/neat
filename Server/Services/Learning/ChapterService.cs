using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using IServices.Learning;
using Microsoft.EntityFrameworkCore;
using Model.Models.Learning;
using Model.ViewModels.Learning;
using Model.ViewModels.Common;
using System.Linq.Expressions;

namespace Services.Learning
{
    /// <summary>
    /// 课程章节服务实现
    /// 说明：提供章节树的查询/新增/修改/删除能力；维护 Level/Path；保证课程一致性。
    /// </summary>
    public class ChapterService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IChapterService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取树形章节列表（用于后台管理表格）
        /// 支持关键字、启用状态、业务启用状态筛选，命中子节点时自动补全祖先节点
        /// </summary>
        public async Task<IEnumerable<ChapterDto>> GetTreeListAsync(ChapterParameter query, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = _context.Set<Chapter>().AsQueryable();

            // 课程范围限定
            if (query.CourseId.HasValue)
            {
                q = q.Where(c => c.CourseId == query.CourseId.Value);
            }

            var allData = await q.Take(1000).ToListAsync();

            // 构造过滤种子集合（关键字 + 启用状态 + 业务启用状态 的交集）
            var seedList = BuildFilteredSeedList(allData, query.Keyword, query.Enable, query.IsActive);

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
                    ? new List<Chapter>()
                    : allData.Where(c => includeIds.Contains(c.Id)).ToList();

            // 以 ParentId 作为根起点构建树
            var normalizedParentId = query.ParentId.HasValue && query.ParentId.Value == 0 ? null : query.ParentId;
            // 先平铺映射为 DTO，再在 DTO 层构建树，避免实体缺少 Children 导致无法赋值
            var flatDtos = _mapper.Map<List<ChapterDto>>(listData);
            var dtoTree = TreeHelper.BuildTree(flatDtos, normalizedParentId, d => d.ParentId, d => d.Id, (n, ch) => n.Children = ch, d => d.SortOrder);
            return dtoTree;
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// 仅返回必要字段，支持关键字过滤和数量限制
        /// </summary>
        public async Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(ChapterParameter param, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var q = _context.Set<Chapter>().AsQueryable();

            if (param.CourseId.HasValue)
            {
                q = q.Where(c => c.CourseId == param.CourseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(param.Keyword))
            {
                var kw = param.Keyword.Trim();
                q = q.Where(c => (c.Name != null && c.Name.Contains(kw))
                              || (c.Code != null && c.Code.Contains(kw)));
            }

            if (param.Enable.HasValue)
            {
                q = q.Where(c => c.Enable == param.Enable.Value);
            }

            if (param.IsActive.HasValue)
            {
                q = q.Where(c => c.IsActive == param.IsActive.Value);
            }

            var finalLimit = Math.Min(Math.Max(param.Limit, 1), 1000);
            var take = finalLimit + 1; // 多取 1 条用于判断 HasMore
            var pulled = await q.OrderBy(c => c.SortOrder).ThenBy(c => c.Id).Take(take).ToListAsync();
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
        /// 新增章节：校验父级与课程一致性，初始化 Level/Path
        /// </summary>
        public async Task<Chapter> AddAsync(Chapter chapter)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            Chapter? parent = null;
            if (chapter.ParentId.HasValue)
            {
                parent = await _context.Set<Chapter>().FindAsync(chapter.ParentId);
                if (parent == null)
                {
                    throw new ResponseException($"父级章节[{chapter.ParentId}]不存在");
                }
                if (parent.CourseId != chapter.CourseId)
                {
                    throw new ResponseException("父子章节必须属于同一课程");
                }
            }

            chapter.Level = (parent?.Level ?? 0) + 1;
            // Path 依赖 Id，需待保存后再计算
            await _context.Set<Chapter>().AddAsync(chapter);
            await SaveAsync();

            chapter.Path = parent != null ? $"{parent.Path}{chapter.Id}," : $",{chapter.Id},";
            await SaveAsync();

            await RemoveCacheAsync<Chapter>(true);
            return chapter;
        }

        /// <summary>
        /// 更新章节：支持父级变更（重算 Path/Level），课程变更（校验并级联到子孙）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, ChapterReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Chapter>().FindAsync(id)
                        ?? throw new ResponseException($"章节[{id}]不存在或已删除");

            var oldParentId = model.ParentId;
            var oldCourseId = model.CourseId;

            _mapper.Map(reqDto, model);

            // 校验父级存在与课程一致性
            Chapter? newParent = null;
            if (model.ParentId.HasValue)
            {
                newParent = await _context.Set<Chapter>().FindAsync(model.ParentId);
                if (newParent == null)
                {
                    throw new ResponseException($"父级章节[{model.ParentId}]不存在");
                }
                if (newParent.CourseId != model.CourseId)
                {
                    throw new ResponseException("父子章节必须属于同一课程");
                }
            }

            // 若父级发生变化，重算当前节点及其子孙的 Path/Level
            if (oldParentId != model.ParentId)
            {
                await UpdateNodePathAsync(model, model.ParentId);
            }

            // 若课程发生变化，需将整棵子树的 CourseId 一并更新
            if (oldCourseId != model.CourseId)
            {
                await UpdateSubTreeCourseAsync(model, model.CourseId);
            }

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Chapter>(true);
            }
            return result;
        }

        /// <summary>
        /// 删除章节（非级联）：存在子章节或已关联内容时禁止删除
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Chapter, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var targets = await _context.Set<Chapter>().Where(funcWhere).ToListAsync();
            if (!targets.Any()) return false;

            foreach (var chapter in targets)
            {
                // 子章节校验
                var hasChildren = await _context.Set<Chapter>().AnyAsync(c => c.ParentId == chapter.Id);
                if (hasChildren)
                {
                    var name = string.IsNullOrWhiteSpace(chapter.Name) ? chapter.Id.ToString() : chapter.Name!;
                    throw new ResponseException($"章节[{name}]存在子章节，不允许删除");
                }

                // 内容关联校验
                var hasContents = await _context.Set<Content>().AnyAsync(c => c.ChapterId == chapter.Id);
                if (hasContents)
                {
                    var name = string.IsNullOrWhiteSpace(chapter.Name) ? chapter.Id.ToString() : chapter.Name!;
                    throw new ResponseException($"章节[{name}]已关联内容，不允许删除");
                }
            }

            _context.RemoveRange(targets);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Chapter>(true);
            }
            return result;
        }

        #region 私有辅助方法

        private List<Chapter>? BuildFilteredSeedList(List<Chapter> allData, string? keyword, bool? enable, bool? isActive)
        {
            List<Chapter>? seedList = null;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                seedList = allData.Where(c => (c.Name != null && c.Name.Contains(kw))
                                           || (c.Code != null && c.Code.Contains(kw))
                                           || (c.Description != null && c.Description.Contains(kw)))
                                  .ToList();
            }

            if (enable.HasValue)
            {
                var seedsByEnable = allData.Where(c => c.Enable == enable.Value).ToList();
                seedList = seedList == null
                    ? seedsByEnable
                    : seedList.Join(seedsByEnable, a => a.Id, b => b.Id, (a, b) => a).ToList();
            }

            if (isActive.HasValue)
            {
                var seedsByActive = allData.Where(c => c.IsActive == isActive.Value).ToList();
                seedList = seedList == null
                    ? seedsByActive
                    : seedList.Join(seedsByActive, a => a.Id, b => b.Id, (a, b) => a).ToList();
            }

            return seedList;
        }

        /// <summary>
        /// 重算节点及子树的 Path/Level
        /// </summary>
        private async Task UpdateNodePathAsync(Chapter node, long? newParentId)
        {
            var ctx = _context ?? throw new Exception("_context 未初始化");
            var parent = newParentId.HasValue ? await ctx.Set<Chapter>().FindAsync(newParentId) : null;

            node.Level = (parent?.Level ?? 0) + 1;
            node.Path = parent != null ? $"{parent.Path}{node.Id}," : $",{node.Id},";

            await UpdateChildrenPathAsync(node);
        }

        /// <summary>
        /// 递归更新所有子节点的 Level 和 Path
        /// </summary>
        private async Task UpdateChildrenPathAsync(Chapter parentNode)
        {
            var ctx = _context ?? throw new Exception("_context 未初始化");
            var children = await ctx.Set<Chapter>().Where(c => c.ParentId == parentNode.Id).ToListAsync();

            foreach (var child in children)
            {
                child.Level = parentNode.Level + 1;
                child.Path = $"{parentNode.Path}{child.Id},";
                await UpdateChildrenPathAsync(child);
            }
        }

        /// <summary>
        /// 将整棵子树的 CourseId 更新为新课程
        /// </summary>
        private async Task UpdateSubTreeCourseAsync(Chapter root, long newCourseId)
        {
            var ctx = _context ?? throw new Exception("_context 未初始化");
            // 更新根节点
            root.CourseId = newCourseId;

            // 递归更新所有子孙
            var children = await ctx.Set<Chapter>().Where(c => c.ParentId == root.Id).ToListAsync();
            foreach (var child in children)
            {
                await UpdateSubTreeCourseAsync(child, newCourseId);
            }
        }

        #endregion
    }
}
