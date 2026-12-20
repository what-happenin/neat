using AutoMapper;
using Contracts.Modules.System;
using Core.Exceptions;
using Core.Extensions;
using Core.Models;
using DataAccess.Repositories;
using Domain.Abstractions.Dtos;
using Domain.Dtos.System;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.System
{
    /// <summary>
    /// 字典服务实现（两级字典：类型 DictType + 数据 DictData）
    /// </summary>
    /// <remarks>
    /// 业务约束：
    /// 1. 字典类型编码唯一：Add/Update 均做 ExistsAsync 防重校验（正则约束由 DTO 校验层完成）。
    /// 2. 删除保护：类型下存在数据时禁止删除（先清数据再删类型）。
    /// 3. 数据 value 同类型下唯一：Add/Update 校验（保证字典取值稳定，业务 side 按 value 落库）。
    /// 4. 公共查询：仅返回启用类型 + 启用数据，按 SortOrder 升序、Id 升序（下拉顺序稳定）。
    /// </remarks>
    public class DictService : IDictService
    {
        private const string DefaultSortOrder = "Id";
        private readonly Repository _repository;
        private readonly IMapper _mapper;

        public DictService(Repository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // ==================== 字典类型 ====================

        /// <inheritdoc />
        public async Task<PaginationList<DictTypeDto>> GetTypePageAsync(PageParameter pageParam, DictTypeParameter searchParam)
        {
            var query = _repository.Query<DictType>();
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                query = query.Where(x =>
                    (x.Name != null && x.Name.Contains(searchParam.Keyword)) ||
                    (x.Code != null && x.Code.Contains(searchParam.Keyword)));
            }
            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == searchParam.IsActive.Value);
            }

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<DictType>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var items = _mapper.Map<List<DictTypeDto>>(page.Items);
            return PaginationList<DictTypeDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, items);
        }

        /// <inheritdoc />
        public async Task<DictTypeDto> GetTypeByIdAsync(int id)
        {
            var entity = await _repository.QueryAsync<DictType>(x => x.Id == id)
                ?? throw new ResponseException($"字典类型[{id}]不存在或已删除");
            return _mapper.Map<DictTypeDto>(entity);
        }

        /// <inheritdoc />
        public async Task<DictTypeDto> AddTypeAsync(DictTypeReqDto reqDto)
        {
            // 编码唯一校验
            if (await _repository.ExistsAsync<DictType>(x => x.Code == reqDto.Code))
            {
                throw new ResponseException($"字典类型[{reqDto.Code}]已存在，请更换");
            }

            var entity = _mapper.Map<DictType>(reqDto);
            try
            {
                await _repository.AddAsync(entity);
            }
            catch (DbUpdateException)
            {
                // 并发兜底：唯一索引冲突（check-then-act 窗口）转为业务提示
                throw new ResponseException($"字典类型[{reqDto.Code}]已存在，请更换");
            }
            return _mapper.Map<DictTypeDto>(entity);
        }

        /// <inheritdoc />
        public async Task UpdateTypeAsync(int id, DictTypeReqDto reqDto)
        {
            var model = await _repository.QueryAsync<DictType>(x => x.Id == id)
                ?? throw new ResponseException($"字典类型[{id}]不存在或已删除");

            // 编码唯一校验（排除自身）
            if (await _repository.ExistsAsync<DictType>(x => x.Id != id && x.Code == reqDto.Code))
            {
                throw new ResponseException($"字典类型[{reqDto.Code}]已存在，请更换");
            }

            _mapper.Map(reqDto, model);
            try
            {
                if (!await _repository.SaveAsync())
                {
                    throw new ResponseException("更新失败");
                }
            }
            catch (DbUpdateException)
            {
                // 并发兜底：唯一索引冲突
                throw new ResponseException($"字典类型[{reqDto.Code}]已存在，请更换");
            }
        }

        /// <inheritdoc />
        public async Task DeleteTypeAsync(Expression<Func<DictType, bool>> funcWhere)
        {
            var list = await _repository.Query<DictType>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException("数据不存在或已删除");
            }

            // 删除保护：类型下存在数据时禁止删除（需先清数据，避免悬空数据静默丢弃）
            await EnsureNoDataUnderTypesAsync(list.Select(static x => x.Code));

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("删除失败");
            }
        }

        /// <inheritdoc />
        public async Task DeleteTypeBatchAsync(IEnumerable<int> ids)
        {
            var idList = ids?.Distinct().ToList() ?? new List<int>();
            if (idList.Count == 0)
            {
                throw new ResponseException("请选择要删除的记录");
            }

            var list = await _repository.Query<DictType>().Where(x => idList.Contains(x.Id)).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException("数据不存在或已删除");
            }

            // 删除保护：任一下有数据即整批拒绝（一次事务，all-or-nothing）
            await EnsureNoDataUnderTypesAsync(list.Select(static x => x.Code));

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("删除失败");
            }
        }

        /// <summary>
        /// 删除保护检查（单删/批删共用）：任一类型下存在字典数据即整批拒绝。
        /// 说明：仅保护「类型下有数据」这一数据完整性边界，**不做业务引用检查**——
        /// 字典是弱耦合键值配置，业务侧按 Value 强绑定的场景应自行维护，
        /// 在字典层扫描业务引用成本高、误报多，无收益。
        /// </summary>
        private async Task EnsureNoDataUnderTypesAsync(IEnumerable<string?> codes)
        {
            var codeList = codes.Where(static c => !string.IsNullOrWhiteSpace(c)).Cast<string>().ToList();
            if (codeList.Count == 0)
            {
                return;
            }

            var usedCodes = await _repository.Query<DictData>()
                .Where(x => codeList.Contains(x.TypeCode))
                .Select(static x => x.TypeCode)
                .Distinct()
                .ToListAsync();
            if (usedCodes.Count > 0)
            {
                throw new ResponseException($"字典类型[{string.Join("、", usedCodes)}]下存在字典数据，请先删除相关数据后再删除");
            }
        }

        // ==================== 字典数据 ====================

        /// <inheritdoc />
        public async Task<PaginationList<DictDataDto>> GetDataPageAsync(PageParameter pageParam, DictDataParameter searchParam)
        {
            var query = _repository.Query<DictData>();
            if (!string.IsNullOrWhiteSpace(searchParam.TypeCode))
            {
                query = query.Where(x => x.TypeCode == searchParam.TypeCode);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                query = query.Where(x => x.Label != null && x.Label.Contains(searchParam.Keyword));
            }
            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == searchParam.IsActive.Value);
            }

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<DictData>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var items = _mapper.Map<List<DictDataDto>>(page.Items);
            return PaginationList<DictDataDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, items);
        }

        /// <inheritdoc />
        public async Task<DictDataDto> GetDataByIdAsync(int id)
        {
            var entity = await _repository.QueryAsync<DictData>(x => x.Id == id)
                ?? throw new ResponseException($"字典数据[{id}]不存在或已删除");
            return _mapper.Map<DictDataDto>(entity);
        }

        /// <inheritdoc />
        public async Task<DictDataDto> AddDataAsync(DictDataReqDto reqDto)
        {
            // 类型必须存在且启用（防止悬空数据）
            var typeExists = await _repository.ExistsAsync<DictType>(x => x.Code == reqDto.TypeCode && x.IsActive);
            if (!typeExists)
            {
                throw new ResponseException($"字典类型[{reqDto.TypeCode}]不存在或已停用");
            }

            // 同类型下 value 唯一
            if (await _repository.ExistsAsync<DictData>(x => x.TypeCode == reqDto.TypeCode && x.Value == reqDto.Value))
            {
                throw new ResponseException($"字典类型[{reqDto.TypeCode}]下键值[{reqDto.Value}]已存在，请更换");
            }

            var entity = _mapper.Map<DictData>(reqDto);
            try
            {
                await _repository.AddAsync(entity);
            }
            catch (DbUpdateException)
            {
                // 并发兜底：唯一索引（TypeCode+Value）冲突
                throw new ResponseException($"字典类型[{reqDto.TypeCode}]下键值[{reqDto.Value}]已存在，请更换");
            }
            return _mapper.Map<DictDataDto>(entity);
        }

        /// <inheritdoc />
        public async Task UpdateDataAsync(int id, DictDataReqDto reqDto)
        {
            var model = await _repository.QueryAsync<DictData>(x => x.Id == id)
                ?? throw new ResponseException($"字典数据[{id}]不存在或已删除");

            // value 唯一（排除自身，类型不变场景）
            if (await _repository.ExistsAsync<DictData>(x => x.Id != id && x.TypeCode == reqDto.TypeCode && x.Value == reqDto.Value))
            {
                throw new ResponseException($"字典类型[{reqDto.TypeCode}]下键值[{reqDto.Value}]已存在，请更换");
            }

            _mapper.Map(reqDto, model);
            try
            {
                if (!await _repository.SaveAsync())
                {
                    throw new ResponseException("更新失败");
                }
            }
            catch (DbUpdateException)
            {
                // 并发兜底：唯一索引（TypeCode+Value）冲突
                throw new ResponseException($"字典类型[{reqDto.TypeCode}]下键值[{reqDto.Value}]已存在，请更换");
            }
        }

        /// <inheritdoc />
        public async Task DeleteDataAsync(Expression<Func<DictData, bool>> funcWhere)
        {
            var list = await _repository.Query<DictData>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException("数据不存在或已删除");
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("删除失败");
            }
        }

        /// <inheritdoc />
        public async Task DeleteDataBatchAsync(IEnumerable<int> ids)
        {
            var idList = ids?.Distinct().ToList() ?? new List<int>();
            if (idList.Count == 0)
            {
                throw new ResponseException("请选择要删除的记录");
            }

            var list = await _repository.Query<DictData>().Where(x => idList.Contains(x.Id)).ToListAsync();
            if (list.Count == 0)
            {
                throw new ResponseException("数据不存在或已删除");
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            if (!await _repository.SaveAsync())
            {
                throw new ResponseException("删除失败");
            }
        }

        // ==================== 公共查询 ====================

        /// <inheritdoc />
        public async Task<List<DictOptionDto>> GetOptionsAsync(string typeCode)
        {
            if (string.IsNullOrWhiteSpace(typeCode))
            {
                return new List<DictOptionDto>();
            }

            // 先判类型启用：不存在或停用 → 空（保证“仅对启用类型暴露数据”的契约）
            if (!await _repository.ExistsAsync<DictType>(x => x.Code == typeCode && x.IsActive))
            {
                return new List<DictOptionDto>();
            }

            return await _repository.Query<DictData>()
                .Where(x => x.TypeCode == typeCode && x.IsActive)
                .OrderBy(static x => x.SortOrder).ThenBy(static x => x.Id)
                .Select(static x => new DictOptionDto
                {
                    Label = x.Label,
                    Value = x.Value,
                    IsDefault = x.IsDefault,
                    ListClass = x.ListClass,
                })
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Dictionary<string, List<DictOptionDto>>> GetOptionsBatchAsync(IEnumerable<string> typeCodes)
        {
            var codes = typeCodes?
                .Where(static c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .ToList() ?? new List<string>();
            if (codes.Count == 0)
            {
                return new Dictionary<string, List<DictOptionDto>>();
            }

            // 一次取出启用类型集合，避免逐个类型 N+1 判断
            var activeTypes = await _repository.Query<DictType>()
                .Where(x => codes.Contains(x.Code) && x.IsActive)
                .Select(static x => x.Code)
                .ToHashSetAsync();
            if (activeTypes.Count == 0)
            {
                return new Dictionary<string, List<DictOptionDto>>();
            }

            var rows = await _repository.Query<DictData>()
                .Where(x => activeTypes.Contains(x.TypeCode) && x.IsActive)
                .OrderBy(static x => x.SortOrder).ThenBy(static x => x.Id)
                .Select(static x => new DictionaryValueRow
                {
                    TypeCode = x.TypeCode,
                    Label = x.Label,
                    Value = x.Value,
                    IsDefault = x.IsDefault,
                    ListClass = x.ListClass,
                })
                .ToListAsync();

            return rows
                .GroupBy(static r => r.TypeCode)
                .ToDictionary(
                    static g => g.Key,
                    static g => g.Select(static r => new DictOptionDto
                    {
                        Label = r.Label,
                        Value = r.Value,
                        IsDefault = r.IsDefault,
                        ListClass = r.ListClass,
                    }).ToList());
        }

        /// <summary>
        /// 批量查询的中间投影行（避免额外实体/DTO）
        /// </summary>
        private sealed class DictionaryValueRow
        {
            public string TypeCode { get; set; } = string.Empty;
            public string Label { get; set; } = string.Empty;
            public string Value { get; set; } = string.Empty;
            public bool IsDefault { get; set; }
            public string? ListClass { get; set; }
        }
    }
}