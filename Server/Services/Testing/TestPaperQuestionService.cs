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
    /// 试卷题目服务实现
    /// 说明：提供试卷题目的查询/新增/更新/删除等能力；默认采用软删除策略。
    /// 参考 CourseService 的设计模式。
    /// </summary>
    public class TestPaperQuestionService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), ITestPaperQuestionService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建试卷题目查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<TestPaperQuestion> BuildTestPaperQuestionQuery(TestPaperQuestionParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<TestPaperQuestion>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.TestPaperId.HasValue)
            {
                q = q.Where(c => c.TestPaperId == searchParam.TestPaperId.Value);
            }
            if (searchParam.QuestionId.HasValue)
            {
                q = q.Where(c => c.QuestionId == searchParam.QuestionId.Value);
            }
            if (searchParam.IsActive.HasValue)
            {
                q = q.Where(c => c.IsActive == searchParam.IsActive.Value);
            }
            if (searchParam.SourceType.HasValue)
            {
                q = q.Where(c => c.SourceType == searchParam.SourceType.Value);
            }
            return q;
        }

        /// <summary>
        /// 试卷题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(TestPaperQuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildTestPaperQuestionQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<TestPaperQuestion>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(c => new OptionDto { Id = c.Id, Name = c.QuestionNumber.ToString() })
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
        /// 分页获取试卷题目列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<TestPaperQuestionDto>> GetPageAsync(PageParamater pageParam, TestPaperQuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildTestPaperQuestionQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<TestPaperQuestion>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<TestPaperQuestion>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<TestPaperQuestionDto>>(page.Items);
            return PaginationList<TestPaperQuestionDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增试卷题目
        /// </summary>
        public async Task<TestPaperQuestion> AddAsync(TestPaperQuestionReqDto reqDto)
        {
            var entity = _mapper.Map<TestPaperQuestion>(reqDto);
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            await _context.Set<TestPaperQuestion>().AddAsync(entity);
            await SaveAsync();

            return entity;
        }

        /// <summary>
        /// 更新试卷题目（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, TestPaperQuestionReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<TestPaperQuestion>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"试卷题目[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<TestPaperQuestion>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除试卷题目（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<TestPaperQuestion, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<TestPaperQuestion>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }
            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<TestPaperQuestion>(true);
            }
            return result;
        }
    }
}

