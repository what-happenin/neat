using AutoMapper;
using Core.Enums;
using Core.Extensions;
using Core.Helpers;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using DataAccess.Extensions;
using Contracts;
using Contracts.System;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.System;
using Domain.Dtos;
using Domain.Dtos.System;
using Domain.Dtos.Common;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Services.System
{
    /// <summary>
    /// 三方应用服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责第三方应用接入管理
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class SysAppService : BaseService, ISysAppService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;
        private const string DefaultSortOrder = "SortOrder,-Id";

        public SysAppService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, IUserService userService,  ITextProvider textProvider)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _userService = userService;
            _textProvider = textProvider;
        }

        /// <summary>
        /// 获取应用列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<SysAppDto>> GetListAsync(SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var query = _context.Set<SysApp>().ApplyFilters(searchParam);

            // 默认排序
            query = LinqExtensions.OrderByBatch<SysApp>(query, DefaultSortOrder);

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<SysAppDto>>(list);
        }

        /// <summary>
        /// 分页获取应用列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<SysAppDto>> GetPageAsync(PageParameter pageParam, SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<SysApp>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch<SysApp>(query, orderBy);

            var page = await PaginationList<SysApp>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<SysAppDto>>(page.Items);
            return PaginationList<SysAppDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 应用下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(SysAppParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = _context.Set<SysApp>().ApplyFilters(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<SysApp>(q, DefaultSortOrder);
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(a => new OptionDto { Id = a.Id, Name = a.Name })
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
        /// 根据ID获取应用详情
        /// </summary>
        public async Task<SysAppDto> GetByIdAsync(long id)
        {
            var app = await QueryAsync<SysApp>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.SysApp.NotFound", id));
            return _mapper.Map<SysAppDto>(app);
        }

        /// <summary>
        /// 新增应用
        /// </summary>
        public async Task<SysAppDto> AddAsync(SysAppReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            if (await _context.Set<SysApp>().AnyAsync(x => x.AppKey == reqDto.AppKey))
            {
                throw new ResponseException(_textProvider.Get("System.SysApp.AppKeyExists"));
            }

            var entity = _mapper.Map<SysApp>(reqDto);
            await base.AddAsync(entity);
            return _mapper.Map<SysAppDto>(entity);
        }

        /// <summary>
        /// 按ID更新应用
        /// </summary>
        public async Task<bool> UpdateAsync(long id, SysAppReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            if (await _context.Set<SysApp>().AnyAsync(x => x.AppKey == reqDto.AppKey && x.Id != id))
            {
                throw new ResponseException(_textProvider.Get("System.SysApp.AppKeyExists"));
            }

            var model = await _context.Set<SysApp>().FirstOrDefaultAsync(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("System.SysApp.NotFound", id));

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<SysApp>(true);
            }
            return result;
        }

        /// <summary>
        /// 局部更新应用（JSON Patch）
        /// </summary>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<SysAppReqDto> patchDoc)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var model = await _context.Set<SysApp>().FirstOrDefaultAsync(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.SysApp.NotFound", id));

            var dtoToPatch = _mapper.Map<SysAppReqDto>(model);
            patchDoc.ApplyTo(dtoToPatch);

            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                throw new ResponseException(errors);
            }

            _mapper.Map(dtoToPatch, model);

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<SysApp>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除应用（物理删除/硬删）
        /// 注意：本方法将直接从数据库中移除记录，不保留删除标记。
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<SysApp, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<SysApp>().Where(funcWhere).ToListAsync();
            if (!list.Any())
            {
                return false;
            }

            _context.Set<SysApp>().RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<SysApp>(true);
            }
            return result;
        }
    }
}
