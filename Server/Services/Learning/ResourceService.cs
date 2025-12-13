using AutoMapper;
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
            // 关键字：名称/内容
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(r => (r.Name.Contains(kw))
                               || (r.Content!.Contains(kw)));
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

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<Resource>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<ResourceDto>>(page.Items);
            return PaginationList<ResourceDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 更新资源（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, ResourceReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Resource>().FirstOrDefaultAsync(r => r.Id == id)
                        ?? throw new ResponseException($"资源[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Resource>(true);
            }
            return result;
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
