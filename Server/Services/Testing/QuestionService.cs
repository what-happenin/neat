using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using DBFactory.Database;
using IServices;
using IServices.Testing;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using System.Linq.Expressions;

namespace Services.Testing
{
    /// <summary>
    /// 题目服务实现
    /// </summary>
    public class QuestionService : BaseService, IQuestionService
    {
        private readonly IMapper _mapper;

        public QuestionService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, IUserService userService)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _userService = userService;
        }

        /// <summary>
        /// 统一构建题目查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<Question> BuildQuestionQuery(QuestionParameter? searchParam)
        {
            // 保障 _context 一定已由外层方法初始化（CreateContext）
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<Question>().AsQueryable();

            if (searchParam == null)
                return q;

            if (searchParam.QuestionBankId.HasValue && searchParam.QuestionBankId > 0)
                q = q.Where(x => x.QuestionBankId == searchParam.QuestionBankId.Value);

            if (searchParam.CategoryId.HasValue && searchParam.CategoryId > 0)
                q = q.Where(x => x.CategoryId == searchParam.CategoryId.Value);

            // 兼容历史：如仍传 CourseId 则附加筛选（非必须）
            if (searchParam.CourseId.HasValue)
                q = q.Where(x => x.CourseId == searchParam.CourseId.Value);

            if (searchParam.Type.HasValue)
                q = q.Where(x => x.Type == searchParam.Type.Value);

            if (searchParam.Difficulty.HasValue)
                q = q.Where(x => x.Difficulty == searchParam.Difficulty.Value);

            if (searchParam.IsActive.HasValue)
                q = q.Where(x => x.IsActive == searchParam.IsActive.Value);

            if (searchParam.IsVisible.HasValue)
                q = q.Where(x => x.IsVisible == searchParam.IsVisible.Value);

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(x => (x.Title != null && x.Title.Contains(kw))
                              || (x.Content != null && x.Content.Contains(kw))
                              || (x.Tags != null && x.Tags.Contains(kw)));
            }

            return q;
        }

        /// <summary>
        /// 题目下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(QuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildQuestionQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<Question>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(x => new OptionDto
                              {
                                  Id = x.Id,
                                  Name = !string.IsNullOrWhiteSpace(x.Title)
                                            ? x.Title!
                                            : (x.Content.Length > 30 ? x.Content.Substring(0, 30) + "…" : x.Content)
                              })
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
        /// 分页获取题目列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<QuestionDto>> GetPageAsync(PageParamater pageParam, QuestionParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = BuildQuestionQuery(searchParam);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Question>(query, orderBy);

            var page = await PaginationList<Question>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<QuestionDto>>(page.Items);
            return PaginationList<QuestionDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 新增题目
        /// </summary>
        public async Task<Question> AddAsync(QuestionReqDto reqDto)
        {
            var entity = _mapper.Map<Question>(reqDto);
            // 使用 BaseService 的 AddAsync，自动设置 CreateId/CreatedBy
            return await base.AddAsync(entity);
        }

        /// <summary>
        /// 更新题目（按ID）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, QuestionReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var model = await _context.Set<Question>().FirstOrDefaultAsync(x => x.Id == id)
                        ?? throw new ResponseException($"题目[{id}]不存在或已删除");

            _mapper.Map(reqDto, model);
            // 改为调用基类，统一做数据权限和审计处理
            return await base.UpdateAsync(model);
        }

        /// <summary>
        /// 根据条件删除题目
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<Question, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<Question>().Where(funcWhere).ToListAsync();
            if (!list.Any()) return false;

            _context.Set<Question>().RemoveRange(list);

            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<Question>(true);
            }
            return result;
        }

        /// <summary>
        /// 简单存在性判断：同题库与分类下，题干（规范化后）与答案一致视为重复。
        /// </summary>
        public async Task<bool> ExistsAsync(long questionBankId, long categoryId, string stem, string? answer)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var normStem = (stem ?? string.Empty).Trim();
            var normAnswer = (answer ?? string.Empty).Trim();
            return await _context.Set<Question>()
                .AsNoTracking()
                .AnyAsync(q => q.QuestionBankId == questionBankId
                            && q.CategoryId == categoryId
                            && (q.Content ?? "").Trim() == normStem
                            && ((q.Answer ?? "").Trim() == normAnswer));
        }
    }
}
