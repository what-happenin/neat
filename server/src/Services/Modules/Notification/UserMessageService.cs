using AutoMapper;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Repositories;
using Contracts.Modules.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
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
            return _mapper.Map<IEnumerable<UserMessageDto>>(list);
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

            var list = await PaginationList<UserMessage>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            return _mapper.Map<PaginationList<UserMessageDto>>(list);
        }

        /// <summary>
        /// 新增消息
        /// </summary>
        /// <param name="reqDto">消息请求 DTO</param>
        /// <returns>新增的实体</returns>
        public async Task<UserMessage> AddAsync(UserMessageReqDto reqDto)
        {
            var entity = _mapper.Map<UserMessage>(reqDto);
            await _repository.AddAsync(entity, autoSave: false);
            await _repository.SaveChangesAsync();
            return entity;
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
