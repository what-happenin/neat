using Core.Extensions;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using DataAccess.Repositories;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.System
{
    /// <summary>
    /// 全国省市区服务 - 行政区划的树形查询、级联删除与批量导入
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 只负责行政区划数据本身
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class AreaService(Repository repository, ICacheService cacheService, IUnitOfWork unitOfWork, ITextProvider textProvider) : BaseService(repository, cacheService), IAreaService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>地区树的合法最大层级（省 1 / 市 2 / 区 3 / 乡镇 4）</summary>
        private const int MaxLevel = 4;

        /// <summary>改父级与删除等重操作的单次影响上限（超过拒绝，防误操作/大事务）</summary>
        private const int MaxSubtreeSize = 1000;
        /// <inheritdoc />
        public async Task<IEnumerable<AreasDto>> QueryListAsync(string cacheKey, int parentId)
        {
            return await _cacheService.GetOrSetAsync(ListCacheKey(cacheKey), async () =>
            {
                var all = await LoadAllAsync();
                return BuildTree(IndexByParent(all), parentId);
            }) ?? [];
        }

        /// <inheritdoc />
        public async Task<IEnumerable<AreasDto>> QueryListAsync(int parentId)
        {
            var all = await LoadAllAsync();
            return BuildTree(IndexByParent(all), parentId);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Areas>> GetChildrenAsync(int parentId, int top, string? orderBy)
            => await _repository.QueryListAsync<Areas>(top, x => x.ParentId == parentId, null, orderBy);

        /// <inheritdoc />
        public async Task<IEnumerable<AreasDto>> GetChildrenDtoAsync(int parentId, int top, string? orderBy)
        {
            var childList = (await _repository.QueryListAsync<Areas>(top, x => x.ParentId == parentId, null, orderBy)).ToList();
            return await FillHasChildrenAsync(childList);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<AreasDto>> GetChildrenDtoAsync(string cacheKey, int parentId, int top, string? orderBy)
        {
            var childList = (await _repository.QueryListAsync<Areas>(cacheKey, top, x => x.ParentId == parentId, null, orderBy)).ToList();
            return await FillHasChildrenAsync(childList);
        }

        /// <summary>
        /// 给子列表补 HasChildren（一次性查清这些节点各自有没有下级，避免 N+1；无下级则收起，前端不展示空的展开箭头）
        /// </summary>
        private async Task<List<AreasDto>> FillHasChildrenAsync(List<Areas> childList)
        {
            if (childList.Count == 0)
            {
                return [];
            }
            var ids = childList.Select(x => x.Id).ToList();
            var hasChildIds = await _repository.Query<Areas>(asNoTracking: true)
                .Where(x => x.ParentId.HasValue && ids.Contains(x.ParentId!.Value))
                .Select(x => x.ParentId!.Value)
                .Distinct()
                .ToListAsync();
            var hasChildSet = hasChildIds.ToHashSet();
            return childList.Select(x => new AreasDto
            {
                Id = x.Id,
                ParentId = x.ParentId ?? 0,
                Name = x.Name,
                Code = x.Code,
                Level = x.Level,
                SortOrder = x.SortOrder,
                IsActive = x.IsActive,
                CreatedTime = x.CreatedTime,
                ModifiedTime = x.ModifiedTime,
                HasChildren = hasChildSet.Contains(x.Id),
            }).ToList();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Areas>> GetChildrenAsync(string cacheKey, int parentId, int top, string? orderBy)
            => await _repository.QueryListAsync<Areas>(cacheKey, top, x => x.ParentId == parentId, null, orderBy);

        /// <inheritdoc />
        public async Task<Areas?> GetEntityAsync(int id)
            => await _repository.QueryAsync<Areas>(x => x.Id == id);

        /// <inheritdoc />
        public async Task<Areas?> GetByExactNameAsync(string name)
            => await _repository.QueryAsync<Areas>(x => x.Name != null && x.Name.Equals(name));

        /// <inheritdoc />
        public async Task<Areas?> GetByKeywordAsync(string keyword)
            => await _repository.QueryAsync<Areas>(x => x.Name != null && x.Name.Contains(keyword));

        /// <inheritdoc />
        public async Task<Areas?> GetByCodeAsync(string code)
            => await _repository.QueryAsync<Areas>(x => x.Code != null && x.Code.Equals(code));

        /// <inheritdoc />
        public async Task<IEnumerable<AreaOptionDto>> GetOptionsByParentCodeAsync(string? parentCode)
        {
            // 级联选项全局使用同一缓存键：parentCode 为空 = 省级候选
            var cacheKey = $"Area:Options:{(string.IsNullOrWhiteSpace(parentCode) ? "root" : parentCode.Trim())}";
            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                // 定位父级实体（通过 Code），取它的 Id 查一级子级
                var parentId = 0;
                if (!string.IsNullOrWhiteSpace(parentCode))
                {
                    var parent = await GetByCodeAsync(parentCode.Trim());
                    if (parent is null)
                    {
                        return new List<AreaOptionDto>();
                    }
                    parentId = parent.Id;
                }
                var children = await GetChildrenAsync(parentId, 0, null);
                return children.Select(x => new AreaOptionDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    Level = x.Level,
                    ParentId = x.ParentId ?? 0,
                    IsActive = x.IsActive,
                }).ToList();
            }) ?? [];
        }

        /// <inheritdoc />
        public async Task<Areas> CreateAsync(Areas entity)
        {
            await _repository.AddAsync(entity); // 落库并回填自增主键
            return entity;
        }

        /// <inheritdoc />
        public async Task ApplyPathAsync(Areas entity)
        {
            var parentId = entity.ParentId ?? 0;
            if (parentId <= 0)
            {
                entity.Level = 1;
                entity.Path = $"/{entity.Id}/";
                return;
            }

            var parent = await _repository.QueryAsync<Areas>(x => x.Id == parentId)
                ?? throw new ResponseException(_textProvider.Get("System.Area.ParentNotFound", parentId));
            entity.Level = parent.Level + 1;
            entity.Path = $"{parent.Path}{entity.Id}/";
        }

        /// <inheritdoc />
        public async Task<List<Areas>> GetAncestorsAsync(Areas entity)
        {
            // 路径形如 /1/2/3/（含自身），直接解析出祖先链，避免逐级向上查库
            var ids = ParsePathIds(entity.Path);
            if (ids.Count > 0 && ids[^1] == entity.Id)
            {
                ids.RemoveAt(ids.Count - 1);
            }

            // 兜底：Path 缺失或只有自身（历史数据）时，按 ParentId 向上回溯补齐
            if (ids.Count == 0 && entity.ParentId is > 0)
            {
                ids = await WalkUpByParentIdAsync(entity.ParentId.Value);
            }

            if (ids.Count == 0)
            {
                return [];
            }

            var nodes = await _repository.Query<Areas>(asNoTracking: true)
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();
            var map = nodes.ToDictionary(x => x.Id);
            // 按 Path 顺序返回，只保留实际存在的节点（容忍脏 Path）
            return ids.Where(map.ContainsKey).Select(id => map[id]).ToList();
        }

        /// <summary>解析 Path（形如 /1/2/3/）为 ID 列表，非法片段跳过并去重</summary>
        private static List<int> ParsePathIds(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return [];
            }

            return path.Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => int.TryParse(segment, out var id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();
        }

        /// <summary>Path 不可用时的兜底：按 ParentId 向上回溯（限 10 层，防脏数据死循环）</summary>
        private async Task<List<int>> WalkUpByParentIdAsync(int parentId)
        {
            var ids = new List<int>();
            var current = parentId;
            for (var i = 0; i < 10 && current > 0; i++)
            {
                var node = await _repository.QueryAsync<Areas>(x => x.Id == current);
                if (node == null)
                {
                    break;
                }

                ids.Insert(0, node.Id);
                current = node.ParentId ?? 0;
            }

            return ids;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(Expression<Func<Areas, bool>> funcWhere)
        {
            var all = await LoadAllAsync();
            var targets = all.AsQueryable().Where(funcWhere).ToList();
            if (targets.Count == 0)
            {
                return false;
            }
            var byParent = IndexByParent(all);
            // 删除保护：有子级禁止删除。先收集所有被拒项，一次性给出完整原因，避免批量时逐个报错。
            var blocked = new List<(Areas Node, int ChildCount)>();
            foreach (var target in targets)
            {
                var childCount = byParent[target.Id].Count();
                if (childCount > 0)
                {
                    blocked.Add((target, childCount));
                }
            }
            if (blocked.Count > 0)
            {
                var reasons = string.Join("；", blocked.Take(5).Select(b => $"{b.Node.Name}[{b.ChildCount}个下级]"));
                var tail = blocked.Count > 5 ? $"（另有 {blocked.Count - 5} 项）" : "";
                throw new ResponseException(_textProvider.Get("System.Area.DeleteBlockedByChildren", reasons, tail));
            }
            await _repository.DeleteRangeAsync(targets, autoSave: false);
            return await SaveWithCacheAsync();
        }

        /// <inheritdoc />
        public async Task ReparentAsync(int areaId, int newParentId)
        {
            // 独立无跟踪加载：避免复用 Controller 已通过 _mapper.Map 改过 ParentId 的跟踪实体，
            // 否则 IndexByParent 按"内存中的新父级"构建索引，会形成假环导致 CollectSubtree 死循环
            var all = await _repository.Query<Areas>().AsNoTracking().ToListAsync();
            var node = all.FirstOrDefault(x => x.Id == areaId)
                ?? throw new ResponseException(_textProvider.Get("System.Area.NotFound", areaId));

            // 防环：目标父级必须与自身及其全部后代不同
            if (newParentId == areaId)
            {
                throw new ResponseException(_textProvider.Get("System.Area.MoveIntoSelf"));
            }
            var byParent = IndexByParent(all);
            if (newParentId > 0 && CollectSubtree(byParent, node).Any(x => x.Id == newParentId))
            {
                throw new ResponseException(_textProvider.Get("System.Area.MoveIntoChild"));
            }

            var subtree = CollectSubtree(byParent, node);
            // 规模保护：一次性移动超过上限直接拒绝，防止单请求更新数千行
            if (subtree.Count > MaxSubtreeSize)
            {
                throw new ResponseException(_textProvider.Get("System.Area.MoveSubtreeTooLarge", subtree.Count, MaxSubtreeSize));
            }

            // 计算新层级与是否超层
            var newParent = newParentId > 0
                ? all.FirstOrDefault(x => x.Id == newParentId) ?? throw new ResponseException(_textProvider.Get("System.Area.ParentNotFound", newParentId))
                : null;
            var newLevel = newParent is null ? 1 : newParent.Level + 1;
            var levelDelta = newLevel - node.Level;
            var maxSubLevel = subtree.Max(s => s.Level);
            if (maxSubLevel + levelDelta > MaxLevel)
            {
                throw new ResponseException(_textProvider.Get("System.Area.LevelTooDeep", MaxLevel));
            }

            // 事务内级联重算整棵子树：Level 统一平移 levelDelta，Path 统一替换前段前缀
            var oldPathPrefix = node.Path;
            var newPathPrefix = newParent is null ? $"/{node.Id}/" : $"{newParent.Path}{node.Id}/";
            var subtreeIds = subtree.Select(x => x.Id).ToList();
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // 1) 先在无跟踪副本上算出新值（这些副本只用于"计算"，不可直接写回）
                node.ParentId = newParentId > 0 ? newParentId : 0;
                node.Level = newLevel;
                node.Path = newPathPrefix;
                foreach (var desc in subtree.Where(s => s.Id != areaId))
                {
                    desc.Level += levelDelta;
                    // 后代 Path = 新前缀去尾 + 原 Path 中属于"自身之后"的段（Path 形如 /1/2/3/）
                    desc.Path = desc.Path.StartsWith(oldPathPrefix, StringComparison.Ordinal)
                        ? $"{newPathPrefix}{desc.Path[oldPathPrefix.Length..]}"
                        : desc.Path;
                }

                // 2) 写回必须落在"跟踪实例"上。
                //    当前请求的 DbContext 里已经跟踪着同一条地区（Controller 加载的那条，且已被映射上表单新值），
                //    若直接 UpdateRange 无跟踪副本，会抛 "another instance with the same key value for {'Id'}"
                //    （UpdateRange 会重新附加实体）；即便不报错，副本里的名称/代码等还是库里的旧值，会把表单改动覆盖掉。
                //    这里用跟踪查询取回（EF 命中已跟踪实例则复用同一对象），逐条赋新值后统一保存。
                var trackedMap = (await _repository.Query<Areas>()
                        .Where(x => subtreeIds.Contains(x.Id))
                        .ToListAsync())
                    .ToDictionary(x => x.Id);
                foreach (var calc in subtree)
                {
                    if (trackedMap.TryGetValue(calc.Id, out var entity))
                    {
                        entity.ParentId = calc.ParentId;
                        entity.Level = calc.Level;
                        entity.Path = calc.Path;
                    }
                }

                await SaveAsync();
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

            await ClearAreaCachesAsync();
        }

        /// <inheritdoc />
        public async Task<bool> ImportAsync(List<AreasImportDto> listDto)
        {
            await ImportWithSummaryAsync(listDto);
            return true;
        }

        /// <inheritdoc />
        public async Task<AreaImportResultDto> ImportWithSummaryAsync(List<AreasImportDto> listDto)
        {
            // 幂等 upsert：按 Code 判重——存在则更新名称/层级/父级/路径，不存在则新增；
            // 无 Code 的节点按自定义区划直接新增（标准导入仅 upsert 有 Code 的节点，绝不动库中无 Code 记录）
            // 批量策略：扁平化后按层级排序；新增分批 AddRange+Save 回填主键；最后统一计算 ParentId/Path 一次提交
            var flat = FlattenImport(listDto);
            if (flat.Count == 0)
            {
                return new AreaImportResultDto();
            }

            // 库中已有带 Code 的节点（一次性加载，供幂等判重 + updatedCount 统计）
            var allExisting = await LoadAllAsync();
            var existingCodes = allExisting.Where(x => !string.IsNullOrEmpty(x.Code))
                .Select(x => x.Code!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            // code -> entity（新增 + 已有统一进此字典）
            var codeToEntity = new Dictionary<string, Areas>(StringComparer.OrdinalIgnoreCase);
            foreach (var area in allExisting.Where(x => !string.IsNullOrEmpty(x.Code)))
            {
                codeToEntity[area.Code!] = area;
            }

            // 1) 按层级升序，先把不存在的 Code 插入（分批 AddRange 回填主键）
            var orderedFlat = flat.OrderBy(x => x.Level).ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
                .Where(x => !string.IsNullOrEmpty(x.Code)).ToList();
            var pendingNew = new List<Areas>();
            foreach (var node in orderedFlat)
            {
                if (codeToEntity.ContainsKey(node.Code!))
                {
                    continue;
                }
                var entity = new Areas
                {
                    ParentId = 0,
                    Name = node.Name ?? string.Empty,
                    Level = node.Level,
                    SortOrder = 99,
                    Code = node.Code,
                };
                pendingNew.Add(entity);
                codeToEntity[node.Code!] = entity;
            }

            const int BatchSize = 1000;
            for (int i = 0; i < pendingNew.Count; i += BatchSize)
            {
                await _repository.AddRangeAsync(pendingNew.Skip(i).Take(BatchSize), autoSave: false);
                await SaveAsync(); // 回填自增主键
            }
            var insertedCount = pendingNew.Count;

            // 2) 统一计算 ParentId 与 Path（父先子后，路径缓存复用），已有节点幂等更新
            var pathCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var updatedCount = 0;
            foreach (var node in orderedFlat)
            {
                if (!codeToEntity.TryGetValue(node.Code!, out var entity))
                {
                    continue;
                }
                var exists = existingCodes.Contains(node.Code!);
                var parentCode = node.Parent;
                var parentId = 0;
                if (!string.IsNullOrEmpty(parentCode) && codeToEntity.TryGetValue(parentCode, out var parent))
                {
                    parentId = parent.Id;
                }

                entity.Name = node.Name ?? entity.Name;
                entity.Level = node.Level;
                entity.IsActive = true;
                entity.ParentId = parentId;
                var parentPath = parentId > 0 && !string.IsNullOrEmpty(parentCode)
                    ? pathCache.GetValueOrDefault(parentCode, "")
                    : "";
                entity.Path = parentId > 0 ? $"{parentPath}{entity.Id}/" : $"/{entity.Id}/";
                pathCache[node.Code!] = entity.Path;

                if (exists)
                {
                    updatedCount++;
                }
            }

            // 3) 无 Code 的自定义区划：作为根级新增（沿用旧行为，逐个落库维护自身路径）
            foreach (var node in flat.Where(x => string.IsNullOrEmpty(x.Code)))
            {
                var entity = new Areas
                {
                    ParentId = 0,
                    Name = node.Name ?? string.Empty,
                    Level = 1,
                    SortOrder = 99,
                };
                await _repository.AddAsync(entity);
                entity.Path = $"/{entity.Id}/";
                await SaveAsync();
                insertedCount++;
            }

            await SaveWithCacheAsync();
            return new AreaImportResultDto { Inserted = insertedCount, Updated = updatedCount };
        }

        /// <summary>扁平化导入数据（兼容树形 children / 扁平 parent(_code)+level 两种形态），层级从数据源或计算所得</summary>
        private static List<PlattenedAreaNode> FlattenImport(List<AreasImportDto> listDto)
        {
            var result = new List<PlattenedAreaNode>();
            foreach (var root in listDto)
            {
                FlattenRecursive(root, parentCode: root.Parent ?? root.ParentCode, level: root.Level ?? 1, result);
            }
            // 去重：同一 Code 出现两次取第一条（防御脏数据）——保留首个
            return result
                .Where(x => !string.IsNullOrEmpty(x.Code))
                .GroupBy(x => x.Code!)
                .Select(g => g.First())
                .Concat(result.Where(x => string.IsNullOrEmpty(x.Code)))
                .ToList();
        }

        private static void FlattenRecursive(AreasImportDto node, string? parentCode, int level, List<PlattenedAreaNode> acc)
        {
            acc.Add(new PlattenedAreaNode
            {
                Code = node.Code,
                Name = node.Name,
                Parent = parentCode,
                Level = level,
            });
            if (node.Children is { Count: > 0 })
            {
                foreach (var child in node.Children)
                {
                    FlattenRecursive(child, node.Code, level + 1, acc);
                }
            }
        }

        /// <summary>导入扁平节点中间形态</summary>
        private sealed class PlattenedAreaNode
        {
            public string? Code { get; set; }
            public string? Name { get; set; }
            public string? Parent { get; set; }
            public int Level { get; set; } = 1;
        }

        /// <inheritdoc />
        public Task SetImportStatusAsync(string jobId, AreaImportStatusDto status)
            => _cacheService.SetAsync(ImportStatusCacheKey(jobId), status, TimeSpan.FromHours(24));

        /// <inheritdoc />
        public Task<AreaImportStatusDto?> GetImportStatusAsync(string jobId)
            => _cacheService.GetAsync<AreaImportStatusDto>(ImportStatusCacheKey(jobId));

        private static string ImportStatusCacheKey(string jobId)
            => $"Area:Import:{jobId}";

        private static string ListCacheKey(string scope) => $"{nameof(Areas)}:List:{scope}";

        private async Task<List<Areas>> LoadAllAsync()
            => await _repository.Query<Areas>().ToListAsync();

        /// <summary>按父级建立索引；ParentId 为空的历史数据不参与树形组织</summary>
        private static ILookup<int, Areas> IndexByParent(IEnumerable<Areas> all)
            => all.Where(static a => a.ParentId.HasValue).ToLookup(static a => a.ParentId!.Value);

        /// <summary>自根节点向下拼装目录树（子节点按排序值升序）</summary>
        private static List<AreasDto> BuildTree(ILookup<int, Areas> byParent, int parentId)
        {
            var nodes = new List<AreasDto>();
            foreach (var model in byParent[parentId].OrderByBatch("SortOrder"))
            {
                var children = BuildTree(byParent, model.Id);
                var node = new AreasDto
                {
                    Id = model.Id,
                    ParentId = model.ParentId ?? 0,
                    Name = model.Name,
                    Level = model.Level,
                    SortOrder = model.SortOrder,
                    IsActive = model.IsActive,
                    CreatedTime = model.CreatedTime,
                    ModifiedTime = model.ModifiedTime,
                    // 是否有子级：由真实子级决定（自定义区划也有可能带下级），供前端展示展开箭头
                    HasChildren = children.Count > 0,
                };
                node.Children.AddRange(children);
                nodes.Add(node);
            }
            return nodes;
        }

        /// <summary>广度优先收集某节点及其全部后代（visited 去重，防御环数据导致的无限循环）</summary>
        private static List<Areas> CollectSubtree(ILookup<int, Areas> byParent, Areas root)
        {
            var collected = new List<Areas> { root };
            var visited = new HashSet<int> { root.Id };
            var pending = new Queue<Areas>();
            pending.Enqueue(root);
            while (pending.Count > 0)
            {
                foreach (var child in byParent[pending.Dequeue().Id])
                {
                    if (!visited.Add(child.Id))
                    {
                        continue; // 已被收集过（防脏数据环），跳过避免死循环
                    }
                    collected.Add(child);
                    pending.Enqueue(child);
                }
            }
            return collected;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<AreasDto>> SearchAsync(string? keyword, int? level, bool? isActive, int? parentId)
        {
            var all = await LoadAllAsync();
            var byId = all.ToDictionary(x => x.Id);
            var keywordTrim = keyword?.Trim();

            // 命中条件：关键字（名称/Code）+ 级别 + 状态 + 上级，全部可空
            var hits = all.Where(x =>
                    (string.IsNullOrEmpty(keywordTrim)
                     || x.Name.Contains(keywordTrim, StringComparison.OrdinalIgnoreCase)
                     || (x.Code != null && x.Code.Contains(keywordTrim, StringComparison.OrdinalIgnoreCase)))
                && (!level.HasValue || x.Level == level)
                && (!isActive.HasValue || x.IsActive == isActive)
                && (!parentId.HasValue || (x.ParentId ?? 0) == parentId))
                .ToList();

            if (hits.Count == 0)
            {
                return [];
            }

            // 化简树：命中节点 + 其全部祖先链构成（祖先仅作路径展开定位，命中节点标记 IsMatched）
            var need = new Dictionary<int, AreasDto>();
            void Ensure(int id, bool matched)
            {
                if (!byId.TryGetValue(id, out var area))
                {
                    return;
                }
                if (need.TryGetValue(id, out var existing))
                {
                    if (matched)
                    {
                        existing.IsMatched = true;
                    }
                    return;
                }
                var dto = new AreasDto
                {
                    Id = area.Id,
                    ParentId = area.ParentId ?? 0,
                    Name = area.Name,
                    Code = area.Code,
                    Level = area.Level,
                    SortOrder = area.SortOrder,
                    IsActive = area.IsActive,
                    CreatedTime = area.CreatedTime,
                    ModifiedTime = area.ModifiedTime,
                    IsMatched = matched,
                };
                need[id] = dto;
                var pid = area.ParentId ?? 0;
                if (pid > 0)
                {
                    Ensure(pid, false); // 先确保祖先入树
                }
            }
            foreach (var hit in hits)
            {
                Ensure(hit.Id, true);
            }

            // 组装树：绕过无祖先的作为根；Children 仅保留化简树内的节点
            var roots = new List<AreasDto>();
            foreach (var dto in need.Values)
            {
                if (dto.ParentId <= 0 || !need.TryGetValue(dto.ParentId, out _))
                {
                    roots.Add(dto);
                    continue;
                }
                need[dto.ParentId].Children.Add(dto);
            }
            // HasChildren 以化简树内的真实子级为准（无则收起箭头，避免点到空白）
            foreach (var dto in need.Values)
            {
                if (dto.Children.Count > 0)
                {
                    dto.HasChildren = true;
                }
                dto.Children.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));
            }
            roots.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));
            return roots;
        }

        /// <inheritdoc />
        public async Task<bool> SaveWithCacheAsync()
        {
            var saved = await SaveAsync();
            if (saved)
            {
                await ClearAreaCachesAsync();
            }
            return saved;
        }

        /// <summary>
        /// 清理地区全部相关缓存：列表/详情（Areas:List/Show）与级联选项（Area:Options:*）。
        /// </summary>
        /// <remarks>
        /// 级联选项缓存键前缀为 <c>Area:Options</c>（单数 Area），与仓储按类名清理的 <c>Areas:List</c> 前缀不一致，
        /// 必须单独清理，否则改父级/停用后业务表单的下拉不会刷新。
        /// </remarks>
        private async Task ClearAreaCachesAsync()
        {
            await _repository.RemoveCacheAsync<Areas>(true);
            await _cacheService.RemovePatternAsync("Area:Options");
        }
    }
}
