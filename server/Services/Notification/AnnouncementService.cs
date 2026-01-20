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
using Domain.Enums.Notification;

namespace Services.Notification
{
    /// <summary>
    /// 系统公告服务实现
    /// </summary>
    public class AnnouncementService : BaseService, IAnnouncementService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public AnnouncementService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
        }

        public async Task<IEnumerable<AnnouncementDto>> GetListAsync(AnnouncementParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<Announcement>().ApplyFilters(searchParam);
            
            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch<Announcement>(query, orderBy);

            // Limit
            if (searchParam.Limit > 0)
            {
                query = query.Take(searchParam.Limit);
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<AnnouncementDto>>(list);
        }

        public async Task<PaginationList<AnnouncementDto>> GetPageAsync(PageParameter pageParam, AnnouncementParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<Announcement>().ApplyFilters(searchParam);
            
            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            query = LinqExtensions.OrderByBatch<Announcement>(query, orderBy);

            var list = await PaginationList<Announcement>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            return _mapper.Map<PaginationList<AnnouncementDto>>(list);
        }

        public async Task<Announcement> AddAsync(AnnouncementReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = _mapper.Map<Announcement>(reqDto);
            await _context.Set<Announcement>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(long id, AnnouncementReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<Announcement>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> PatchAsync(long id, JsonPatchDocument<AnnouncementReqDto> patchDoc)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<Announcement>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            var dto = _mapper.Map<AnnouncementReqDto>(entity);
            patchDoc.ApplyTo(dto);

            _mapper.Map(dto, entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(Expression<Func<Announcement, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<Announcement>().Where(funcWhere).ToListAsync();
            if (list.Any())
            {
                _context.Set<Announcement>().RemoveRange(list);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }


        public async Task<bool> ChangeStatusAsync(long id, AnnouncementStatus status)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<Announcement>().FindAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            entity.Status = status;
            if (status == AnnouncementStatus.Published && !entity.PubTime.HasValue)
            {
                entity.PubTime = DateTime.Now;
            }
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> MarkAsReadAsync(long id, int userId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            
            // 检查公告是否存在
            var exists = await _context.Set<Announcement>().AnyAsync(x => x.Id == id);
            if (!exists) throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));

            // 检查是否已读
            var readExists = await _context.Set<AnnouncementRead>()
                .AnyAsync(x => x.AnnouncementId == id && x.UserId == userId);
            
            if (readExists) return true;

            // 插入已读记录
            var readRecord = new AnnouncementRead
            {
                AnnouncementId = id,
                UserId = userId,
                ReadTime = DateTime.Now
            };

            await _context.Set<AnnouncementRead>().AddAsync(readRecord);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
