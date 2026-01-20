using System.Linq;
using Domain.Entities.System;
using Domain.Enums.System;
using Domain.Entities.DataOrg;
using Domain.Dtos.DataOrg.SmartRefine;

namespace DataAccess.Extensions
{
    /// <summary>
    /// 数据整理模块扩展方法
    /// </summary>
    public static class DataOrgExtensions
    {
        /// <summary>
        /// 智能精炼 - 模板 查询筛选
        /// </summary>
        public static IQueryable<RefineTemplate> ApplyFilters(this IQueryable<RefineTemplate> query, TemplateParameter searchParam)
        {
            query = query.Where(x => !x.IsDeleted);

            if (searchParam.GroupId.HasValue)
            {
                var gid = searchParam.GroupId.Value;
                query = query.Where(x => x.GroupId == gid);
            }
            if (searchParam.IsActive.HasValue)
            {
                var active = searchParam.IsActive.Value;
                query = query.Where(x => x.IsActive == active);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => x.Name.Contains(kw) || (x.Description != null && x.Description.Contains(kw)));
            }
            return query;
        }

        /// <summary>
        /// 筛选指定任务的明细
        /// </summary>
        public static IQueryable<JobItem> WhereJobId(this IQueryable<JobItem> query, long jobId)
        {
            return query.Where(x => x.JobId == jobId);
        }

        /// <summary>
        /// 筛选任务明细状态
        /// </summary>
        /// <param name="status">状态值 (-1 为全部)</param>
        public static IQueryable<JobItem> WhereStatus(this IQueryable<JobItem> query, int status)
        {
            if (status > 0)
            {
                return query.Where(x => x.Status == (JobItemStatus)status);
            }
            return query;
        }

        /// <summary>
        /// 筛选成功的任务明细
        /// </summary>
        public static IQueryable<JobItem> WhereSucceeded(this IQueryable<JobItem> query)
        {
            return query.Where(x => x.Status == JobItemStatus.Succeeded);
        }
    }
}
