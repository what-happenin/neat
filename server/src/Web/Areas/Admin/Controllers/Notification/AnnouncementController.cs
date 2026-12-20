using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Contracts.Modules.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Exceptions;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using Domain.Enums.Notification;
using Core.Infrastructure.Serialization;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.Notification
{
    /// <summary>
    /// 系统公告管理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/notification/announcements")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class AnnouncementController(IAnnouncementService announcementService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IAnnouncementService _announcementService = announcementService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 根据ID获取数据
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.Announcement.View)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var entity = await _announcementService.GetEntityAsync(id)
                     ?? throw new ResponseException(_textProvider.Get("Notification.Announcement.NotFound", id));
            var result = _mapper.Map<AnnouncementDto>(entity);
            return Ok(result);
        }

        /// <summary>
        /// 获取指定数量列表
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.Notification.Announcement.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] AnnouncementParameter searchParam)
        {
            // Limit override
            searchParam.Limit = top;

            var list = await _announcementService.GetListAsync(searchParam);
            return Ok(list);
        }

        /// <summary>
        /// 获取公告列表（分页 + 对象化查询参数）
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.Notification.Announcement.View)]
        public async Task<IActionResult> GetList([FromQuery] AnnouncementParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 参数校验（排序字段）
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<AnnouncementDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var page = await _announcementService.GetPageAsync(pageParam, searchParam);

            // x-pagination 响应头
            var paginationMetadata = new
            {
                totalCount = page.TotalCount,
                pageSize = page.PageSize,
                pageIndex = page.PageIndex,
                totalPages = page.TotalPages
            };
            Response.Headers.Append("x-pagination", paginationMetadata.SerializeJson());

            return Ok(page.Items);
        }

        /// <summary>
        /// 获取当前登录用户可见的公告跑马灯数据
        /// </summary>
        [HttpGet("marquee")]
        [Authorize]
        public async Task<IActionResult> GetMarquee([FromQuery] int top = 5)
        {
            var list = await _announcementService.GetMarqueeAsync(top);
            return Ok(list);
        }

        /// <summary>
        /// 发布公告
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Notification.Announcement.Add)]
        public async Task<IActionResult> Add([FromBody] AnnouncementReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _announcementService.AddAsync(reqDto);
            var result = _mapper.Map<AnnouncementDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改公告
        /// </summary>
        [HttpPut("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.Announcement.Edit)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] AnnouncementReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _announcementService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新公告
        /// </summary>
        [HttpPatch("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.Announcement.Edit)]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<AnnouncementReqDto> patchDocument)
        {
            await _announcementService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除公告
        /// </summary>
        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.Announcement.Delete)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _announcementService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除公告
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.Notification.Announcement.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] List<long> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }
            await _announcementService.DeleteAsync(q => ids.Contains(q.Id));
            return NoContent();
        }

        /// <summary>
        /// 变更公告状态（发布/撤回；发布时自动向范围内用户推送站内信与 SSE 新消息）
        /// </summary>
        [HttpPut("{id:long}/status")]
        [PermissionAuthorize(Permissions.Notification.Announcement.Edit)]
        public async Task<IActionResult> ChangeStatus([FromRoute] long id, [FromQuery] AnnouncementStatus status)
        {
            await _announcementService.ChangeStatusAsync(id, status);
            return NoContent();
        }

        #region 用户公告操作接口

        /// <summary>
        /// 标记公告为已读
        /// </summary>
        [HttpPut("{id:long}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead([FromRoute] long id)
        {
            var userId = GetCurrentUserId();
            await _announcementService.MarkAsReadAsync(id, userId);
            return NoContent();
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(global::System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                return userId;
            }
            return 0;
        }

        #endregion
    }
}
