using Core.Enums;
using Core.Helpers;
using Domain.Dtos.Common;
using Domain.Dtos.DataOrg.SmartRefine;
using Domain.Entities.DataOrg;
using System.Linq.Expressions;

namespace Contracts.DataOrg
{
    public interface ITemplateGroupService : IBaseService
    {
        Task<IEnumerable<TemplateGroupDto>> GetListAsync(bool? isActive = null, string? keyword = null, WriteRoRead writeAndRead = WriteRoRead.Read);
        Task<PaginationList<TemplateGroupDto>> GetPageAsync(PageParameter pageParam, TemplateGroupParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);
        Task<RefineTemplateGroup> AddAsync(TemplateGroupReqDto reqDto);
        Task<bool> UpdateAsync(long id, TemplateGroupReqDto reqDto);
        Task<bool> DeleteAsync(Expression<Func<RefineTemplateGroup, bool>> funcWhere);
    }
}
