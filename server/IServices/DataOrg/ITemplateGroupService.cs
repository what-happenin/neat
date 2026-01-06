using Common.Enums;
using Common.Helpers;
using Model.Dtos.Common;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.DataOrg;
using System.Linq.Expressions;

namespace IServices.DataOrg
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
