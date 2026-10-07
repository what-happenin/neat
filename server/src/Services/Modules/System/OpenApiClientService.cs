using AutoMapper;
using Core.Extensions;
using Core.Exceptions;
using DataAccess.Extensions;
using Contracts.Modules.System;
using Microsoft.EntityFrameworkCore;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;

using DataAccess.Repositories;
using Core.Models;

namespace Services.Modules.System
{
    /// <summary>
    /// 开放平台客户端服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责开放平台客户端凭据（AppKey/AppSecret）的管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class OpenApiClientService : IOpenApiClientService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;
        private readonly Repository _repository;
        private const string DefaultSortOrder = "SortOrder,-Id";

        public OpenApiClientService(IMapper mapper, ITextProvider textProvider, Repository repository)
        {
            _mapper = mapper;
            _textProvider = textProvider;
            _repository = repository;
        }

        /// <summary>
        /// 获取客户端列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<OpenApiClientDto>> GetListAsync(OpenApiClientParameter searchParam)
        {
            var query = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 默认排序
            query = LinqExtensions.OrderByBatch(query, DefaultSortOrder);

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<OpenApiClientDto>>(list);
        }

        /// <summary>
        /// 分页获取客户端列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<OpenApiClientDto>> GetPageAsync(PageParameter pageParam, OpenApiClientParameter searchParam)
        {
            var query = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<OpenApiClient>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<OpenApiClientDto>>(page.Items);
            return PaginationList<OpenApiClientDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 客户端下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(OpenApiClientParameter searchParam)
        {
            var q = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch(q, DefaultSortOrder);
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(static a => new OptionDto { Id = a.Id, Name = a.Name })
                              .Take(take)
                              .AsNoTracking()
                              .ToListAsync();

            var hasMore = rows.Count > finalLimit;
            var items = hasMore ? rows.Take(rows.Count - 1).ToList() : rows;

            return new OptionsResult<OptionDto>
            {
                Items = items,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 根据ID获取客户端详情
        /// </summary>
        public async Task<OpenApiClientDto> GetByIdAsync(long id)
        {
            var app = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));
            return _mapper.Map<OpenApiClientDto>(app);
        }

        /// <summary>
        /// 新增客户端
        /// </summary>
        public async Task<OpenApiClientDto> AddAsync(OpenApiClientReqDto reqDto)
        {
            if (await _repository.ExistsAsync<OpenApiClient>(x => x.AppKey == reqDto.AppKey))
            {
                throw new ResponseException(_textProvider.Get("System.OpenApiClient.AppKeyExists"));
            }

            var entity = _mapper.Map<OpenApiClient>(reqDto);
            await _repository.AddAsync(entity);
            return _mapper.Map<OpenApiClientDto>(entity);
        }

        /// <summary>
        /// 按ID更新客户端
        /// </summary>
        public async Task<bool> UpdateAsync(long id, OpenApiClientReqDto reqDto)
        {
            if (await _repository.ExistsAsync<OpenApiClient>(x => x.AppKey == reqDto.AppKey && x.Id != id))
            {
                throw new ResponseException(_textProvider.Get("System.OpenApiClient.AppKeyExists"));
            }

            var model = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));

            _mapper.Map(reqDto, model);
            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            return result;
        }

        /// <summary>
        /// 局部更新客户端（JSON Patch）
        /// </summary>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<OpenApiClientReqDto> patchDoc)
        {
            var model = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));

            var dtoToPatch = _mapper.Map<OpenApiClientReqDto>(model);
            patchDoc.ApplyTo(dtoToPatch);

            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                throw new ResponseException(errors);
            }

            _mapper.Map(dtoToPatch, model);

            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除客户端（物理删除/硬删）
        /// 注意：本方法将直接从数据库中移除记录，不保留删除标记。
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<OpenApiClient, bool>> funcWhere)
        {
            var list = await _repository.Query<OpenApiClient>().Where(funcWhere).ToListAsync();
            if (!list.Any())
            {
                return false;
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            return result;
        }
    }
}