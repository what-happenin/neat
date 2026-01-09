using AutoMapper;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using DBFactory.Database;
using IServices;
using IServices.Testing;
using Microsoft.EntityFrameworkCore;
using Model.Entities.Testing;
using Model.Dtos;
using Model.Dtos.Testing;
using Model.Dtos.Common;
using System.Linq.Expressions;
using Server.Common.Infrastructure.Localization.Abstractions;
using Services.System;

using DBFactory.Extensions;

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

            // 使用扩展方法构建查询 (moved logic to Extensions/QuestionBankExtensions.cs)
            var query = _context.Set<QuestionBank>().ApplyFilters(searchParam);

            // 默认排序：SortOrder ASC, Id DESC
            query = LinqExtensions.OrderByBatch<QuestionBank>(query, "SortOrder,-Id");

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<QuestionBankDto>>(list);
        }

        /// <summary>
        /// 分页获取题库列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<QuestionBankDto>> GetPageAsync(PageParameter pageParam, QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<QuestionBank>().ApplyFilters(searchParam);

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
            var q = _context.Set<QuestionBank>().ApplyFilters(searchParam);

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
            // 可以调用基类 AddAsync：
            // 1. 初始化 DbContext (Write)
            // 2. 自动清除相关缓存
            return await base.AddAsync(entity);
        }

        /// <summary>
        /// 按ID更新题库
        /// </summary>
        public async Task<bool> UpdateAsync(long id, QuestionBankReqDto reqDto)
        {
            // 注意：这里创建了 Context，base.UpdateAsync 会复用它
            // 读写分离设计说明：在同一 Service 方法内复用 Context 是安全的，但跨 Service 调用需注意事务一致性。
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<QuestionBank>().FirstOrDefaultAsync(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));

            _mapper.Map(reqDto, model);
            // 可以调用基类 UpdateAsync：
            // 1. 数据权限检查 (GuardOwnershipBeforeWrite)
            // 2. 提交事务 (SaveAsync)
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

