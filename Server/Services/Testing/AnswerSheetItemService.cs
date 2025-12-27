using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using DBFactory.Database;
using IServices;
using IServices.Testing;
using Microsoft.EntityFrameworkCore;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System.Linq.Expressions;

using Services.System;

namespace Services.Testing
{
    /// <summary>
    /// 答卷明细服务实现
    /// 说明：提供答卷明细的查询/新增/更新/删除等能力；默认采用软删除策略。
    /// 参考 CourseService 的设计模式。
    /// </summary>
    public class AnswerSheetItemService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IAnswerSheetItemService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建答卷明细查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<AnswerSheetItem> BuildAnswerSheetItemQuery(AnswerSheetItemParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<AnswerSheetItem>().AsQueryable();
            q = q.Where(c => !c.IsDeleted);

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.AnswerSheetId.HasValue)
            {
                q = q.Where(c => c.AnswerSheetId == searchParam.AnswerSheetId.Value);
            }
            if (searchParam.TestPaperId.HasValue)
            {
                q = q.Where(c => c.TestPaperId == searchParam.TestPaperId.Value);
            }
            if (searchParam.QuestionId.HasValue)
            {
                q = q.Where(c => c.QuestionId == searchParam.QuestionId.Value);
            }
            if (searchParam.IsCorrect.HasValue)
            {
                q = q.Where(c => c.IsCorrect == searchParam.IsCorrect.Value);
            }
            if (searchParam.ScoreStatus.HasValue)
            {
                q = q.Where(c => c.ScoreStatus == searchParam.ScoreStatus.Value);
            }
            return q;
        }

        /// <summary>
        /// 答卷明细下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(AnswerSheetItemParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildAnswerSheetItemQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<AnswerSheetItem>(q, "-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(c => new OptionDto { Id = c.Id, Name = c.Id.ToString() })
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
        /// 分页获取答卷明细列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<AnswerSheetItemDto>> GetPageAsync(PageParamater pageParam, AnswerSheetItemParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildAnswerSheetItemQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch<AnswerSheetItem>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<AnswerSheetItem>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<AnswerSheetItemDto>>(page.Items);
            return PaginationList<AnswerSheetItemDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增答卷明细
        /// </summary>
        public async Task<AnswerSheetItem> AddAsync(AnswerSheetItemReqDto reqDto)
        {
            var entity = _mapper.Map<AnswerSheetItem>(reqDto);
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            await _context.Set<AnswerSheetItem>().AddAsync(entity);
            await SaveAsync();

            return entity;
        }

        /// <summary>
        /// 更新答卷明细（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, AnswerSheetItemReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<AnswerSheetItem>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"答卷明细[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<AnswerSheetItem>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除答卷明细（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<AnswerSheetItem, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<AnswerSheetItem>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }
            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<AnswerSheetItem>(true);
            }
            return result;
        }
    }
}

