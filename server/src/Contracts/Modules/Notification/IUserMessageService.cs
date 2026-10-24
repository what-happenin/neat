using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Models;

namespace Contracts.Modules.Notification
{
    /// <summary>
    /// 站内信服务接口
    /// </summary>
    public interface IUserMessageService
    {
        /// <summary>
        /// 获取站内信列表（可筛选）
        /// </summary>
        Task<IEnumerable<UserMessageDto>> GetListAsync(UserMessageParameter searchParam);

        /// <summary>
        /// 分页获取站内信列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<UserMessageDto>> GetPageAsync(PageParameter pageParam, UserMessageParameter searchParam);

        /// <summary>
        /// 新增站内信（支持多接收人；<paramref name="senderId"/> 为空时按系统通知 0 处理）
        /// </summary>
        Task<UserMessage> AddAsync(UserMessageReqDto reqDto, int? senderId = null);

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
        /// 一键将指定用户的全部未读消息置为已读
        /// </summary>
        Task<bool> MarkAllAsReadAsync(int userId);

        /// <summary>
        /// 获取我的未读消息数量
        /// </summary>
        Task<int> GetUnreadCountAsync(int userId);

        /// <summary>
        /// 清理历史站内信：已读 + 普通优先级 + 早于截止时间 + 无业务关联（BizId 为空），分批物理删除避免长事务锁表
        /// </summary>
        Task<int> CleanupExpiredAsync(DateTime cutoff, int batchSize = 5000);

        /// <summary>
        /// 按 ID 取站内信实体
        /// </summary>
        Task<UserMessage?> GetEntityAsync(long id);
    }
}
