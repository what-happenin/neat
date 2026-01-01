using System.Linq;
using Model.Entities.System;
using Model.Enums.System;

namespace DBFactory.Extensions
{
    /// <summary>
    /// 数据整理模块扩展方法
    /// </summary>
    public static class DataOrgExtensions
    {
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
