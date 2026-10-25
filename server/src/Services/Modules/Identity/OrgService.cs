using AutoMapper;
using DataAccess.Repositories;
using Contracts.Modules.Identity;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Microsoft.EntityFrameworkCore;
using Core.Extensions;
using Domain.Entities.Identity;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 组织架构服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责部门、公司等组织结构管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class OrgService(Repository repository, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
        : BaseService(repository, cacheService), IOrgService
    {
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 获取组织树列表
        /// </summary>
        public async Task<IEnumerable<OrgDto>> GetTreeAsync(string? keyword = null, bool? isActive = null, long? parentId = null)
        {
            _repository.BypassQueryFilters();
            var query = _repository.Query<OrgUnit>(asNoTracking: true);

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
                var includeIds = TreeExtensions.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            if (isActive.HasValue)
            {
                // 状态过滤：采用“种子+祖先”策略，确保树形结构完整
                // 如果仅简单过滤，会导致子节点符合条件但父节点不符合时，子节点变成孤儿（根节点）或丢失路径

                var seeds = allData.Where(x => x.IsActive == isActive.Value).ToList();
                var includeIds = TreeExtensions.CollectSelfAndAncestors(allData, seeds, x => x.Id, x => x.ParentId);
                allData = allData.Where(x => includeIds.Contains(x.Id)).ToList();
            }

            // 3. 构建树 (直接使用 DTO 构建，避免 Entity 缺少 Children 属性的问题)
            // 先映射为 DTO List，再 BuildTree。

            var dtoList = _mapper.Map<List<OrgDto>>(allData);
            var dtoTree = TreeExtensions.BuildTree(dtoList, parentId, x => x.ParentId, x => x.Id, (n, c) => n.Children = c, x => x.SortOrder);

            return dtoTree;
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        public async Task<OptionsResult<OptionTreeDto>> GetOptionsAsync(string? keyword = null, long? parentId = null, bool? isActive = null, int limit = 500)
        {
            _repository.BypassQueryFilters();
            var query = _repository.Query<OrgUnit>(asNoTracking: true);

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
            // 1. 先映射为 OrgDto，确保有 Children 属性，且包含 SortOrder
            var dtoList = _mapper.Map<List<OrgDto>>(allData);

            // 2. 以 ParentId 为根构建
            var normalizedParentId = parentId.HasValue && parentId.Value == 0 ? null : parentId;
            var tree = TreeExtensions.BuildTree(dtoList, normalizedParentId, c => c.ParentId, c => c.Id, (n, ch) => n.Children = ch, c => c.SortOrder);

            // 3. 映射为 OptionTreeDto
            var dtoTree = _mapper.Map<List<OptionTreeDto>>(tree);

            return new OptionsResult<OptionTreeDto>
            {
                Items = dtoTree,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        public async Task<OrgDto?> GetAsync(long id)
        {
            var entity = await _repository.FindAsync<OrgUnit>(id);
            return _mapper.Map<OrgDto>(entity);
        }

        /// <summary>
        /// 创建组织
        /// </summary>
        public async Task<OrgUnit> AddAsync(OrgReqDto reqDto)
        {
            var entity = _mapper.Map<OrgUnit>(reqDto);

            // 1. 校验父节点
            OrgUnit? parent = null;
            if (entity.ParentId.HasValue && entity.ParentId.Value > 0)
            {
                parent = await _repository.FindAsync<OrgUnit>(entity.ParentId.Value)
                    ?? throw new ResponseException(_textProvider.Get("Identity.Org.ParentNotFound", entity.ParentId));
            }
            else
            {
                entity.ParentId = null; // 规范化根节点 ParentId
            }

            // 2. 校验同级名称重复
            var exists = await _repository.ExistsAsync<OrgUnit>(x => x.ParentId == entity.ParentId && x.Name == entity.Name);
            if (exists)
            {
                throw new ResponseException(_textProvider.Get("Identity.Org.NameDuplicate", entity.Name));
            }

            // 3. 计算 Level
            entity.Level = (parent?.Level ?? 0) + 1;

            // 4. 保存获取 ID
            await _repository.AddAsync(entity);

            // 5. 计算并更新 Path
            entity.Path = parent != null ? $"{parent.Path}{entity.Id}," : $",{entity.Id},";
            await SaveAsync(); // 二次保存 Path

            return entity;
        }

        /// <summary>
        /// 更新组织
        /// </summary>
        public async Task<bool> UpdateAsync(long id, OrgReqDto reqDto)
        {
            var entity = await _repository.FindAsync<OrgUnit>(id)
                ?? throw new ResponseException(_textProvider.Get("Identity.Org.NotFound", id));

            var oldParentId = entity.ParentId;
            var oldPath = entity.Path;

            _mapper.Map(reqDto, entity);

            // 规范化 ParentId
            if (entity.ParentId == 0)
            {
                entity.ParentId = null;
            }

            if (entity.ParentId == id)
            {
                throw new ResponseException(_textProvider.Get("Common.MoveIntoSelf"));
            }

            // 1. 校验同级名称重复 (排除自己)
            var exists = await _repository.ExistsAsync<OrgUnit>(x => x.ParentId == entity.ParentId && x.Name == entity.Name && x.Id != id);
            if (exists)
            {
                throw new ResponseException(_textProvider.Get("Identity.Org.NameDuplicate", entity.Name));
            }

            // 2. 处理父级变更 -> 级联更新 Path
            if (oldParentId != entity.ParentId)
            {
                // 校验新父级不能是自己的子孙
                if (entity.ParentId.HasValue)
                {
                    var newParent = await _repository.FindAsync<OrgUnit>(entity.ParentId.Value)
                         ?? throw new ResponseException(_textProvider.Get("Identity.Org.ParentNotFound", entity.ParentId));

                    if (newParent.Path != null && newParent.Path.StartsWith(oldPath ?? "UNKNOWN"))
                    {
                        throw new ResponseException(_textProvider.Get("Common.MoveIntoChild"));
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

            return await _repository.UpdateAsync(entity);
        }

        /// <summary>
        /// 删除组织
        /// </summary>
        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _repository.FindAsync<OrgUnit>(id);
            if (entity == null)
            {
                return false;
            }

            // 1. 校验是否有子节点
            var hasChildren = await _repository.ExistsAsync<OrgUnit>(x => x.ParentId == id);
            if (hasChildren)
            {
                throw new ResponseException(_textProvider.Get("Identity.Org.HasChildren", entity.Name));
            }

            // 2. 校验是否有用户关联 (UserOrg 多对多 或 ApplicationUser.OrgId)
            var hasUserOrgs = await _repository.ExistsAsync<UserOrg>(x => x.OrgId == id);
            if (hasUserOrgs)
            {
                throw new ResponseException(_textProvider.Get("Identity.Org.HasUserOrgs", entity.Name));
            }

            var hasUsers = await _repository.ExistsAsync<ApplicationUser>(u => u.OrgId == id);
            if (hasUsers)
            {
                throw new ResponseException(_textProvider.Get("Identity.Org.HasUsers", entity.Name));
            }

            // 3. 执行删除
            await _repository.DeleteAsync(entity, autoSave: false);
            return await SaveAsync();
        }

        /// <inheritdoc />
        public async Task<OrgUnit?> GetEntityAsync(long id)
            => await _repository.QueryAsync<OrgUnit>(x => x.Id == id);

        /// <summary>
        /// 覆盖式写入用户的附属组织归属（多对多，第 2 批打通 UserOrg 空壳）
        /// </summary>
        public async Task SetUserOrgsAsync(int userId, List<long>? orgIds)
        {
            var ids = (orgIds ?? []).Distinct().ToList();

            // 校验组织存在性：传入的组织ID必须全部有效，否则拒绝
            if (ids.Count > 0)
            {
                var existingCount = await _repository.Query<OrgUnit>(asNoTracking: true)
                    .CountAsync(o => ids.Contains(o.Id));
                if (existingCount != ids.Count)
                {
                    throw new ResponseException(_textProvider.Get("Identity.Org.InvalidOrgIds"));
                }
            }

            // 覆盖式写入：先删除旧的附属组织关联，再插入新的
            var oldOrgs = await _repository.Query<UserOrg>()
                .Where(uo => uo.UserId == userId)
                .ToListAsync();
            if (oldOrgs.Count > 0)
            {
                await _repository.DeleteRangeAsync(oldOrgs, autoSave: false);
            }

            var newOrgs = ids.Select(orgId => new UserOrg { UserId = userId, OrgId = orgId }).ToList();
            if (newOrgs.Count > 0)
            {
                await _repository.AddRangeAsync(newOrgs, autoSave: false);
            }

            await SaveAsync();
        }

        /// <summary>
        /// 获取用户当前的附属组织归属（组织ID集合）
        /// </summary>
        public async Task<List<long>> GetUserOrgsAsync(int userId)
        {
            return await _repository.Query<UserOrg>(asNoTracking: true)
                .Where(uo => uo.UserId == userId)
                .Select(uo => uo.OrgId)
                .ToListAsync();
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
            if (string.IsNullOrEmpty(oldParentPath))
            {
                return;
            }

            // 查找所有以 oldParentPath 开头的子孙节点（不含自己，因为自己已经更新了）
            // 注意：这里需要精确匹配子孙。oldParentPath 应该是 ",1,5," 格式
            var children = await _repository.Query<OrgUnit>()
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
