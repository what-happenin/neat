using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using IServices.Learning;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using Model.Models.Learning.Enums;
using Model.ViewModels;
using Model.ViewModels.Learning;
using System.Linq.Expressions;

namespace Services.Learning
{
    /// <summary>
    /// 课程服务实现
    /// 说明：提供课程的查询/更新/删除等能力；默认采用软删除策略。
    /// </summary>
    public class CourseService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), ICourseService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取课程列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<CourseDto>> GetListAsync(long? categoryId = null, bool? isActive = null, CourseStatus? status = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var query = _context.Set<Course>().AsQueryable();

            // 默认排除软删除
            query = query.Where(c => !c.IsDeleted);

            if (categoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }
            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(c => (c.Name != null && c.Name.Contains(kw))
                                       || (c.Code != null && c.Code.Contains(kw))
                                       || (c.Description != null && c.Description.Contains(kw))
                                       || (c.Summary != null && c.Summary.Contains(kw)));
            }

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(list);
        }

         /// <summary>
        /// 分页获取课程列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<CourseDto>> GetPageAsync(PageParamater pageParam, CourseParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<Course>().AsQueryable();

            // 过滤条件（默认排除软删除）
            query = query.Where(c => !c.IsDeleted);

            if (searchParam.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == searchParam.CategoryId.Value);
            }
            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == searchParam.IsActive.Value);
            }
            if (searchParam.Status.HasValue)
            {
                query = query.Where(c => c.Status == searchParam.Status.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                query = query.Where(c => (c.Name != null && c.Name.Contains(kw))
                                       || (c.Code != null && c.Code.Contains(kw))
                                       || (c.Description != null && c.Description.Contains(kw))
                                       || (c.Summary != null && c.Summary.Contains(kw)));
            }

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Course>(query, orderBy);

            // 分页（实体分页 -> DTO 映射 -> 重建分页对象，保持元信息）
            var page = await PaginationList<Course>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<CourseDto>>(page.Items);
            return PaginationList<CourseDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 更新课程（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, CourseReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<Course>().FirstOrDefaultAsync(c => c.Id == id)
                        ?? throw new ResponseException($"课程[{id}]不存在或已删除");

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
            if (!list.Any())
            {
                return false;
            }

            foreach (var item in list)
            {
                item.IsDeleted = true;
                item.DeletedTime = DateTime.Now;
            }

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Course>(true);
            }
            return result;
        }
    }
}

