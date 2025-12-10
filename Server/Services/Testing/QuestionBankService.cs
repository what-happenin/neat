using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using IServices.Testing;
using Microsoft.EntityFrameworkCore;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Testing;
using System.Linq.Expressions;

namespace Services.Testing
{
    /// <summary>
    /// 题库服务实现
    /// 说明：
    /// - 支持按课程/启用状态/关键字查询；
    /// - 遵循 BaseService 的缓存与读写分离模式。
    /// </summary>
    public class QuestionBankService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper)
        : BaseService(contextFactory, cacheService), IQuestionBankService
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取题库列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<QuestionBankDto>> GetListAsync(long? courseId = null, bool? isActive = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var query = _context.Set<QuestionBank>().AsQueryable();

            if (courseId.HasValue)
            {
                query = query.Where(q => q.CourseId == courseId.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(q => q.IsActive == isActive.Value);
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(q => (q.Name != null && q.Name.Contains(kw))
                                      || (q.Description != null && q.Description.Contains(kw))
                                      || (q.Tags != null && q.Tags.Contains(kw)));
            }

            // 默认排序：SortOrder ASC, Id DESC
            query = LinqExtensions.OrderByBatch<QuestionBank>(query, "SortOrder,-Id");

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<QuestionBankDto>>(list);
        }

        /// <summary>
        /// 分页获取题库列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<QuestionBankDto>> GetPageAsync(PageParamater pageParam, QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<QuestionBank>().AsQueryable();

            // 过滤条件
            if (searchParam.CourseId.HasValue)
            {
                query = query.Where(q => q.CourseId == searchParam.CourseId.Value);
            }
            if (searchParam.IsActive.HasValue)
            {
                query = query.Where(q => q.IsActive == searchParam.IsActive.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                query = query.Where(q => (q.Name != null && q.Name.Contains(kw))
                                      || (q.Description != null && q.Description.Contains(kw))
                                      || (q.Tags != null && q.Tags.Contains(kw)));
            }

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<QuestionBank>(query, orderBy);

            // 分页：实体分页 -> DTO 映射 -> 重建分页对象（保持元信息）
            var page = await PaginationList<QuestionBank>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<QuestionBankDto>>(page.Items);
            return PaginationList<QuestionBankDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 按ID更新题库
        /// </summary>
        public async Task<bool> UpdateAsync(long id, QuestionBankReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<QuestionBank>().FirstOrDefaultAsync(q => q.Id == id)
                        ?? throw new ResponseException($"题库[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<QuestionBank>(true);
            }
            return result;
        }

        /// <summary>
        /// 根据条件删除题库（物理删除/硬删）
        /// 注意：本方法将直接从数据库中移除记录，不保留删除标记。
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<QuestionBank, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<QuestionBank>().Where(funcWhere).ToListAsync();
            if (!list.Any())
            {
                return false;
            }

            _context.Set<QuestionBank>().RemoveRange(list);
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<QuestionBank>(true);
            }
            return result;
        }
    }
}