using Model.Abstractions.Entities;
using Model.Entities;
using Model.Entities.Learning;
using Model.Entities.Testing;
using System.Linq;

namespace DBFactory.Extensions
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

        #region Course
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

        #region CourseCategory
        /// <summary>
        /// 筛选启用的分类（未删除且IsActive=true）
        /// </summary>
        public static IQueryable<CourseCategory> WhereActive(this IQueryable<CourseCategory> query)
        {
            return query.Where(x => x.IsActive && !x.IsDeleted);
        }

        /// <summary>
        /// 分类关键字搜索
        /// </summary>
        public static IQueryable<CourseCategory> Search(this IQueryable<CourseCategory> query, string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return query;
            var kw = keyword.Trim();
            return query.Where(c => (c.Name != null && c.Name.Contains(kw))
                              || (c.Code != null && c.Code.Contains(kw)));
        }
        #endregion

        #region Question
        /// <summary>
        /// 筛选启用的题目（未删除且IsActive=true）
        /// </summary>
        public static IQueryable<Question> WhereActive(this IQueryable<Question> query)
        {
            // 注意：Question 可能还有 IsVisible 字段，但 IsActive 通常指“启用/停用”状态
            return query.Where(x => x.IsActive);
        }
        
        /// <summary>
        /// 题目关键字搜索
        /// </summary>
        public static IQueryable<Question> Search(this IQueryable<Question> query, string? keyword)
        {
             if (string.IsNullOrWhiteSpace(keyword)) return query;
             var kw = keyword.Trim();
             return query.Where(x => (x.Title != null && x.Title.Contains(kw))
                              || (x.Content != null && x.Content.Contains(kw))
                              || (x.Tags != null && x.Tags.Contains(kw)));
        }
        #endregion
    }
}
