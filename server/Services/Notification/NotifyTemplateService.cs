using AutoMapper;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using DataAccess.Database;
using Contracts.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using System.Linq.Expressions;
using Server.Core.Infrastructure.Localization.Abstractions;
using DataAccess.Extensions;
using Microsoft.AspNetCore.JsonPatch;
using Services.System;
using Core.Infrastructure.Cache;

namespace Services.Notification
{
    /// <summary>
    /// 消息模板服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责管理通知内容的模板
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class NotifyTemplateService(IDbContextFactory dbContextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider) 
        : BaseService(dbContextFactory, cacheService), INotifyTemplateService
    {
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        public async Task<IEnumerable<NotifyTemplateDto>> GetListAsync(NotifyTemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            using var context = _contextFactory.CreateContext(writeAndRead);
            var query = context.Set<NotifyTemplate>().AsNoTracking();

            if (searchParam.Type.HasValue)
            {
                query = query.Where(x => x.Type == (byte)searchParam.Type.Value);
            }
            if (!string.IsNullOrEmpty(searchParam.Title))
            {
                query = query.Where(x => x.Title.Contains(searchParam.Title));
            }
            if (!string.IsNullOrEmpty(searchParam.CallIndex))
            {
                query = query.Where(x => x.CallIndex.Contains(searchParam.CallIndex));
            }
            if (searchParam.IsSystem.HasValue)
            {
                query = query.Where(x => x.IsSystem == searchParam.IsSystem.Value);
            }

            // 排序
            if (!string.IsNullOrEmpty(searchParam.OrderBy))
            {
                query = query.OrderByBatch(searchParam.OrderBy);
            }
            else
            {
                query = query.OrderByDescending(x => x.Id);
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<NotifyTemplateDto>>(list);
        }

        public async Task<PaginationList<NotifyTemplateDto>> GetPageAsync(PageParameter pageParam, NotifyTemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            using var context = _contextFactory.CreateContext(writeAndRead);
            var query = context.Set<NotifyTemplate>().AsNoTracking();

            if (searchParam.Type.HasValue)
            {
                query = query.Where(x => x.Type == (byte)searchParam.Type.Value);
            }
            if (!string.IsNullOrEmpty(searchParam.Title))
            {
                query = query.Where(x => x.Title.Contains(searchParam.Title));
            }
            if (!string.IsNullOrEmpty(searchParam.CallIndex))
            {
                query = query.Where(x => x.CallIndex.Contains(searchParam.CallIndex));
            }
            if (searchParam.IsSystem.HasValue)
            {
                query = query.Where(x => x.IsSystem == searchParam.IsSystem.Value);
            }

            // 排序
            if (!string.IsNullOrEmpty(searchParam.OrderBy))
            {
                query = query.OrderByBatch(searchParam.OrderBy);
            }
            else
            {
                query = query.OrderByDescending(x => x.Id);
            }

            var pagedList = await PaginationList<NotifyTemplate>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            
            return new PaginationList<NotifyTemplateDto>(
                pagedList.TotalCount,
                pagedList.PageIndex,
                pagedList.PageSize,
                _mapper.Map<List<NotifyTemplateDto>>(pagedList.Items)
            );
        }

        public async Task<NotifyTemplate> AddAsync(NotifyTemplateReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = _mapper.Map<NotifyTemplate>(reqDto);
            
            entity.UpdateTime = DateTime.Now;

            await _context.Set<NotifyTemplate>().AddAsync(entity);
            await _context.SaveChangesAsync();
            
            return entity;
        }

        public async Task<bool> UpdateAsync(int id, NotifyTemplateReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<NotifyTemplate>().FindAsync(id)
                 ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));

            _mapper.Map(reqDto, entity);
            entity.UpdateTime = DateTime.Now;
            
            var result = await _context.SaveChangesAsync() > 0;
            if (result)
            {
                await RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }

        public async Task<bool> PatchAsync(int id, JsonPatchDocument<NotifyTemplateReqDto> patchDoc)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<NotifyTemplate>().FindAsync(id)
                 ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));

            var dto = _mapper.Map<NotifyTemplateReqDto>(entity);
            patchDoc.ApplyTo(dto);

            // Validate
            // (Optional) Manual validation or use Validator

            _mapper.Map(dto, entity);
            entity.UpdateTime = DateTime.Now;

            var result = await _context.SaveChangesAsync() > 0;
            if (result)
            {
                await RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }

        public async Task<bool> DeleteAsync(Expression<Func<NotifyTemplate, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entities = await _context.Set<NotifyTemplate>().Where(funcWhere).ToListAsync();
            if (!entities.Any()) return false;

            _context.Set<NotifyTemplate>().RemoveRange(entities);
            var result = await _context.SaveChangesAsync() > 0;
            if (result)
            {
                await RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }
    }
}
