using Domain.Dtos.Notification;
using Domain.Entities.Notification;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Models;

namespace Contracts.Modules.Notification
{
    /// <summary>
    /// 系统通知模板接口
    /// </summary>
    public interface INotifyTemplateService
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        Task<IEnumerable<NotifyTemplateDto>> GetListAsync(NotifyTemplateParameter searchParam);

        /// <summary>
        /// 分页查询
        /// </summary>
        Task<PaginationList<NotifyTemplateDto>> GetPageAsync(PageParameter pageParam, NotifyTemplateParameter searchParam);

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

        /// <summary>
        /// 按 ID 取模板实体
        /// </summary>
        Task<NotifyTemplate?> GetEntityAsync(int id);

        /// <summary>
        /// 按模板类型与调用标识取模板（调用标识忽略大小写）
        /// </summary>
        Task<NotifyTemplate?> GetByCallIndexAsync(int type, string callIndex);
    }
}
