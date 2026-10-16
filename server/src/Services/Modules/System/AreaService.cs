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
    public class AreaService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IAreaService
    {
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
                ?? throw new ResponseException($"父级地区[{parentId}]不存在");
            entity.Level = parent.Level + 1;
            entity.Path = $"{parent.Path}{entity.Id}/";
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
            foreach (var target in targets)
            {
                // 命中节点连同其全部后代一起移除，避免先查存在再逐层删
                await _repository.DeleteRangeAsync(CollectSubtree(byParent, target), autoSave: false);
            }
            return await SaveWithCacheAsync();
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
                entity.Enable = true;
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
                var node = new AreasDto
                {
                    Id = model.Id,
                    ParentId = model.ParentId ?? 0,
                    Name = model.Name,
                    Level = model.Level,
                    SortOrder = model.SortOrder
                };
                node.Children.AddRange(BuildTree(byParent, model.Id));
                nodes.Add(node);
            }
            return nodes;
        }

        /// <summary>广度优先收集某节点及其全部后代</summary>
        private static List<Areas> CollectSubtree(ILookup<int, Areas> byParent, Areas root)
        {
            var collected = new List<Areas> { root };
            var pending = new Queue<Areas>();
            pending.Enqueue(root);
            while (pending.Count > 0)
            {
                foreach (var child in byParent[pending.Dequeue().Id])
                {
                    collected.Add(child);
                    pending.Enqueue(child);
                }
            }
            return collected;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<AreaSearchDto>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return [];
            }
            var all = await LoadAllAsync();
            var keywordTrim = keyword.Trim();

            var hits = all.Where(x =>
                x.Name.Contains(keywordTrim, StringComparison.OrdinalIgnoreCase)
                || (x.Code != null && x.Code.Contains(keywordTrim, StringComparison.OrdinalIgnoreCase)));

            var byId = all.ToDictionary(x => x.Id);
            var result = new List<AreaSearchDto>();
            foreach (var hit in hits)
            {
                // 沿 ParentId 向上收集上级名称链（顶级→父级），不含自身
                var parents = new List<string>();
                var currentParentId = hit.ParentId;
                while (currentParentId.HasValue && byId.TryGetValue(currentParentId.Value, out var parent))
                {
                    parents.Insert(0, parent.Name);
                    currentParentId = parent.ParentId;
                }
                result.Add(new AreaSearchDto
                {
                    Id = hit.Id,
                    Code = hit.Code,
                    Name = hit.Name,
                    Level = hit.Level,
                    IsActive = hit.IsActive,
                    ParentNames = parents,
                });
            }
            return result;
        }

        /// <inheritdoc />
        public async Task<bool> SaveWithCacheAsync()
        {
            var saved = await SaveAsync();
            if (saved)
            {
                await _repository.RemoveCacheAsync<Areas>(true);
            }
            return saved;
        }
    }
}
