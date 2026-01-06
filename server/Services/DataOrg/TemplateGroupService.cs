using AutoMapper;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Infrastructure.Cache;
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

namespace Services.DataOrg
{
    public class TemplateGroupService : BaseService, ITemplateGroupService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;

        public TemplateGroupService(IDbContextFactory contextFactory, ICacheService cacheService, IMapper mapper, ITextProvider textProvider)
            : base(contextFactory, cacheService)
        {
            _mapper = mapper;
            _textProvider = textProvider;
        }

        public async Task<IEnumerable<TemplateGroupDto>> GetListAsync(bool? isActive = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<RefineTemplateGroup>().Where(x => !x.IsDeleted).AsQueryable();

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.Name.Contains(kw) || x.Description != null && x.Description.Contains(kw));
            }

            query = query.OrderByBatch("SortOrder,Id");
            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<TemplateGroupDto>>(list);
        }

        public async Task<PaginationList<TemplateGroupDto>> GetPageAsync(PageParameter pageParam, TemplateGroupParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);
            var query = _context.Set<RefineTemplateGroup>().Where(x => !x.IsDeleted).AsQueryable();

            if (searchParam.IsActive.HasValue)
                query = query.Where(x => x.IsActive == searchParam.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => x.Name.Contains(kw) || x.Description != null && x.Description.Contains(kw));
            }

            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,Id";
            query = query.OrderByBatch(orderBy);

            var page = await PaginationList<RefineTemplateGroup>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<TemplateGroupDto>>(page.Items);
            return PaginationList<TemplateGroupDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        public async Task<RefineTemplateGroup> AddAsync(TemplateGroupReqDto reqDto)
        {
            var entity = _mapper.Map<RefineTemplateGroup>(reqDto);
            return await base.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(long id, TemplateGroupReqDto reqDto)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<RefineTemplateGroup>().FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new ResponseException(_textProvider.Get("DataOrg.SmartRefine.TemplateGroup.NotFound", id));

            _mapper.Map(reqDto, entity);
            return await base.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(Expression<Func<RefineTemplateGroup, bool>> funcWhere)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var list = await _context.Set<RefineTemplateGroup>().Where(funcWhere).ToListAsync();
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
