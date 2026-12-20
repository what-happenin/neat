using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using Domain.Enums.Notification;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using Core.Models;

namespace Contracts.Modules.Notification
{
    /// <summary>
    /// 系统公告服务接口
    /// </summary>
    public interface IAnnouncementService
    {
        /// <summary>
        /// 获取公告列表（可筛选）
        /// </summary>
        Task<IEnumerable<AnnouncementDto>> GetListAsync(AnnouncementParameter searchParam);

        /// <summary>
        /// 分页获取公告列表（对象化查询参数）
        /// </summary>
        Task<PaginationList<AnnouncementDto>> GetPageAsync(PageParameter pageParam, AnnouncementParameter searchParam);

        /// <summary>
        /// 获取当前登录用户可见的跑马灯公告
        /// </summary>
        Task<IEnumerable<AnnouncementMarqueeDto>> GetMarqueeAsync(int top = 5);

        /// <summary>
        /// 新增公告
        /// </summary>
        Task<Announcement> AddAsync(AnnouncementReqDto reqDto);

        /// <summary>
        /// 按ID更新公告
        /// </summary>
        Task<bool> UpdateAsync(long id, AnnouncementReqDto reqDto);

        /// <summary>
        /// 局部更新公告
        /// </summary>
        Task<bool> PatchAsync(long id, JsonPatchDocument<AnnouncementReqDto> patchDoc);

        /// <summary>
        /// 根据条件删除公告
        /// </summary>
        Task<bool> DeleteAsync(Expression<Func<Announcement, bool>> funcWhere);

        /// <summary>
        /// 变更公告状态
        /// </summary>
        Task<bool> ChangeStatusAsync(long id, AnnouncementStatus status);

        /// <summary>
        /// 标记公告为已读
        /// </summary>
        Task<bool> MarkAsReadAsync(long id, int userId);

        /// <summary>
        /// 按 ID 取公告实体
        /// </summary>
        Task<Announcement?> GetEntityAsync(long id);
    }
}
