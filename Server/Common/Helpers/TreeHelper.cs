using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.Helpers
{
    /// <summary>
    /// 通用树构建与层级遍历辅助工具
    /// 适用于存在 Id/ParentId/Children 的典型场景（如分类、部门、菜单等）。
    /// 通过委托适配不同实体的键/子集合访问与设置。
    /// </summary>
    public static class TreeHelper
    {
        /// <summary>
        /// 从任意集合构建树结构（以 rootParentId 为根起点，null 表示从所有根开始）
        /// </summary>
        /// <typeparam name="T">节点类型</typeparam>
        /// <param name="items">源数据集合（建议已在外部完成数据过滤/排序的数据库查询）</param>
        /// <param name="rootParentId">作为根的 ParentId（如 null 表示从所有根节点开始）</param>
        /// <param name="parentIdSelector">获取 ParentId 的委托</param>
        /// <param name="idSelector">获取 Id 的委托</param>
        /// <param name="childrenSetter">为节点设置子集合的委托</param>
        /// <param name="orderSelector">同层排序键选择器；为 null 则保持源顺序</param>
        /// <returns>树的根节点集合</returns>
        public static List<T> BuildTree<T>(
            IEnumerable<T> items,
            long? rootParentId,
            Func<T, long?> parentIdSelector,
            Func<T, long> idSelector,
            Action<T, List<T>> childrenSetter,
            Func<T, object>? orderSelector = null)
        {
            var lookup = items.ToLookup(parentIdSelector);

            List<T> Build(long? pid)
            {
                var level = lookup[pid];
                if (orderSelector != null)
                {
                    level = level.OrderBy(orderSelector);
                }
                var list = new List<T>();
                foreach (var node in level)
                {
                    var children = Build(idSelector(node));
                    childrenSetter(node, children);
                    list.Add(node);
                }
                return list;
            }

            return Build(rootParentId);
        }

        /// <summary>
        /// 获取指定父节点的所有子孙节点（不含自身）
        /// </summary>
        /// <typeparam name="T">节点类型</typeparam>
        /// <param name="items">全量集合（建议外部缓存，避免重复查询）</param>
        /// <param name="parentId">父节点 Id</param>
        /// <param name="idSelector">获取 Id 的委托</param>
        /// <param name="parentIdSelector">获取 ParentId 的委托</param>
        /// <returns>所有子孙节点集合</returns>
        public static List<T> GetDescendants<T>(
            IEnumerable<T> items,
            long parentId,
            Func<T, long> idSelector,
            Func<T, long?> parentIdSelector)
        {
            var list = new List<T>();
            var children = items.Where(x => parentIdSelector(x) == parentId).ToList();
            foreach (var child in children)
            {
                list.Add(child);
                list.AddRange(GetDescendants(items, idSelector(child), idSelector, parentIdSelector));
            }
            return list;
        }

        /// <summary>
        /// 收集“种子节点 + 其所有祖先节点”的 Id 集合
        /// 用途：关键字搜索命中子节点时，需要将其祖先一并返回，便于以树形展示完整路径。
        /// </summary>
        /// <typeparam name="T">节点类型</typeparam>
        /// <param name="items">全量集合（建议外部缓存）</param>
        /// <param name="seeds">关键字命中的种子节点集合</param>
        /// <param name="idSelector">主键选择器</param>
        /// <param name="parentIdSelector">父键选择器</param>
        /// <returns>包含种子与其所有祖先的 Id 集合</returns>
        public static HashSet<long> CollectSelfAndAncestors<T>(
            IEnumerable<T> items,
            IEnumerable<T> seeds,
            Func<T, long> idSelector,
            Func<T, long?> parentIdSelector)
        {
            var dict = items.ToDictionary(idSelector, x => x);
            var includeIds = new HashSet<long>(seeds.Select(idSelector));

            foreach (var seed in seeds)
            {
                var current = seed;
                while (true)
                {
                    var pid = parentIdSelector(current);
                    if (!pid.HasValue) break;                    // 到达根节点
                    if (!dict.TryGetValue(pid.Value, out var parent)) break; // 异常数据：父节点不存在
                    if (!includeIds.Add(idSelector(parent))) break; // 父节点已收集，无需再向上
                    current = parent;                                // 继续向上追溯
                }
            }

            return includeIds;
        }
    }
}

