using AutoMapper;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using DBFactory.Extensions;
using IServices;
using IServices.Learning;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using Model.Models.Learning;
using Model.Models.Learning.Enums;
using Model.ViewModels;
using Model.ViewModels.Learning;
using Server.Common.Infrastructure.Localization.Abstractions;
using System.Linq.Expressions;
using Model.ViewModels.Common;
using Services.System;

namespace Services.Learning
{
    /// <summary>
    /// 课程服务实现
    /// 说明：提供课程的查询/更新/删除等能力；默认采用软删除策略。
    /// </summary>
    public class CourseService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
        : BaseService(contextFactory, cacheService), ICourseService
    {
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 统一构建课程查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<Course> BuildCourseQuery(CourseParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<Course>().AsQueryable();
            q = q.Where(c => !c.IsDeleted);

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.CategoryId.HasValue)
            {
                q = q.Where(c => c.CategoryId == searchParam.CategoryId.Value);
            }
            if (searchParam.IsActive.HasValue)
            {
                q = q.Where(c => c.IsActive == searchParam.IsActive.Value);
            }
            if (searchParam.Status > 0)
            {
                q = q.Where(c => c.Status == (CourseStatus)searchParam.Status);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(c => (c.Name != null && c.Name.Contains(kw))
                               || (c.Code != null && c.Code.Contains(kw))
                               || (c.Description != null && c.Description.Contains(kw))
                               || (c.Summary != null && c.Summary.Contains(kw)));
            }
            return q;
        }

        /// <summary>
        /// 课程下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildCourseQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<Course>(q, "SortOrder,-Id");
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
        /// 分页获取课程列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<CourseDto>> GetPageAsync(PageParamater pageParam, CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildCourseQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Course>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<Course>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<CourseDto>>(page.Items);
            return PaginationList<CourseDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增课程
        /// </summary>
        public async Task<Course> AddAsync(CourseReqDto reqDto)
        {
            var entity = _mapper.Map<Course>(reqDto);
            // 若前端未传或为空，则由后端自动生成编码（只读展示）
            if (string.IsNullOrWhiteSpace(entity.Code))
            {
                entity.Code = UtilHelper.GenerateRandomCode("CRS", 18);
            }
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            await _context.Set<Course>().AddAsync(entity);
            await SaveAsync();

            return entity;
        }


        /// <summary>
        /// 更新课程（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, CourseReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Course>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("Learning.Course.NotFound", id));

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Course>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除课程（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Course, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<Course>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }
            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Course>(true);
            }
            return result;
        }
    }
}

