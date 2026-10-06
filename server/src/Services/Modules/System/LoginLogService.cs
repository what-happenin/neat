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

        /// <summary>记录一条登录日志（写库失败仅告警）</summary>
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

        /// <summary>分页查询指定用户的登录日志（个人中心"最近登录"）</summary>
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

        /// <summary>后台分页查询登录日志（支持登录标识与结果筛选）</summary>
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

        /// <summary>按列宽截断，避免入库超长报错</summary>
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
