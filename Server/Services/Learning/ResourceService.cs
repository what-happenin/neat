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
using Model.Models;

using Services.System;

namespace Services.Learning
{
    /// <summary>
    /// 课程资源服务实现
    /// 说明：提供课程资源的查询/更新/删除等能力；默认采用软删除策略。
    /// </summary>
    public class ResourceService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IResourceService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 统一构建资源查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<Resource> BuildResourceQuery(ResourceParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<Resource>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            // 资源类型筛选
            if (searchParam.ResourceType.HasValue)
            {
                q = q.Where(r => r.ResourceType == searchParam.ResourceType.Value);
            }
            // 启用状态筛选
            if (searchParam.IsActive.HasValue)
            {
                var active = searchParam.IsActive.Value;
                q = q.Where(r => r.IsActive == active);
            }
            // 指定课程筛选（通过关系表 CourseResourceMap）
            if (searchParam.CourseId.HasValue)
            {
                var cid = searchParam.CourseId.Value;
                q = q.Where(r => ctx.Set<CourseResourceMap>().Any(m => m.ResourceId == r.Id && m.CourseId == cid));
            }
            // 关键字：名称/内容
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(r => (r.Name != null && r.Name.Contains(kw))
                               || (r.Content != null && r.Content.Contains(kw)));
            }

            return q;
        }
            

        /// <summary>
        /// 资源下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(ResourceParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildResourceQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<Resource>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(r => new OptionDto { Id = r.Id, Name = r.Name! })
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
        /// 分页获取资源列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<ResourceDto>> GetPageAsync(PageParamater pageParam, ResourceParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildResourceQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Resource>(query, orderBy);

            // 直接使用导航属性进行联结加载（无需数据库外键约束）
            query = query.Include(r => r.CourseRelations).ThenInclude(m => m.Course);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<Resource>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<ResourceDto>>(page.Items);

            return PaginationList<ResourceDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增资源（支持同时维护课程关联）
        /// </summary>
        public async Task<Resource> AddAsync(ResourceReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var entity = _mapper.Map<Resource>(reqDto);
            await _context.Set<Resource>().AddAsync(entity);
            await SaveAsync();

            // 维护多对多关联
            await UpsertCourseMappingsAsync(entity.Id, reqDto.CourseIds);

            // 清缓存
            await RemoveCacheAsync<Resource>(true);
            return entity;
        }

        /// <summary>
        /// 更新资源（按ID）并维护课程关联
        /// </summary>
        public async Task<bool> UpdateAsync(long id, ResourceReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Resource>().FirstOrDefaultAsync(r => r.Id == id)
                        ?? throw new ResponseException($"资源[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();

            // 同步多对多关联：仅当前端显式传入 CourseIds 时才更新，避免 Patch 非关联字段导致清空关联
            if (reqDto.CourseIds != null)
            {
                await UpsertCourseMappingsAsync(id, reqDto.CourseIds);
            }

            if (result)
            {
                await RemoveCacheAsync<Resource>(true);
            }
            return result;
        }

        /// <summary>
        /// 返回资源关联的课程ID集合
        /// </summary>
        public async Task<List<long>> GetCourseIdsAsync(long resourceId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var ids = await _context.Set<CourseResourceMap>()
                                    .Where(m => m.ResourceId == resourceId)
                                    .Select(m => m.CourseId)
                                    .ToListAsync();
            return ids;
        }

        /// <summary>
        /// 同步资源与课程的多对多映射
        /// </summary>
        private async Task UpsertCourseMappingsAsync(long resourceId, List<long>? courseIds)
        {
            _context ??= _contextFactory.CreateContext(WriteRoRead.Write);
            var set = _context.Set<CourseResourceMap>();

            var existing = await set.Where(x => x.ResourceId == resourceId).ToListAsync();
            var incoming = (courseIds ?? new List<long>()).Distinct().ToList();

            // 需要删除的
            var toRemove = existing.Where(x => !incoming.Contains(x.CourseId)).ToList();
            if (toRemove.Count > 0)
            {
                set.RemoveRange(toRemove);
            }

            // 需要新增的
            var existIds = existing.Select(x => x.CourseId).ToHashSet();
            var toAdd = incoming.Where(id => !existIds.Contains(id))
                                .Select(id => new CourseResourceMap { CourseId = id, ResourceId = resourceId })
                                .ToList();
            if (toAdd.Count > 0)
            {
                await set.AddRangeAsync(toAdd);
            }

            if (toRemove.Count > 0 || toAdd.Count > 0)
            {
                await SaveAsync();
            }
        }

        /// <summary>
        /// 根据条件删除资源（软删）
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Resource, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<Resource>().Where(funcWhere).ToListAsync();
            if (list.Count == 0)
            {
                return false;
            }

            _context.RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Resource>(true);
            }
            return result;
        }
    }
}
