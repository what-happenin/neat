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
    /// 试卷服务实现
    /// 说明：提供试卷的查询/新增/更新/删除等能力；默认采用软删除策略。
    /// 参考 CourseService 的设计模式。
    /// </summary>
    public class TestPaperService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), ITestPaperService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建试卷查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<TestPaper> BuildTestPaperQuery(TestPaperParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<TestPaper>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.Type.HasValue)
            {
                q = q.Where(c => c.Type == searchParam.Type.Value);
            }
            if (searchParam.Status > 0)
            {
                q = q.Where(c => c.Status == (TestPaperStatus)searchParam.Status);
            }
            if (searchParam.IsActive.HasValue)
            {
                q = q.Where(c => c.IsActive == searchParam.IsActive.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(c => (c.Name != null && c.Name.Contains(kw))
                               || (c.Code != null && c.Code.Contains(kw))
                               || (c.Description != null && c.Description.Contains(kw)));
            }
            return q;
        }

        /// <summary>
        /// 试卷下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(TestPaperParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildTestPaperQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<TestPaper>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(c => new OptionDto { Id = c.Id, Name = c.Name! })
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
        /// 分页获取试卷列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<TestPaperDto>> GetPageAsync(PageParamater pageParam, TestPaperParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildTestPaperQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<TestPaper>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<TestPaper>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<TestPaperDto>>(page.Items);
            return PaginationList<TestPaperDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增试卷
        /// </summary>
        public async Task<TestPaper> AddAsync(TestPaperReqDto reqDto)
        {
            var entity = _mapper.Map<TestPaper>(reqDto);
            // 若前端未传或为空，则由后端自动生成编码（只读展示）
            if (string.IsNullOrWhiteSpace(entity.Code))
            {
                entity.Code = UtilHelper.GenerateRandomCode("TP", 18);
            }
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            await _context.Set<TestPaper>().AddAsync(entity);
            await SaveAsync();

            return entity;
        }

        /// <summary>
        /// 更新试卷（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, TestPaperReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<TestPaper>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"试卷[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<TestPaper>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除试卷（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<TestPaper, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<TestPaper>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }
            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<TestPaper>(true);
            }
            return result;
        }
    }
}

