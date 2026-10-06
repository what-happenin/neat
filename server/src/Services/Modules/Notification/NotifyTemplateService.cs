using AutoMapper;
using Core.Extensions;
using Core.Exceptions;
using DataAccess.Repositories;
using Contracts.Modules.Notification;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using System.Linq.Expressions;
using Server.Core.Infrastructure.Localization.Abstractions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Infrastructure.Cache;
using Core.Models;

namespace Services.Modules.Notification
{
    /// <summary>
    /// 消息模板服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责管理通知内容的模板
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class NotifyTemplateService(Repository repository, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
        : BaseService(repository, cacheService), INotifyTemplateService
    {
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        public async Task<IEnumerable<NotifyTemplateDto>> GetListAsync(NotifyTemplateParameter searchParam)
        {
            var query = _repository.Query<NotifyTemplate>(asNoTracking: true);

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
            query = !string.IsNullOrEmpty(searchParam.OrderBy) ? query.OrderByBatch(searchParam.OrderBy) : query.OrderByDescending(x => x.Id);

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<NotifyTemplateDto>>(list);
        }

        public async Task<PaginationList<NotifyTemplateDto>> GetPageAsync(PageParameter pageParam, NotifyTemplateParameter searchParam)
        {
            var query = _repository.Query<NotifyTemplate>(asNoTracking: true);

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
            query = !string.IsNullOrEmpty(searchParam.OrderBy) ? query.OrderByBatch(searchParam.OrderBy) : query.OrderByDescending(x => x.Id);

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
            var entity = _mapper.Map<NotifyTemplate>(reqDto);

            entity.UpdateTime = DateTime.Now;

            await _repository.AddAsync(entity, autoSave: false);
            await _repository.SaveChangesAsync();

            return entity;
        }

        public async Task<bool> UpdateAsync(int id, NotifyTemplateReqDto reqDto)
        {
            var entity = await _repository.FindAsync<NotifyTemplate>(id)
                 ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));

            _mapper.Map(reqDto, entity);
            entity.UpdateTime = DateTime.Now;

            var result = await _repository.SaveChangesAsync() > 0;
            if (result)
            {
                await _repository.RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }

        public async Task<bool> PatchAsync(int id, JsonPatchDocument<NotifyTemplateReqDto> patchDoc)
        {
            var entity = await _repository.FindAsync<NotifyTemplate>(id)
                 ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));

            var dto = _mapper.Map<NotifyTemplateReqDto>(entity);
            patchDoc.ApplyTo(dto);

            // Validate
            // (Optional) Manual validation or use Validator

            _mapper.Map(dto, entity);
            entity.UpdateTime = DateTime.Now;

            var result = await _repository.SaveChangesAsync() > 0;
            if (result)
            {
                await _repository.RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }

        public async Task<bool> DeleteAsync(Expression<Func<NotifyTemplate, bool>> funcWhere)
        {
            var entities = await _repository.Query<NotifyTemplate>().Where(funcWhere).ToListAsync();
            if (!entities.Any())
            {
                return false;
            }

            await _repository.DeleteRangeAsync(entities, autoSave: false);
            var result = await _repository.SaveChangesAsync() > 0;
            if (result)
            {
                await _repository.RemoveCacheAsync<NotifyTemplate>(true);
            }
            return result;
        }

        /// <inheritdoc />
        public async Task<NotifyTemplate?> GetEntityAsync(int id)
            => await _repository.QueryAsync<NotifyTemplate>(x => x.Id == id);

        /// <inheritdoc />
        public async Task<NotifyTemplate?> GetByCallIndexAsync(int type, string callIndex)
        {
            var index = callIndex.ToLower();
            return await _repository.QueryAsync<NotifyTemplate>(
                x => x.Type == (byte)type && x.CallIndex != null && x.CallIndex.ToLower() == index);
        }
    }
}
