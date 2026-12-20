using AutoMapper;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Realtime.Abstractions;
using Core.Infrastructure.Realtime.Constants;
using Core.Exceptions;
using DataAccess.Repositories;
using Contracts.Modules.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Entities.Identity;
using Domain.Dtos.Notification;
using System.Linq.Expressions;
using Server.Core.Infrastructure.Localization.Abstractions;
using DataAccess.Extensions;
using Microsoft.AspNetCore.JsonPatch;
using Contracts.Foundation.Config;
using Domain.Enums.Notification;
using Domain.Dtos.Config;
using Core.Models;

namespace Services.Modules.Notification
{
    /// <summary>
    /// 系统公告服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于基础层，禁止引用 L1 业务模块
    /// 2. 被 INotifyService 调用，严禁反向引用 NotifyService
    /// </remarks>
    public class AnnouncementService : BaseService, IAnnouncementService
    {
        private const int MarqueeCandidateLimit = 200;
        private const int MarqueeSummaryMaxLength = 80;

        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;
        private readonly IRealtimeService _realtimeService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IConfigService _configService;

        public AnnouncementService(
            Repository repository,
            ICacheService cacheService,
            IMapper mapper,
            ITextProvider textProvider,
            IRealtimeService realtimeService,
            ICurrentUserService currentUserService,
            IConfigService configService)
            : base(repository, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
            _realtimeService = realtimeService;
            _currentUserService = currentUserService;
            _configService = configService;
        }

        /// <summary>
        /// 获取公告列表
        /// </summary>
        /// <param name="searchParam">查询参数</param>
        /// <returns>公告列表DTO</returns>
        public async Task<IEnumerable<AnnouncementDto>> GetListAsync(AnnouncementParameter searchParam)
        {
            var query = _repository.Query<Announcement>().ApplyFilters(searchParam);

            // 排序：默认按创建时间倒序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // 限制返回条数 (Limit)
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<AnnouncementDto>>(list);
        }

        /// <summary>
        /// 分页获取公告
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="searchParam">查询参数</param>
        /// <returns>分页结果</returns>
        public async Task<PaginationList<AnnouncementDto>> GetPageAsync(PageParameter pageParam, AnnouncementParameter searchParam)
        {
            var query = _repository.Query<Announcement>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // 分页：AutoMapper 无 PaginationList 容器映射，需先映射 Items 再手动组装（对齐 RoleService 写法）
            var list = await PaginationList<Announcement>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<AnnouncementDto>>(list.Items);
            return PaginationList<AnnouncementDto>.Create(list.PageIndex, list.PageSize, list.TotalCount, dtoItems);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<AnnouncementMarqueeDto>> GetMarqueeAsync(int top = 5)
        {
            if (top <= 0)
            {
                return [];
            }

            var siteBaseConfig = await _configService.GetAsync<SiteBaseConfig>();
            if (!siteBaseConfig.WebAnnouncementEnabled)
            {
                return [];
            }

            var userId = _currentUserService.GetUserId();
            if (userId <= 0)
            {
                return [];
            }

            // 这里共用同一个请求作用域下的 DbContext，不能并发跑多个 EF 查询；
            // 否则会触发 "A second operation was started on this context instance" 运行时异常。
            var roleIds = await _repository.Query<ApplicationUserRole>(asNoTracking: true)
                .Where(x => x.UserId == userId)
                .Select(x => (long)x.RoleId)
                .ToListAsync();
            var orgIds = await _repository.Query<UserOrg>(asNoTracking: true)
                .Where(x => x.UserId == userId)
                .Select(x => x.OrgId)
                .ToListAsync();

            var now = DateTime.Now;
            var query = _repository.Query<Announcement>(asNoTracking: true)
                .Where(x => x.Status == AnnouncementStatus.Published)
                .Where(x => !x.ExpireTime.HasValue || x.ExpireTime > now)
                .OrderByDescending(x => x.PubTime ?? x.CreatedTime)
                .ThenByDescending(x => x.Id);

            var visibleItems = new List<AnnouncementMarqueeDto>(top);
            var skip = 0;

            while (visibleItems.Count < top)
            {
                var candidates = await query
                    .Skip(skip)
                    .Take(MarqueeCandidateLimit)
                    .ToListAsync();
                if (candidates.Count == 0)
                {
                    break;
                }

                visibleItems.AddRange(candidates
                    .Where(x => IsVisibleToUser(x, orgIds, roleIds))
                    .Select(x => new AnnouncementMarqueeDto
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Summary = BuildSummary(x.Content),
                        Content = x.Content,
                        PubTime = x.PubTime ?? x.CreatedTime,
                    }));

                if (candidates.Count < MarqueeCandidateLimit)
                {
                    break;
                }

                skip += MarqueeCandidateLimit;
            }

            return visibleItems.Take(top).ToList();
        }

