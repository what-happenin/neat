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
using Model.ViewModels.Testing;
using Model.ViewModels.Common;
using System.Linq.Expressions;
using Server.Common.Infrastructure.Localization.Abstractions;
using Services.System;

namespace Services.Testing
{
    /// <summary>
    /// 题库服务实现
    /// 说明：
    /// - 支持按课程/启用状态/关键字查询；
    /// - 遵循 BaseService 的缓存与读写分离模式。
    /// </summary>
    public class QuestionBankService : BaseService, IQuestionBankService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public QuestionBankService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, IUserService userService, IDataPermissionGuard dataPermissionGuard, ITextProvider textProvider)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _userService = userService;
            _dataPermissionGuard = dataPermissionGuard;
            _textProvider = textProvider;
        }

        /// <summary>
        /// 统一构建题库查询（抽取公共筛选逻辑）
        /// </summary>
        private IQueryable<QuestionBank> BuildQuestionBankQuery(QuestionBankParameter? searchParam)
        {
            var ctx = _context ?? throw new InvalidOperationException("DbContext 尚未初始化，请先调用 CreateContext。");
            var q = ctx.Set<QuestionBank>().AsQueryable();

            if (searchParam == null)
            {
                return q;
            }

            if (searchParam.CourseId.HasValue)
            {
                q = q.Where(qb => qb.CourseId == searchParam.CourseId.Value);
            }
            if (searchParam.IsActive.HasValue)
            {
                q = q.Where(qb => qb.IsActive == searchParam.IsActive.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword!.Trim();
                q = q.Where(qb => (qb.Name != null && qb.Name.Contains(kw))
                                || (qb.Description != null && qb.Description.Contains(kw))
                                || (qb.Tags != null && qb.Tags.Contains(kw)));
            }
            return q;
        }

        /// <summary>
        /// 获取题库列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<QuestionBankDto>> GetListAsync(long? courseId = null, bool? isActive = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            var searchParam = new QuestionBankParameter
            {
                CourseId = courseId,
                IsActive = isActive,
                Keyword = keyword
            };

            var query = BuildQuestionBankQuery(searchParam);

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
            var query = BuildQuestionBankQuery(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-Id";
            query = LinqExtensions.OrderByBatch<QuestionBank>(query, orderBy);

            // 分页：实体分页 -> DTO 映射 -> 重建分页对象（保持元信息）
            var page = await PaginationList<QuestionBank>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<QuestionBankDto>>(page.Items);
            return PaginationList<QuestionBankDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 题库下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var q = BuildQuestionBankQuery(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch<QuestionBank>(q, "SortOrder,-Id");
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(qb => new OptionDto { Id = qb.Id, Name = qb.Name! })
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
        /// 新增题库
        /// </summary>
        public async Task<QuestionBank> AddAsync(QuestionBankReqDto reqDto)
        {
            var entity = _mapper.Map<QuestionBank>(reqDto);
            // 通过基类方法，统一设置 CreateId/CreatedBy 等审计与权限字段
            return await base.AddAsync(entity);
        }

        /// <summary>
        /// 按ID更新题库
        /// </summary>
        public async Task<bool> UpdateAsync(long id, QuestionBankReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<QuestionBank>().FirstOrDefaultAsync(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));

            _mapper.Map(reqDto, model);
            // 通过基类方法，统一做数据权限与审计处理
            return await base.UpdateAsync(model);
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
