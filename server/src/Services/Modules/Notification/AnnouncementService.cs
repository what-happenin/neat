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
using Domain.Enums.Notification;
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
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public AnnouncementService(Repository repository, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
            : base(repository, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
        }

        /// <summary>
        /// 获取公告列表
        /// </summary>
        /// <param name="searchParam">查询参数</param>
        /// <param name="writeAndRead">读写策略</param>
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
        /// <param name="writeAndRead">读写策略</param>
        /// <returns>分页结果</returns>
        public async Task<PaginationList<AnnouncementDto>> GetPageAsync(PageParameter pageParam, AnnouncementParameter searchParam)
        {
            var query = _repository.Query<Announcement>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var list = await PaginationList<Announcement>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            return _mapper.Map<PaginationList<AnnouncementDto>>(list);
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

            entity.Status = status;
            if (status == AnnouncementStatus.Published && !entity.PubTime.HasValue)
            {
                entity.PubTime = DateTime.Now;
            }
            return await _repository.SaveChangesAsync() > 0;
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