        /// <summary>
        /// 创建公告
        /// </summary>
        /// <param name="reqDto">请求数据</param>
        /// <returns>创建后的实体</returns>
        public async Task<Announcement> AddAsync(AnnouncementReqDto reqDto)
        {
            var entity = _mapper.Map<Announcement>(reqDto);
            await _repository.AddAsync(entity, autoSave: false);
            await _repository.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// 更新公告
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="reqDto">请求数据</param>
        /// <returns>是否成功</returns>
        public async Task<bool> UpdateAsync(long id, AnnouncementReqDto reqDto)
        {
            var entity = await _repository.FindAsync<Announcement>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await _repository.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 局部更新公告 (Patch)
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="patchDoc">Patch文档</param>
        /// <returns>是否成功</returns>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<AnnouncementReqDto> patchDoc)
        {
            var entity = await _repository.FindAsync<Announcement>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            var dto = _mapper.Map<AnnouncementReqDto>(entity);
            patchDoc.ApplyTo(dto);

            _mapper.Map(dto, entity);
            return await _repository.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量删除公告
        /// </summary>
        /// <param name="funcWhere">筛选条件</param>
        /// <returns>是否成功</returns>
        public async Task<bool> DeleteAsync(Expression<Func<Announcement, bool>> funcWhere)
        {
            var list = await _repository.Query<Announcement>().Where(funcWhere).ToListAsync();
            if (list.Any())
            {
                await _repository.DeleteRangeAsync(list, autoSave: false);
                return await _repository.SaveChangesAsync() > 0;
            }
            return false;
        }


        /// <summary>
        /// 变更公告状态 (发布/撤回)
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">新状态</param>
        /// <returns>是否成功</returns>
        public async Task<bool> ChangeStatusAsync(long id, AnnouncementStatus status)
        {
            var entity = await _repository.FindAsync<Announcement>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            // 记录历史状态：仅"非发布 → 已发布"视为首次发布，触发站内信联动
            var oldStatus = entity.Status;

            entity.Status = status;
            if (status == AnnouncementStatus.Published && !entity.PubTime.HasValue)
            {
                entity.PubTime = DateTime.Now;
            }

            var changed = await _repository.SaveChangesAsync() > 0;

            // 公告发布联动（先落库再联动，保证公告状态对用户可见）
            // 语义：已过期的公告发布时不再生成联动站内信（公告仍作为历史记录保留）
            if (changed && status == AnnouncementStatus.Published && oldStatus != AnnouncementStatus.Published)
            {
                if (entity.ExpireTime.HasValue && entity.ExpireTime.Value <= DateTime.Now)
                {
                    return changed;
                }
                await PublishLinkedUserMessagesAsync(entity);
            }

            return changed;
        }

        /// <summary>
        /// 公告发布联动：按发布范围解析目标用户，幂等批量插入站内信并向在线用户推送 SSE 新消息事件。
        /// 分层约束（关键）：只直写 UserMessage 表 + 调用 IRealtimeService，不引用 NotifyService，守 L0 基础层红线。
        /// </summary>
        /// <param name="entity">已发布的公告实体</param>
        private async Task PublishLinkedUserMessagesAsync(Announcement entity)
        {
            // 1. 解析目标用户（按发布范围）
            var targetUserIds = await ResolveTargetUserIdsAsync(entity);
            if (targetUserIds.Count == 0)
            {
                return;
            }

            // 2. 幂等：清掉该公告此前的联动站内信（处理"撤回 → 重新发布"重复插消息）
            await _repository.ExecuteDeleteAsync<UserMessage>(x =>
                x.BizType == MessageBizTypes.Announcement && x.BizId == entity.Id.ToString());

            // 3. 分批插入（≤500/批），每批入库后逐用户 SSE 推送，避免一次性长事务
            const int batchSize = 500;
            for (var i = 0; i < targetUserIds.Count; i += batchSize)
            {
                var messages = targetUserIds.Skip(i).Take(batchSize).Select(userId => new UserMessage
                {
                    UserId = userId,
                    SenderId = 0,
                    SendChannels = "IN_APP",
                    Title = entity.Title,
                    Content = entity.Content,
                    Type = UserMessageType.Notification,
                    Priority = MessagePriority.Normal,
                    BizType = MessageBizTypes.Announcement,
                    BizId = entity.Id.ToString()
                }).ToList();

                await _repository.AddRangeAsync(messages, autoSave: true);

                foreach (var message in messages)
                {
                    await _realtimeService.SendToUserAsync(message.UserId.ToString(), RealtimeConstants.EventNotificationNew, new
                    {
                        message.Id,
                        message.Title,
                        message.Type,
                        message.Priority,
                        CreatedTime = DateTime.Now
                    });
                }
            }
        }

        /// <summary>
        /// 解析公告发布范围内的目标用户 ID 列表
        /// </summary>
        /// <param name="entity">公告实体</param>
        /// <returns>去重后的用户 ID 列表</returns>
        private async Task<List<int>> ResolveTargetUserIdsAsync(Announcement entity)
        {
            switch (entity.Scope)
            {
                case AnnouncementScope.All:
                    // 全员：所有未注销用户（ApplicationUser 为软删，按 IsDeleted 过滤）
                    return await _repository.Query<ApplicationUser>(asNoTracking: true)
                        .Where(x => !x.IsDeleted)
                        .Select(x => x.Id)
                        .ToListAsync();

                case AnnouncementScope.Department:
                    // 指定部门：用户-组织多对多表（UserOrg）
                    var departmentIds = ParseScopeValue(entity.ScopeValue);
                    if (departmentIds.Count == 0)
                    {
                        return [];
                    }
                    return await _repository.Query<UserOrg>(asNoTracking: true)
                        .Where(x => departmentIds.Contains(x.OrgId))
                        .Select(x => x.UserId)
                        .Distinct()
                        .ToListAsync();

                case AnnouncementScope.Role:
                    // 指定角色：用户-角色关联表（ApplicationUserRole）
                    var roleIds = ParseScopeValue(entity.ScopeValue);
                    if (roleIds.Count == 0)
                    {
                        return [];
                    }
                    return await _repository.Query<ApplicationUserRole>(asNoTracking: true)
                        .Where(x => roleIds.Contains(x.RoleId))
                        .Select(x => x.UserId)
                        .Distinct()
                        .ToListAsync();

                default:
                    return [];
            }
        }

        /// <summary>
        /// 解析范围值（逗号分隔的 ID 列表，非法项忽略）
        /// </summary>
        /// <param name="scopeValue">范围值字符串</param>
        /// <returns>有效的 ID 列表</returns>
        private static List<long> ParseScopeValue(string? scopeValue)
        {
            if (string.IsNullOrWhiteSpace(scopeValue))
            {
                return [];
            }

            return scopeValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => long.TryParse(s, out var v) ? v : 0L)
                .Where(v => v > 0)
                .ToList();
        }

        /// <summary>
        /// 判断当前用户是否命中公告范围
        /// </summary>
        private static bool IsVisibleToUser(Announcement entity, IReadOnlyCollection<long> orgIds, IReadOnlyCollection<long> roleIds)
        {
            return entity.Scope switch
            {
                AnnouncementScope.All => true,
                AnnouncementScope.Department => ParseScopeValue(entity.ScopeValue).Intersect(orgIds).Any(),
                AnnouncementScope.Role => ParseScopeValue(entity.ScopeValue).Intersect(roleIds).Any(),
                _ => false,
            };
        }

        /// <summary>
        /// 生成跑马灯摘要
        /// </summary>
        private static string BuildSummary(string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.Empty;
            }

            var normalized = string.Join(' ', content
                .Split(['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Trim();

            if (normalized.Length <= MarqueeSummaryMaxLength)
            {
                return normalized;
            }

            return $"{normalized[..MarqueeSummaryMaxLength]}...";
        }

        /// <summary>
        /// 标记公告为已读
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>是否成功</returns>
        public async Task<bool> MarkAsReadAsync(long id, int userId)
        {
            // 检查公告是否存在
            var exists = await _repository.ExistsAsync<Announcement>(x => x.Id == id);
            if (!exists)
            {
                throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));
            }

            // 检查是否已读
            var readExists = await _repository.ExistsAsync<AnnouncementRead>(
                x => x.AnnouncementId == id && x.UserId == userId);

            if (readExists)
            {
                return true;
            }

            // 插入已读记录
            var readRecord = new AnnouncementRead
            {
                AnnouncementId = id,
                UserId = userId,
                ReadTime = DateTime.Now
            };

            await _repository.AddAsync(readRecord, autoSave: false);
            return await _repository.SaveChangesAsync() > 0;
        }

        /// <inheritdoc />
        public async Task<Announcement?> GetEntityAsync(long id)
            => await _repository.QueryAsync<Announcement>(x => x.Id == id);
    }
}
