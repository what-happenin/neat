using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;
using Domain.Entities;
using Domain.Dtos;
using Domain.Dtos.Common;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Core.Extensions;
using Core.Helpers;

using Services.System;

namespace Services.Manager
{
    /// <summary>
    /// 管理日志实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 负责审计日志查询
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class ManagerLogService(IDbContextFactory contentFactory, ICacheService cacheService)
        : BaseService(contentFactory, cacheService), IManagerLogService
    {
        /// <summary>
        /// 分页查询日志
        /// </summary>
        public async Task<PaginationList<ManagerLogs>> GetPagedListAsync(ManagerLogParameter searchParam, PageParameter pageParam)
        {
            // 构建查询条件
            Expression<Func<ManagerLogs, bool>> predicate = x => true;

            // 关键字搜索 (用户名/方法/路径/IP/控制器/Action)
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var keyword = searchParam.Keyword.Trim();
                predicate = predicate.And(x => (x.UserName != null && x.UserName.Contains(keyword))
                                            || (x.Method != null && x.Method.Contains(keyword))
                                            || (x.Path != null && x.Path.Contains(keyword))
                                            || (x.IP != null && x.IP.Contains(keyword))
                                            || (x.ControllerName != null && x.ControllerName.Contains(keyword))
                                            || (x.ActionName != null && x.ActionName.Contains(keyword)));
            }

            // 时间范围
            if (searchParam.StartTime.HasValue)
            {
                predicate = predicate.And(x => x.CreatedTime >= searchParam.StartTime.Value);
            }
            if (searchParam.EndTime.HasValue)
            {
                predicate = predicate.And(x => x.CreatedTime <= searchParam.EndTime.Value);
            }

            // 状态筛选 (Success/Fail)
            if (!string.IsNullOrWhiteSpace(searchParam.LogStatus))
            {
                bool isSuccess = searchParam.LogStatus.Equals("Success", StringComparison.OrdinalIgnoreCase);
                if (isSuccess)
                {
                    predicate = predicate.And(x => x.StatusCode != null && x.StatusCode.StartsWith("2"));
                }
                else
                {
                    predicate = predicate.And(x => x.StatusCode == null || !x.StatusCode.StartsWith("2"));
                }
            }

            // 其他精确筛选
            if (!string.IsNullOrWhiteSpace(searchParam.Method))
            {
                predicate = predicate.And(x => x.Method == searchParam.Method);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.StatusCode))
            {
                predicate = predicate.And(x => x.StatusCode == searchParam.StatusCode);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.ControllerName))
            {
                predicate = predicate.And(x => x.ControllerName == searchParam.ControllerName);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.IP))
            {
                predicate = predicate.And(x => x.IP == searchParam.IP);
            }

            // 执行查询
            return await QueryPageAsync(
                pageParam.PageSize,
                pageParam.PageIndex,
                predicate,
                null, // 默认不预加载关联表
                searchParam.OrderBy ?? "-Id" // 默认倒序
            );
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        public async Task<ManagerLogs?> GetDetailAsync(int id)
        {
            return await QueryAsync<ManagerLogs>(x => x.Id == id);
        }

        /// <summary>
        /// 清理旧日志
        /// </summary>
        public async Task<int> CleanupLogsAsync(int daysAgo = 30)
        {
            // TODO: 后期改为从配置读取保留天数
            var thresholdDate = DateTime.Now.AddDays(-daysAgo);
            
            // 使用批量删除 (如果 BaseService 支持，或者直接操作 DbSet)
            // 这里使用 DeleteAsync 接受 Expression
            await DeleteAsync<ManagerLogs>(x => x.CreatedTime < thresholdDate);
            
            return 0; // BaseService.DeleteAsync 通常不返回影响行数，或者根据实际情况调整
        }
    }
}

