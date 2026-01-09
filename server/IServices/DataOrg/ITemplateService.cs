using Common.Enums;
using Common.Helpers;
using Model.Dtos.Common;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.DataOrg;
using System.Linq.Expressions;

namespace IServices.DataOrg
{
    public interface ITemplateService : IBaseService
    {
        /// <summary>
        /// 分页查询模板（支持分组、启用状态、关键字筛选）
        /// </summary>
        Task<PaginationList<TemplateDto>> GetPageAsync(PageParameter pageParam, TemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);
        
        /// <summary>
        /// 新增模板
        /// </summary>
        Task<RefineTemplate> AddAsync(TemplateReqDto reqDto);
        
        /// <summary>
        /// 按ID更新模板
        /// </summary>
        Task<bool> UpdateAsync(long id, TemplateReqDto reqDto);
        
        /// <summary>
        /// 根据条件删除模板（软删除）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<RefineTemplate, bool>> funcWhere);
        
        /// <summary>
        /// 根据分组获取模板列表（默认仅返回启用项）
        /// </summary>
        Task<List<TemplateDto>> GetListByGroupAsync(long? groupId);
        
    }
}
