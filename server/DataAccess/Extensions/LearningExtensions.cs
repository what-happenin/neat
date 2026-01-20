using Domain.Abstractions.Entities;
using Domain.Entities;
using Domain.Entities.Learning;
using Domain.Entities.Testing;
using System.Linq;

namespace DataAccess.Extensions
{
    public static class LearningExtensions
    {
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

        
    }
}
