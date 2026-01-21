using AutoMapper;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Dtos;
using Domain.Dtos.Notification;
using System.Linq.Expressions;
using Server.Core.Infrastructure.Localization.Abstractions;
using DataAccess.Extensions;
using Microsoft.AspNetCore.JsonPatch;
using Services.System;

namespace Services.Notification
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

        public UserMessageService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
            : base(contextFactory, cacheService)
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
        public async Task<IEnumerable<UserMessageDto>> GetListAsync(UserMessageParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<UserMessage>().ApplyFilters(searchParam);

            // 排序：默认按创建时间倒序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch<UserMessage>(query, orderBy);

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
        public async Task<PaginationList<UserMessageDto>> GetPageAsync(PageParameter pageParam, UserMessageParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<UserMessage>().ApplyFilters(searchParam);

            // 排序：默认按创建时间倒序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch<UserMessage>(query, orderBy);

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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = _mapper.Map<UserMessage>(reqDto);
            await _context.Set<UserMessage>().AddAsync(entity);
            await _context.SaveChangesAsync();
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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<UserMessage>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 局部更新消息 (Patch)
        /// </summary>
        /// <param name="id">消息 ID</param>
        /// <param name="patchDoc">Patch 文档</param>
        /// <returns>是否成功</returns>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<UserMessageReqDto> patchDoc)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<UserMessage>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            var dto = _mapper.Map<UserMessageReqDto>(entity);
            patchDoc.ApplyTo(dto);

            _mapper.Map(dto, entity);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除消息
        /// </summary>
        /// <param name="funcWhere">筛选条件</param>
        /// <returns>是否成功</returns>
        public async Task<bool> DeleteAsync(Expression<Func<UserMessage, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<UserMessage>().Where(funcWhere).ToListAsync();
            if (list.Any())
            {
                _context.Set<UserMessage>().RemoveRange(list);
                return await _context.SaveChangesAsync() > 0;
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
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<UserMessage>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));

            if (!entity.IsRead)
            {
                entity.IsRead = true;
                entity.ReadTime = DateTime.Now;
                return await _context.SaveChangesAsync() > 0;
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
            if (ids == null || !ids.Any()) return false;

            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            // 批量更新：仅更新未读的消息
            var count = await _context.Set<UserMessage>()
                .Where(x => ids.Contains(x.Id) && !x.IsRead)
                .ExecuteUpdateAsync(s => s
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
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            return await _context.Set<UserMessage>()
                .CountAsync(x => x.UserId == userId && !x.IsRead);
        }
    }
}
