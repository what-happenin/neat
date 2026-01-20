using Core.Enums;
using Core.Helpers;
using Domain.Entities.Notification;
using Domain.Dtos;
using Domain.Dtos.Notification;
using Domain.Dtos.Common;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;

namespace Contracts.Notification
{
    /// <summary>
    /// 站内信服务接口
    /// </summary>
    public interface IUserMessageService : IBaseService
    {
        /// <summary>
        /// 获取站内信列表（可筛选）
        /// </summary>
        Task<IEnumerable<UserMessageDto>> GetListAsync(UserMessageParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 分页获取站内信列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<UserMessageDto>> GetPageAsync(PageParameter pageParam, UserMessageParameter searchParam, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 新增站内信
        /// </summary>
        Task<UserMessage> AddAsync(UserMessageReqDto reqDto);

        /// <summary>
        /// 按ID更新站内信
        /// </summary>
        Task<bool> UpdateAsync(long id, UserMessageReqDto reqDto);

        /// <summary>
        /// 局部更新站内信
        /// </summary>
        Task<bool> PatchAsync(long id, JsonPatchDocument<UserMessageReqDto> patchDoc);

        /// <summary>
        /// 根据条件删除站内信（物理删除/软删除取决于实体定义）
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<UserMessage, bool>> funcWhere);

        /// <summary>
        /// 标记已读
        /// </summary>
        Task<bool> MarkAsReadAsync(long id);

        /// <summary>
        /// 批量标记已读
        /// </summary>
        Task<bool> MarkAsReadBatchAsync(List<long> ids);

        /// <summary>
        /// 获取我的未读消息数量
        /// </summary>
        Task<int> GetUnreadCountAsync(int userId);
    }
}
