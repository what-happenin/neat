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
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;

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
        private const string DefaultSortOrder = "SortOrder,-Id";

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
        public async Task<IEnumerable<QuestionBankDto>> GetListAsync(QuestionBankParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);

            // 使用扩展方法构建查询
            var query = _context.Set<QuestionBank>().ApplyFilters(searchParam);

            // 默认排序
            query = LinqExtensions.OrderByBatch<QuestionBank>(query, DefaultSortOrder);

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
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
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
            q = LinqExtensions.OrderByBatch<QuestionBank>(q, DefaultSortOrder);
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
            // 注意：此处手动创建上下文，不调用 base.UpdateAsync。
            // 原因：我们需要先查询实体进行存在性校验（以及之前的权限校验）。
            // 如果查询后调用 base.UpdateAsync，基类会重新 CreateContext(Write) 覆盖当前 _context，
            // 导致上下文切换风险（虽然 EF Core 支持 Attach，但保持同一上下文处理“查询-修改-保存”链路更稳健且高效）。
            _context = _contextFactory.CreateContext(WriteRoRead.Write);

            var model = await _context.Set<QuestionBank>().FirstOrDefaultAsync(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));

            _mapper.Map(reqDto, model);
            
            var result = await SaveAsync();
            if (result)
            {
                await RemoveCacheAsync<QuestionBank>(true);
            }
            return result;
        }

        /// <summary>
        /// 局部更新题库
        /// </summary>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<QuestionBankReqDto> patchDoc)
        {
            // 同样使用“查询-修改-保存”模式，避免上下文切换
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var model = await _context.Set<QuestionBank>().FirstOrDefaultAsync(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("Testing.QuestionBank.NotFound", id));

            var dtoToPatch = _mapper.Map<QuestionBankReqDto>(model);
            
            patchDoc.ApplyTo(dtoToPatch);

            // 验证 DTO
            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                 var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                 throw new ResponseException(errors);
            }

            _mapper.Map(dtoToPatch, model);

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
