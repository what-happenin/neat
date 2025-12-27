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
using Model.Models.Testing.Enums;
using Model.ViewModels;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System.Linq.Expressions;

using Services.System;

namespace Services.Testing
{
    /// <summary>
    /// 答卷服务实现
    /// 说明：提供答卷的查询/新增/更新/删除等能力；默认采用软删除策略。
    /// 参考 CourseService 的设计模式。
    /// </summary>
    public class AnswerSheetService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IAnswerSheetService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建答卷查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<AnswerSheet> BuildAnswerSheetQuery(AnswerSheetParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<AnswerSheet>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.TestPaperId.HasValue)
            {
                q = q.Where(c => c.TestPaperId == searchParam.TestPaperId.Value);
            }
            if (searchParam.QuizId.HasValue)
            {
                q = q.Where(c => c.QuizId == searchParam.QuizId.Value);
            }
            if (searchParam.MemberId.HasValue)
            {
                q = q.Where(c => c.MemberId == searchParam.MemberId.Value);
            }
            if (searchParam.IsSubmitted.HasValue)
            {
                q = q.Where(c => c.IsSubmitted == searchParam.IsSubmitted.Value);
            }
            if (searchParam.Status > 0)
            {
                q = q.Where(c => c.Status == (ExamPaperStatus)searchParam.Status);
            }
            return q;
        }

        /// <summary>
        /// 答卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(AnswerSheetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildAnswerSheetQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<AnswerSheet>(q, "-Id");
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
        /// 分页获取答卷列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<AnswerSheetDto>> GetPageAsync(PageParamater pageParam, AnswerSheetParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildAnswerSheetQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-Id";
            query = LinqExtensions.OrderByBatch<AnswerSheet>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<AnswerSheet>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<AnswerSheetDto>>(page.Items);
            return PaginationList<AnswerSheetDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增答卷
        /// </summary>
        public async Task<AnswerSheet> AddAsync(AnswerSheetReqDto reqDto)
        {
            var entity = _mapper.Map<AnswerSheet>(reqDto);
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            await _context.Set<AnswerSheet>().AddAsync(entity);
            await SaveAsync();

            return entity;
        }

        /// <summary>
        /// 更新答卷（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, AnswerSheetReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<AnswerSheet>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"答卷[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<AnswerSheet>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除答卷（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<AnswerSheet, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<AnswerSheet>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }
            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<AnswerSheet>(true);
            }
            return result;
        }
    }
}

