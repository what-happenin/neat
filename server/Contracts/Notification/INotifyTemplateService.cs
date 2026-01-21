using Domain.Dtos.Notification;
using Domain.Entities.Notification;
using Core.Helpers;
using Core.Enums;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;

namespace Contracts.Notification
{
    /// <summary>
    /// 系统通知模板接口
    /// </summary>
    public interface INotifyTemplateService : IBaseService
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        Task<IEnumerable<NotifyTemplateDto>> GetListAsync(NotifyTemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页查询
        /// </summary>
        Task<PaginationList<NotifyTemplateDto>> GetPageAsync(PageParameter pageParam, NotifyTemplateParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增
        /// </summary>
        Task<NotifyTemplate> AddAsync(NotifyTemplateReqDto reqDto);

        /// <summary>
        /// 更新
        /// </summary>
        Task<bool> UpdateAsync(int id, NotifyTemplateReqDto reqDto);

        /// <summary>
        /// 局部更新
        /// </summary>
        Task<bool> PatchAsync(int id, JsonPatchDocument<NotifyTemplateReqDto> patchDoc);

        /// <summary>
        /// 删除
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<NotifyTemplate, bool>> funcWhere);
    }
}
