using Domain.Abstractions.Entities;
using Domain.Entities;
using Domain.Entities.Learning;
using Domain.Entities.Testing;
using System.Linq;

namespace DataAccess.Extensions
{
    public static class QueryableExtensions
    {
        /// <summary>
        /// 过滤已删除的数据（软删除）
        /// </summary>
        public static IQueryable<T> WhereNotDeleted<T>(this IQueryable<T> query) where T : class, ISoftDeletable
        {
            return query.Where(x => !x.IsDeleted);
        }

        #region 课程 (Learning)
        /// <summary>
        /// 筛选启用的课程（未删除且IsActive=true）
        /// </summary>
        public static IQueryable<Course> WhereActive(this IQueryable<Course> query)
        {
            return query.Where(x => x.IsActive && !x.IsDeleted);
        }

        /// <summary>
        /// 课程关键字搜索
        /// </summary>
        public static IQueryable<Course> Search(this IQueryable<Course> query, string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return query;
            var kw = keyword.Trim();
            return query.Where(c => (c.Name != null && c.Name.Contains(kw))
                               || (c.Code != null && c.Code.Contains(kw))
                               || (c.Description != null && c.Description.Contains(kw))
                               || (c.Summary != null && c.Summary.Contains(kw)));
        }
        #endregion

        

        
    }
}
