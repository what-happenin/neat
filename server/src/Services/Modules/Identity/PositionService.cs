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
    /// 业务约束（在生成代码基础上补齐）：
    /// 1. 岗位编码唯一：Add/Update 均做 ExistsAsync 防重校验，重复时返回明确提示。
    /// 2. 删除保护：岗位被用户引用（ApplicationUser.PositionId）时禁止删除；批量删除同样整批拒绝并列出占用岗位。
    /// 3. 状态筛选：列表/Options 支持按 Status（1 启用 / 0 禁用 / -1 全部）过滤。
    /// </remarks>
    public class PositionService : IPositionService
    {
        private const string DefaultSortOrder = "Id";
        private readonly Repository _repository;
        private readonly IMapper _mapper;

        public PositionService(Repository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(PositionParameter searchParam)
        {
            var q = _repository.Query<Position>().AsNoTracking();
            // 状态筛选：Status >= 0 时按启用/禁用过滤（用户编辑页下拉只传 1 取启用岗位）
            if (searchParam.Status >= 0)
            {
                q = q.Where(x => x.IsActive == (searchParam.Status == 1));
            }
            // 下拉选项默认按显示排序升序、Id 升序，保证返回顺序稳定
            q = q.OrderBy(static x => x.SortOrder).ThenBy(static x => x.Id);
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 1000);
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

            // 状态筛选：Status >= 0 时按启用/禁用过滤（1 启用 / 0 禁用，-1 为全部）
            if (searchParam.Status >= 0)
            {
                query = query.Where(x => x.IsActive == (searchParam.Status == 1));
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
                ?? throw new ResponseException($"岗位[{id}]不存在或已删除");
            return _mapper.Map<PositionDto>(entity);
        }

        /// <inheritdoc />
        public async Task<PositionDto> AddAsync(PositionReqDto reqDto)
        {
            // 编码唯一校验：空编码跳过（可空字段允许多条为空，与数据库唯一索引口径一致）
            if (!string.IsNullOrWhiteSpace(reqDto.Code)
                && await _repository.ExistsAsync<Position>(x => x.Code == reqDto.Code))
            {
                throw new ResponseException($"岗位编码[{reqDto.Code}]已存在，请更换");
            }

            var entity = _mapper.Map<Position>(reqDto);
            await _repository.AddAsync(entity);
            return _mapper.Map<PositionDto>(entity);
        }

        /// <inheritdoc />
        public async Task UpdateAsync(long id, PositionReqDto reqDto)
        {
            var model = await _repository.QueryAsync<Position>(x => x.Id == id)
                ?? throw new ResponseException($"岗位[{id}]不存在或已删除");

            // 编码唯一校验（排除自身）
            if (!string.IsNullOrWhiteSpace(reqDto.Code)
                && await _repository.ExistsAsync<Position>(x => x.Id != id && x.Code == reqDto.Code))
            {
                throw new ResponseException($"岗位编码[{reqDto.Code}]已存在，请更换");
            }

            _mapper.Map(reqDto, model);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("更新失败");
            }
        }

        /// <inheritdoc />
        public async Task PatchAsync(long id, JsonPatchDocument<PositionReqDto> patchDoc)
        {
            var model = await _repository.QueryAsync<Position>(x => x.Id == id)
                ?? throw new ResponseException($"岗位[{id}]不存在或已删除");

            // 主键路径不允许出现在 patch 操作中
            var forbidden = patchDoc.Operations.Any(op =>
                !string.IsNullOrWhiteSpace(op.path)
                && op.path.Contains("id", StringComparison.OrdinalIgnoreCase));
            if (forbidden)
            {
                throw new ResponseException("主键不允许局部更新");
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

            // 编码唯一校验（排除自身）
            if (!string.IsNullOrWhiteSpace(dtoToPatch.Code)
                && await _repository.ExistsAsync<Position>(x => x.Id != id && x.Code == dtoToPatch.Code))
            {
                throw new ResponseException($"岗位编码[{dtoToPatch.Code}]已存在，请更换");
            }

            _mapper.Map(dtoToPatch, model);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("更新失败");
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(Expression<Func<Position, bool>> funcWhere)
        {
            var list = await _repository.Query<Position>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException("数据不存在或已删除");
            }

            // 删除保护：被用户引用的岗位禁止删除（后端为准，前端提示只是辅助）。
            // 引用检查忽略数据权限/软删查询过滤器：删除保护是"硬约束"，与当前请求上下文无关；
            // 若只查可见用户，非超管会漏判他人创建的用户引用、注销用户（IsDeleted）引用也查不到，
            // 最终下钻到物理删除时被 FK 拒绝抛 500，而非明确 400。
            var positionIds = list.Select(static x => x.Id).ToList();
            var usedIds = await _repository.Query<ApplicationUser>()
                .IgnoreQueryFilters()
                .Where(x => x.PositionId != null && positionIds.Contains(x.PositionId.Value))
                .Select(static x => x.PositionId)
                .Distinct()
                .ToListAsync();
            if (usedIds.Count > 0)
            {
                var usedNames = list
                    .Where(x => usedIds.Contains(x.Id))
                    .Select(static x => x.Name)
                    .ToList();
                throw new ResponseException($"岗位[{string.Join("、", usedNames)}]已被用户使用，请先调整相关账号的岗位后再删除");
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("删除失败");
            }
        }
    }
}
