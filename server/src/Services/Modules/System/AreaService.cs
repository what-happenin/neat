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
            await ImportNodesAsync(listDto, parentId: 0, level: 1, parentPath: "/");
            await _repository.RemoveCacheAsync<Areas>();
            return true;
        }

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

        /// <summary>按层级递归写入行政区划，Path 形如 /1/2/3/，依赖自增主键回填</summary>
        private async Task ImportNodesAsync(List<AreasImportDto> nodes, int parentId, int level, string parentPath)
        {
            foreach (var node in nodes)
            {
                var model = new Areas
                {
                    ParentId = parentId,
                    Name = node.Name ?? string.Empty,
                    Level = level,
                    Path = parentPath
                };
                await _repository.AddAsync(model, autoSave: false);
                await SaveAsync();

                model.Path = $"{parentPath}{model.Id}/";
                await SaveAsync();

                if (node.Children is { Count: > 0 })
                {
                    await ImportNodesAsync(node.Children, model.Id, level + 1, model.Path);
                }
            }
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
