using Domain.Entities.Testing;
using Domain.Dtos.Testing;
using System.Linq;

namespace DataAccess.Extensions
{
    public static class TestingModuleExtensions
    {
        #region QuestionBank
        /// <summary>
        /// 应用题库查询过滤条件
        /// </summary>
        public static IQueryable<QuestionBank> ApplyFilters(this IQueryable<QuestionBank> query, QuestionBankParameter? searchParam)
        {
            if (searchParam == null)
            {
                return query;
            }

            if (searchParam.CourseId.HasValue)
            {
                query = query.Where(qb => qb.CourseId == searchParam.CourseId.Value);
            }

            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(qb => qb.IsActive == searchParam.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(qb => (qb.Name != null && qb.Name.Contains(kw))
                                || (qb.Description != null && qb.Description.Contains(kw))
                                || (qb.Tags != null && qb.Tags.Contains(kw)));
            }

            return query;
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
