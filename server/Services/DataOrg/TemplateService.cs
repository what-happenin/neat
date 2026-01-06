using AutoMapper;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Infrastructure.Urls;
using Microsoft.AspNetCore.Http;
using Common.Exceptions;
using DBFactory.Database;
using Microsoft.EntityFrameworkCore;
using Model.Dtos.Common;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.DataOrg;
using Services.System;
using System.Linq.Expressions;
using Server.Common.Infrastructure.Localization.Abstractions;
using IServices.DataOrg;
using DBFactory.Extensions;

namespace Services.DataOrg
{
    public class TemplateService : BaseService, ITemplateService
    {
        /// <summary>
        /// 模板服务：提供模板的分页查询、列表、增删改等能力
        /// </summary>
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;
        private readonly IFileUrlProvider _fileUrlProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TemplateService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider, IFileUrlProvider fileUrlProvider, IHttpContextAccessor httpContextAccessor)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
            _fileUrlProvider = fileUrlProvider;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// 分页查询模板（支持分组、启用状态、关键字等筛选）
        /// </summary>
        public async Task<PaginationList<TemplateDto>> GetPageAsync(PageParameter pageParam, TemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            IQueryable<RefineTemplate> query = _context.Set<RefineTemplate>()
                .ApplyFilters(searchParam) // 使用扩展方法封装通用筛选
                .Include(x => x.Group)
                .Include(x => x.TemplateFile);

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,Id";
            query = query.OrderByBatch<RefineTemplate>(orderBy);

            var page = await PaginationList<RefineTemplate>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<TemplateDto>>(page.Items);
            
            // Populate URLs
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                foreach (var item in dtoItems)
                {
                    if (!string.IsNullOrEmpty(item.Path))
                    {
                        item.Url = _fileUrlProvider.ToPublicUrl(item.Path, httpContext);
                    }
                }
            }

            return PaginationList<TemplateDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 根据分组获取模板列表（默认仅返回启用项）
        /// </summary>
        public async Task<List<TemplateDto>> GetListByGroupAsync(long? groupId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var param = new TemplateParameter { GroupId = groupId, IsActive = true };
            var query = _context.Set<RefineTemplate>()
                .ApplyFilters(param)
                .Include(x => x.TemplateFile);

            var list = await query.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync();
            var dtoItems = _mapper.Map<List<TemplateDto>>(list);

            // Populate URLs
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                foreach (var item in dtoItems)
                {
                    if (!string.IsNullOrEmpty(item.Path))
                    {
                        item.Url = _fileUrlProvider.ToPublicUrl(item.Path, httpContext);
                    }
                }
            }

            return dtoItems;
        }

        /// <summary>
        /// 新增模板
        /// </summary>
        public async Task<RefineTemplate> AddAsync(TemplateReqDto reqDto)
        {
            var entity = _mapper.Map<RefineTemplate>(reqDto);
            return await base.AddAsync(entity);
        }

        /// <summary>
        /// 按ID更新模板
        /// </summary>
        public async Task<bool> UpdateAsync(long id, TemplateReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<RefineTemplate>().FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new ResponseException(_textProvider.Get("DataOrg.SmartRefine.Template.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await base.UpdateAsync(entity);
        }

        /// <summary>
        /// 根据条件软删除模板
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<RefineTemplate, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<RefineTemplate>().Where(funcWhere).ToListAsync();
            if (!list.Any()) return false;

            foreach (var item in list)
            {
                item.IsDeleted = true;
                item.DeletedTime = DateTime.Now;
            }
            return await SaveAsync();
        }
    }
}
