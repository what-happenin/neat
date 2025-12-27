using AutoMapper;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Models;
using DBFactory.Database;
using DBFactory.Extensions;
using IServices;
using IServices.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Model.Models;
using Model.Models.Testing;
using Model.ViewModels;
using Model.ViewModels.Common;
using Model.ViewModels.Testing;
using Server.Common.Infrastructure.Localization.Abstractions;
using System.Linq.Expressions;

using Services.System;

namespace Services.Testing
{
    /// <summary>
    /// 题目服务实现
    /// </summary>
    public class QuestionService : BaseService, IQuestionService
    {
        private readonly IMapper _mapper;
        private readonly DataImporterFactory _importerFactory;
        private readonly ITextProvider _textProvider;
        private readonly ILogger<QuestionService> _logger;

        public QuestionService(
            IDbContextFactory contextFactory, 
            ICacheService cacheService, 
            IMapper mapper, 
            IUserService userService,
            DataImporterFactory importerFactory,
            ITextProvider textProvider,
            ILogger<QuestionService> logger)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _userService = userService;
            _importerFactory = importerFactory;
            _textProvider = textProvider;
            _logger = logger;
        }

        /// <summary>
        /// 统一构建题目查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<Question> BuildQuestionQuery(QuestionParameter? searchParam)
        {
            // 保障 _context 一定已由外层方法初始化（CreateContext）
            var ctx = _context ?? throw new InvalidOperationException(_textProvider.Get("Common.DbContextNotInitialized"));
            var q = ctx.Set<Question>().AsQueryable();
            q = q.WhereNotDeleted();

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
        /// 获取题目列表用于导出（不分页，带数量限制）
        /// 设计说明：
        /// 1. 复用 BuildQuestionQuery 方法，确保筛选逻辑与列表查询一致
        /// 2. 不使用分页参数，直接查询全部符合条件的数据
        /// 3. 添加 maxRows 参数防止数据量过大，默认限制 50000 条
        /// 4. 先 CountAsync 检查总数，避免查询大量数据后才报错
        /// </summary>
        /// <param name="searchParam">查询参数（与列表查询相同）</param>
        /// <param name="maxRows">最大导出行数，默认 50000 条</param>
        /// <returns>题目列表</returns>
        /// <exception cref="InvalidOperationException">数据量超过限制时抛出</exception>
        public async Task<List<QuestionDto>> GetAllForExportAsync(
            QuestionParameter searchParam,
            int maxRows = 50000)
        {
            // 初始化上下文（只读）
            _context = _contextFactory.CreateContext(WriteRoRead.Read);

            // 复用筛选逻辑
            var query = BuildQuestionQuery(searchParam);

            // 先检查数据量，避免查询大量数据后才报错
            var totalCount = await query.CountAsync();
            if (totalCount > maxRows)
            {
                throw new InvalidOperationException(
                    $"导出数据量过大（{totalCount} 条），超过最大限制（{maxRows} 条），请添加筛选条件"
                );
            }

            // 排序（与列表查询保持一致）
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy)
                ? searchParam.OrderBy
                : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<Question>(query, orderBy);

            // 查询全部数据（不分页）
            var questions = await query.ToListAsync();

            // 映射为 DTO
            return _mapper.Map<List<QuestionDto>>(questions);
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
        /// 批量新增题目（用于导入）
        /// </summary>
        public async Task<IEnumerable<Question>> AddBatchAsync(IEnumerable<QuestionReqDto> reqDtos)
        {
            var entities = _mapper.Map<IEnumerable<Question>>(reqDtos);
            // 使用 BaseService 的批量 AddAsync，自动设置 CreateId/CreatedBy 并带事务
            return await base.AddAsync(entities);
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
            if (list.Count == 0) return false;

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

        /// <summary>
        /// 导入题目
        /// </summary>
        public async Task<ImportResult<QuestionReqDto>> ImportAsync(Stream fileStream, string fileExtension)
        {
            var importer = _importerFactory.GetImporter(fileExtension);

            var importResult = await importer.ImportAsync<QuestionReqDto>(
                fileStream,
                QuestionImportConfig.GetColumns()
            );

            if (importResult.SuccessData.Count > 0)
            {
                try
                {
                    await this.AddBatchAsync(importResult.SuccessData);
                    // 清空数据，避免传输大量数据回前端（前端主要关注统计和错误）
                    importResult.SuccessData.Clear();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "批量保存题目失败");
                    var errorMessage = _textProvider.Get("Testing.Question.Import.BatchSaveFailed", ex.Message);
                    foreach (var dto in importResult.SuccessData)
                    {
                        importResult.Errors.Add(new ImportError(0, "保存", errorMessage));
                    }
                    importResult.FailureCount += importResult.SuccessCount;
                    importResult.SuccessCount = 0;
                    importResult.SuccessData.Clear();
                }
            }

            return importResult;
        }

        /// <summary>
        /// 生成导入模板
        /// </summary>
        public async Task<ExportResult> GenerateTemplateAsync(string format)
        {
            var importer = _importerFactory.GetImporter("." + format);

            var options = new TemplateOptions
            {
                ColumnMapping = QuestionImportConfig.GetColumns(),
                GetFieldDescription = QuestionImportConfig.GetFieldDescription,
                MinColumnWidth = 15,
                MaxColumnWidth = 60
            };

            return await importer.GenerateTemplateAsync(options);
        }
    }
}
