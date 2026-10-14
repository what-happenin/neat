using Core.Infrastructure.Cache;
using Core.Models;
using Contracts;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Services.Modules.System
{
    /// <summary>
    /// 登录审计日志服务实现
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 与审计日志（AuditLogs）同属 System 模块，统一收口系统级审计数据
    /// 2. 写库失败只记日志、不抛异常，避免审计影响登录主流程
    /// </remarks>
    public class LoginLogService(
        Repository repository,
        ICacheService cacheService,
        ILogger<LoginLogService> logger) : BaseService(repository, cacheService), ILoginLogService
    {
        private readonly ILogger<LoginLogService> _logger = logger;

        /// <summary>
        /// 记录一条登录日志
        /// </summary>
        /// <param name="log">登录日志数据</param>
        public async Task RecordAsync(LoginLogDto log)
        {
            try
            {
                var entity = new LoginLog
                {
                    UserId = log.UserId,
                    UserName = Truncate(log.UserName, 128),
                    LoginType = log.LoginType,
                    IsSuccess = log.IsSuccess,
                    FailReason = Truncate(log.FailReason, 256),
                    Ip = Truncate(log.Ip, 64),
                    UserAgent = Truncate(log.UserAgent, 512),
                    LoginTime = log.LoginTime == default ? DateTime.Now : log.LoginTime
                };

                await _repository.AddAsync(entity, autoSave: false);
                await SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[Auth] 登录日志写入失败：{UserName}", log.UserName);
            }
        }

        /// <summary>
        /// 分页查询指定用户的登录日志（个人中心"最近登录"）
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="userId">用户ID</param>
        /// <returns>该用户登录日志分页结果（按登录时间倒序）</returns>
        public async Task<PaginationList<LoginLogDto>> GetUserPageAsync(PageParameter pageParam, int userId)
        {
            if (userId <= 0)
            {
                return PaginationList<LoginLogDto>.Create(pageParam.PageIndex, pageParam.PageSize, 0, []);
            }

            var query = _repository.Query<LoginLog>(asNoTracking: true)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.LoginTime)
                .ThenByDescending(x => x.Id);

            var page = await PaginationList<LoginLog>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);

            var items = page.Items.Select(static x => new LoginLogDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.UserName,
                LoginType = x.LoginType,
                IsSuccess = x.IsSuccess,
                FailReason = x.FailReason,
                Ip = x.Ip,
                UserAgent = x.UserAgent,
                LoginTime = x.LoginTime
            }).ToList();

            return PaginationList<LoginLogDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, items);
        }

        /// <summary>
        /// 后台分页查询登录日志
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="userName">登录标识关键字（可选）</param>
        /// <param name="isSuccess">是否成功（可选）</param>
        /// <returns>登录日志分页结果</returns>
        public async Task<PaginationList<LoginLogDto>> GetPageAsync(PageParameter pageParam, string? userName, bool? isSuccess)
        {
            var query = _repository.Query<LoginLog>(asNoTracking: true);

            if (!string.IsNullOrWhiteSpace(userName))
            {
                var keyword = userName.Trim();
                query = query.Where(x => x.UserName != null && x.UserName.Contains(keyword));
            }

            if (isSuccess.HasValue)
            {
                query = query.Where(x => x.IsSuccess == isSuccess.Value);
            }

            query = query.OrderByDescending(x => x.LoginTime).ThenByDescending(x => x.Id);

            var page = await PaginationList<LoginLog>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);

            var items = page.Items.Select(static x => new LoginLogDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.UserName,
                LoginType = x.LoginType,
                IsSuccess = x.IsSuccess,
                FailReason = x.FailReason,
                Ip = x.Ip,
                UserAgent = x.UserAgent,
                LoginTime = x.LoginTime
            }).ToList();

            return PaginationList<LoginLogDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, items);
        }

        /// <summary>
        /// 清理指定天数前的登录日志（周期任务调用，分页删除防长事务）
        /// </summary>
        /// <param name="daysAgo">保留天数（删除此天数之前的日志）</param>
        /// <returns>实际删除条数</returns>
        public async Task<int> CleanupLogsAsync(int daysAgo)
        {
            const int batchSize = 500;
            var threshold = DateTime.Now.AddDays(-daysAgo);
            var total = 0;

            while (true)
            {
                // 取最旧的 batchSize 条（配合 IX_LoginLog_Time 索引，删除游标稳定后移）
                var batch = await _repository.Query<LoginLog>(asNoTracking: true)
                    .Where(x => x.LoginTime < threshold)
                    .OrderBy(x => x.LoginTime)
                    .Take(batchSize)
                    .ToListAsync();

                if (batch.Count == 0)
                {
                    break;
                }

                await _repository.DeleteRangeAsync(batch);
                total += batch.Count;
            }

            return total;
        }

        /// <summary>
        /// 按列宽截断，避免入库超长报错
        /// </summary>
        /// <param name="value">原始字符串</param>
        /// <param name="maxLength">最大允许长度</param>
        /// <returns>截断后的字符串（为空则原样返回）</returns>
        private static string? Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return value.Length <= maxLength ? value : value[..maxLength];
        }
    }
}
