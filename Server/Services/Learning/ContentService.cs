using AutoMapper;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using IServices.Learning;
using Microsoft.EntityFrameworkCore;
using Model.Models.Learning;
using Model.ViewModels;
using Model.ViewModels.Learning;
using System.Linq.Expressions;
using Model.ViewModels.Common;
using System.Linq;

using Services.System;

namespace Services.Learning
{
    /// <summary>
    /// 章节内容服务实现
    /// 说明：提供章节内容的查询/更新/删除等能力；默认采用软删除策略。
    /// </summary>
    public class ContentService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IContentService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建内容查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<Content> BuildContentQuery(ContentParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<Content>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            // 课程筛选（优先使用内容冗余的 CourseId；兼容历史数据用章节关联回溯）
            if (searchParam.CourseId.HasValue && searchParam.CourseId > 0)
            {
                var courseId = searchParam.CourseId.Value;
                q = q.Where(c => c.CourseId == courseId || ctx.Set<Chapter>().Any(ch => ch.Id == c.ChapterId && ch.CourseId == courseId));
            }

            // 所属章节筛选（支持包含子孙）
            if (searchParam.ChapterId.HasValue && searchParam.ChapterId > 0)
            {
                var chapterId = searchParam.ChapterId.Value;
                if (searchParam.IncludeChildren)
                {
                    // 基于 Chapter.Path 过滤该节点及其子孙
                    var ids = ctx.Set<Chapter>()
                                 .Where(ch => ch.Path.Contains("," + chapterId + ","))
                                 .Select(ch => ch.Id);
                    q = q.Where(c => ids.Contains(c.ChapterId));
                }
                else
                {
                    q = q.Where(c => c.ChapterId == chapterId);
                }
            }

            // 内容类型筛选
            if (searchParam.ContentType.HasValue)
            {
                q = q.Where(c => c.ContentType == searchParam.ContentType.Value);
            }

            // 难度级别筛选
            if (searchParam.DifficultyLevel.HasValue)
            {
                q = q.Where(c => c.DifficultyLevel == searchParam.DifficultyLevel.Value);
            }

            // 启用状态筛选
            if (searchParam.IsActive.HasValue)
            {
                var active = searchParam.IsActive.Value;
                q = q.Where(c => c.IsActive == active);
            }

            // 是否可选筛选
            if (searchParam.IsOptional.HasValue)
            {
                var optional = searchParam.IsOptional.Value;
                q = q.Where(c => c.IsOptional == optional);
            }

            // 关键字：标题/描述
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(c => (c.Title != null && c.Title.Contains(kw))
                               || (c.Description != null && c.Description.Contains(kw)));
            }

            return q;
        }

        /// <summary>
        /// 内容下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(ContentParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildContentQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<Content>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(c => new OptionDto { Id = c.Id, Name = c.Title! })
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
        /// 分页获取内容列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<ContentDto>> GetPageAsync(PageParamater pageParam, ContentParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildContentQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Content>(query, orderBy);

            // 加载导航属性（章节信息）
            query = query.Include(c => c.Chapter);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<Content>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<ContentDto>>(page.Items);

            return PaginationList<ContentDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增内容
        /// </summary>
        public async Task<Content> AddAsync(ContentReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var entity = _mapper.Map<Content>(reqDto);
            // 冗余同步 CourseId（依据章节）
            var ch = await _context.Set<Chapter>().FirstOrDefaultAsync(x => x.Id == entity.ChapterId);
            entity.CourseId = ch?.CourseId;

            await _context.Set<Content>().AddAsync(entity);
            await SaveAsync();

            // 清缓存
            await RemoveCacheAsync<Content>(true);
            return entity;
        }

        /// <summary>
        /// 更新内容（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, ContentReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Content>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"内容[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            // 冗余同步 CourseId（依据章节）
            var ch = await _context.Set<Chapter>().FirstOrDefaultAsync(x => x.Id == model.ChapterId);
            model.CourseId = ch?.CourseId;

            var result = await SaveAsync();

            if (result)
            {
                await RemoveCacheAsync<Content>(true);
            }
            return result;
        }

        /// <summary>
        /// 获取内容所属章节名称
        /// </summary>
        public async Task<string?> GetChapterNameAsync(long contentId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var chapterName = await _context.Set<Content>()
                                            .Where(c => c.Id == contentId)
                                            .Include(c => c.Chapter)
                                            .Select(c => c.Chapter != null ? c.Chapter.Name : null)
                                            .FirstOrDefaultAsync();
            return chapterName;
        }

        /// <summary>
        /// 根据条件删除内容
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Content, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<Content>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }

            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Content>(true);
            }
            return result;
        }
    }
}
