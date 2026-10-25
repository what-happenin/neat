using AutoMapper;
using Core.Exceptions;
using Core.Extensions;
using DataAccess.Repositories;
using Core.Models;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Dtos;
using Domain.Dtos.Common;
using Domain.Entities.Identity;
using Domain.Dtos.Identity;
using Contracts.Modules.Identity;

namespace Services.Modules.Identity
{
    /// <summary>
    /// 岗位服务实现
    /// </summary>
    /// <remarks>
    /// 生成代码说明：
    /// 1. 支持自定义排序：分页按 searchParam.OrderBy（如 "SortOrder,-Id"）排序，缺省按 Id。
    /// 2. 唯一性校验：codegen.vue 中勾选"唯一"的字段，Add/Update 生成 ExistsAsync 防重校验。
    /// 3. 事务：当前写操作为单表粒度，未强制包 <c>IUnitOfWork</c>；若后续业务需要多表级联写入，
    ///    请在对应方法内用 <c>_repository.UnitOfWork.BeginTransactionAsync()</c> 自行包裹。
    /// 4. 缓存：项目默认未开启实体查询缓存，写操作不生成 RemoveCacheAsync；若实体接入缓存请手动补。
    /// </remarks>
    public class PositionService : IPositionService
    {
        private const string DefaultSortOrder = "Id";
        private readonly Repository _repository;
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public PositionService(Repository repository, IMapper mapper, ITextProvider textProvider)
        {
            _repository = repository;
            _mapper = mapper;
            _textProvider = textProvider;
        }

        /// <inheritdoc />
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(PositionParameter searchParam)
        {
            var q = _repository.Query<Position>().AsNoTracking();
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;
            var rows = await q
                .Select(static a => new OptionDto { Id = a.Id, Name = a.Name })
                .Take(take)
                .ToListAsync();
            var hasMore = rows.Count > finalLimit;
            return new OptionsResult<OptionDto>
            {
                Items = hasMore ? rows.Take(rows.Count - 1).ToList() : rows,
                HasMore = hasMore
            };
        }

        /// <inheritdoc />
        public async Task<PaginationList<PositionDto>> GetPageAsync(PageParameter pageParam, PositionParameter searchParam)
        {
            var query = _repository.Query<Position>();
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                query = query.Where(x =>
                    (x.Name != null && x.Name.Contains(searchParam.Keyword)) ||
                    (x.Code != null && x.Code.Contains(searchParam.Keyword)) ||
                    (x.Description != null && x.Description.Contains(searchParam.Keyword))
                );
            }

            // 自定义排序：searchParam.OrderBy（如 "SortOrder,-Id"）优先，缺省按 Id
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<Position>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var items = _mapper.Map<List<PositionDto>>(page.Items);
            return PaginationList<PositionDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, items);
        }

        /// <inheritdoc />
        public async Task<PositionDto> GetByIdAsync(long id)
        {
            var entity = await _repository.QueryAsync<Position>(x => x.Id == id)
                ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound"));
            return _mapper.Map<PositionDto>(entity);
        }

        /// <inheritdoc />
        public async Task<PositionDto> AddAsync(PositionReqDto reqDto)
        {

            var entity = _mapper.Map<Position>(reqDto);
            await _repository.AddAsync(entity);
            return _mapper.Map<PositionDto>(entity);
        }

        /// <inheritdoc />
        public async Task UpdateAsync(long id, PositionReqDto reqDto)
        {
            var model = await _repository.QueryAsync<Position>(x => x.Id == id)
                ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound"));

            _mapper.Map(reqDto, model);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException(_textProvider.Get("Common.UpdateFailed"));
            }
        }

        /// <inheritdoc />
        public async Task PatchAsync(long id, JsonPatchDocument<PositionReqDto> patchDoc)
        {
            var model = await _repository.QueryAsync<Position>(x => x.Id == id)
                ?? throw new ResponseException(_textProvider.Get("Common.DataNotFound"));

            // 主键路径不允许出现在 patch 操作中
            var forbidden = patchDoc.Operations.Any(op =>
                !string.IsNullOrWhiteSpace(op.path)
                && op.path.Contains("id", StringComparison.OrdinalIgnoreCase));
            if (forbidden)
            {
                throw new ResponseException(_textProvider.Get("Common.PrimaryKeyPatchNotAllowed"));
            }

            var dtoToPatch = _mapper.Map<PositionReqDto>(model);
            patchDoc.ApplyTo(dtoToPatch);

            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                throw new ResponseException(errors);
            }

            _mapper.Map(dtoToPatch, model);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException(_textProvider.Get("Common.UpdateFailed"));
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(Expression<Func<Position, bool>> funcWhere)
        {
            var list = await _repository.Query<Position>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Common.DataNotFound"));
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException(_textProvider.Get("Common.DeleteFailed"));
            }
        }
    }
}
