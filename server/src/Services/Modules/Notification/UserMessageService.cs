using AutoMapper;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Repositories;
using Contracts.Modules.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Entities.Identity;
using Domain.Dtos.Notification;
using Domain.Enums.Notification;
using System.Linq.Expressions;
using Server.Core.Infrastructure.Localization.Abstractions;
using DataAccess.Extensions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Models;

namespace Services.Modules.Notification
{
    /// <summary>
    /// 站内信服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于基础层，禁止引用 L1 业务模块
    /// 2. 属于 Notification 模块的底层服务，不应引用上层的 NotifyService
    /// </remarks>
    public class UserMessageService : BaseService, IUserMessageService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public UserMessageService(Repository repository, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
            : base(repository, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
        }

        /// <summary>
        /// 获取消息列表
        /// </summary>
        /// <param name="searchParam">查询参数</param>
        /// <param name="writeAndRead">读写分离策略</param>
        /// <returns>消息列表 DTO</returns>
        public async Task<IEnumerable<UserMessageDto>> GetListAsync(UserMessageParameter searchParam)
        {
            var query = _repository.Query<UserMessage>().ApplyFilters(searchParam);

            // 排序：默认按创建时间倒序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // 限制返回条数 (Limit)
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            var list = await query.ToListAsync();
            var dtoList = _mapper.Map<List<UserMessageDto>>(list);
            await FillUserNamesAsync(dtoList);
            return dtoList;
        }

        /// <summary>
        /// 获取分页消息列表
        /// </summary>
        /// <param name="pageParam">分页参数</param>
        /// <param name="searchParam">查询参数</param>
        /// <param name="writeAndRead">读写分离策略</param>
        /// <returns>分页结果</returns>
        public async Task<PaginationList<UserMessageDto>> GetPageAsync(PageParameter pageParam, UserMessageParameter searchParam)
        {
            var query = _repository.Query<UserMessage>().ApplyFilters(searchParam);

            // 排序：默认按创建时间倒序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            // 分页：AutoMapper 无 PaginationList 容器映射，需先映射 Items 再手动组装（对齐 RoleService 写法）
            var list = await PaginationList<UserMessage>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<UserMessageDto>>(list.Items);
            await FillUserNamesAsync(dtoItems);
            return PaginationList<UserMessageDto>.Create(list.PageIndex, list.PageSize, list.TotalCount, dtoItems);
        }

        /// <summary>
        /// 联表补充发送人/接收人显示名（真实姓名优先，其次用户名）
        /// </summary>
        /// <param name="dtos">站内信 DTO 列表</param>
        private async Task FillUserNamesAsync(List<UserMessageDto> dtos)
        {
            if (dtos.Count == 0)
            {
                return;
            }

            // 收集涉及的接收人 + 发送人 ID（发送人为 0 表示系统通知，无需查询）
            var userIds = dtos
                .SelectMany(x => new[] { x.UserId, x.SenderId ?? 0 })
                .Where(id => id > 0)
                .Distinct()
                .ToList();
            if (userIds.Count == 0)
            {
                return;
            }

            var users = await _repository.Query<ApplicationUser>(asNoTracking: true)
                .Where(x => userIds.Contains(x.Id))
                .Select(x => new { x.Id, x.UserName, x.RealName })
                .ToListAsync();

            var nameMap = users.ToDictionary(
                x => x.Id,
                x => string.IsNullOrWhiteSpace(x.RealName) ? (x.UserName ?? string.Empty) : x.RealName);

            foreach (var dto in dtos)
            {
                if (dto.UserId > 0 && nameMap.TryGetValue(dto.UserId, out var receiverName))
                {
                    dto.ReceiverName = receiverName;
                }

                if (dto.SenderId is > 0 && nameMap.TryGetValue(dto.SenderId.Value, out var senderName))
                {
                    dto.SenderName = senderName;
                }
            }
        }

        /// <summary>
        /// 新增站内信（支持多接收人；SenderId 为空时按系统通知 0 处理）
        /// </summary>
        /// <param name="reqDto">消息请求 DTO（UserIds 多选接收人）</param>
        /// <param name="senderId">发送人 ID（系统自动通知传 null 或 0）</param>
        /// <returns>首个接收人的站内信实体</returns>
        public async Task<UserMessage> AddAsync(UserMessageReqDto reqDto, int? senderId = null)
        {
            var receiverIds = reqDto.UserIds.Distinct().ToList();
            if (receiverIds.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Notification.UserMessage.ReceiverRequired"));
            }

            // 站内信默认触达渠道为应用内（IN_APP）；SSE/短信等由上层渠道组件另行推送
            var sender = senderId ?? 0;
            var entities = receiverIds.Select(userId => new UserMessage
            {
                UserId = userId,
                SenderId = sender,
                SendChannels = "IN_APP",
                Title = reqDto.Title,
                Content = reqDto.Content,
                Type = reqDto.Type,
                Priority = reqDto.Priority,
                BizType = reqDto.BizType,
                BizId = reqDto.BizId
            }).ToList();

            await _repository.AddRangeAsync(entities, autoSave: false);
            await _repository.SaveChangesAsync();
            return entities.First();
        }

        /// <summary>
        /// 更新消息
        /// </summary>
        /// <param name="id">消息 ID</param>
        /// <param name="reqDto">消息请求 DTO</param>
        /// <returns>是否成功</returns>
        public async Task<bool> UpdateAsync(long id, UserMessageReqDto reqDto)
        {
            var entity = await _repository.FindAsync<UserMessage>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await _repository.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 局部更新消息 (Patch)
        /// </summary>
        /// <param name="id">消息 ID</param>
        /// <param name="patchDoc">Patch 文档</param>
        /// <returns>是否成功</returns>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<UserMessageReqDto> patchDoc)
        {
            var entity = await _repository.FindAsync<UserMessage>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            var dto = _mapper.Map<UserMessageReqDto>(entity);
            patchDoc.ApplyTo(dto);

            _mapper.Map(dto, entity);
            return await _repository.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除消息
        /// </summary>
        /// <param name="funcWhere">筛选条件</param>
        /// <returns>是否成功</returns>
        public async Task<bool> DeleteAsync(Expression<Func<UserMessage, bool>> funcWhere)
        {
            var list = await _repository.Query<UserMessage>().Where(funcWhere).ToListAsync();
            if (list.Any())
            {
                await _repository.DeleteRangeAsync(list, autoSave: false);
                return await _repository.SaveChangesAsync() > 0;
            }
            return false;
        }

        /// <summary>
        /// 标记单条消息为已读
        /// </summary>
        /// <param name="id">消息 ID</param>
        /// <returns>是否成功</returns>
        public async Task<bool> MarkAsReadAsync(long id)
        {
            var entity = await _repository.FindAsync<UserMessage>(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            if (!entity.IsRead)
            {
                entity.IsRead = true;
                entity.ReadTime = DateTime.Now;
                return await _repository.SaveChangesAsync() > 0;
            }
            return true;
        }

        /// <summary>
        /// 批量标记消息为已读
        /// </summary>
        /// <param name="ids">消息 ID 列表</param>
        /// <returns>是否成功</returns>
        public async Task<bool> MarkAsReadBatchAsync(List<long> ids)
        {
            if (ids == null || !ids.Any())
            {
                return false;
            }

            // 批量更新：仅更新未读的消息
            var count = await _repository.ExecuteUpdateAsync<UserMessage>(
                x => ids.Contains(x.Id) && !x.IsRead,
                s => s
                    .SetProperty(b => b.IsRead, true)
                    .SetProperty(b => b.ReadTime, DateTime.Now));

            return count > 0;
        }

        /// <summary>
        /// 一键将指定用户的全部未读消息置为已读
        /// </summary>
        /// <param name="userId">用户 ID</param>
        /// <returns>是否更新了任何记录</returns>
        public async Task<bool> MarkAllAsReadAsync(int userId)
        {
            var count = await _repository.ExecuteUpdateAsync<UserMessage>(
                x => x.UserId == userId && !x.IsRead,
                s => s
                    .SetProperty(b => b.IsRead, true)
                    .SetProperty(b => b.ReadTime, DateTime.Now));

            return count > 0;
        }

        /// <summary>
        /// 清理历史站内信：已读 + 普通优先级 + 早于截止时间 + 无业务关联（BizId 为空）的消息，
        /// 分批物理删除避免一次性长事务锁表。
        /// </summary>
        /// <param name="cutoff">截止时间（早于该时间的消息才清理）</param>
        /// <param name="batchSize">每批删除数量上限</param>
        /// <returns>实际删除总条数</returns>
        public async Task<int> CleanupExpiredAsync(DateTime cutoff, int batchSize = 5000)
        {
            var totalDeleted = 0;
            while (true)
            {
                // 取一批待删主键（已读 + 普通优先级 + 超期 + 无业务关联）
                var batchIds = await _repository.Query<UserMessage>(asNoTracking: true)
                    .Where(x => x.IsRead
                        && x.Priority == MessagePriority.Normal
                        && x.CreatedTime < cutoff
                        && (x.BizId == null || x.BizId == ""))
                    .OrderBy(x => x.Id)
                    .Select(x => x.Id)
                    .Take(batchSize)
                    .ToListAsync();

                if (batchIds.Count == 0)
                {
                    break;
                }

                totalDeleted += await _repository.ExecuteDeleteAsync<UserMessage>(x => batchIds.Contains(x.Id));

                // 剩余不足一批说明已清理完
                if (batchIds.Count < batchSize)
                {
                    break;
                }
            }
            return totalDeleted;
        }

        /// <summary>
        /// 获取用户未读消息数量
        /// </summary>
        /// <param name="userId">用户 ID</param>
        /// <returns>未读数量</returns>
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _repository.CountAsync<UserMessage>(x => x.UserId == userId && !x.IsRead);
        }

        /// <inheritdoc />
        public async Task<UserMessage?> GetEntityAsync(long id)
            => await _repository.QueryAsync<UserMessage>(x => x.Id == id);
    }
}
