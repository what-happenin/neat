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
using Core.Infrastructure.Serialization;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.Notification
{
    /// <summary>
    /// 站内信管理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/notification/user-messages")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class UserMessageController(IUserMessageService userMessageService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IUserMessageService _userMessageService = userMessageService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        #region 基础接口

        /// <summary>
        /// 根据ID获取单个站内信
        /// </summary>
        [HttpGet("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.View)]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var entity = await _userMessageService.GetEntityAsync(id)
                     ?? throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));
            var result = _mapper.Map<UserMessageDto>(entity);
            return Ok(result);
        }

        /// <summary>
        /// 获取指定数量列表
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] UserMessageParameter searchParam)
        {
            // Limit override
            searchParam.Limit = top;

            var list = await _userMessageService.GetListAsync(searchParam);
            return Ok(list);
        }

        /// <summary>
        /// 获取站内信列表（分页 + 对象化查询参数）
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.Notification.UserMessage.View)]
        public async Task<IActionResult> GetList([FromQuery] UserMessageParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            // 参数校验（排序字段）
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<UserMessageDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var page = await _userMessageService.GetPageAsync(pageParam, searchParam);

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
        /// 发送站内信
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Send)]
        public async Task<IActionResult> Add([FromBody] UserMessageReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var newEntity = await _userMessageService.AddAsync(reqDto, GetCurrentUserId());
            var result = _mapper.Map<UserMessageDto>(newEntity);
            return Ok(result);
        }

        /// <summary>
        /// 修改站内信
        /// </summary>
        [HttpPut("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Edit)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UserMessageReqDto reqDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _userMessageService.UpdateAsync(id, reqDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新字段（JSON Patch）
        /// </summary>
        [HttpPatch("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Edit)]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] JsonPatchDocument<UserMessageReqDto> patchDocument)
        {
            await _userMessageService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除站内信（支持单个）
        /// </summary>
        [HttpDelete("{id:long}")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Delete)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            await _userMessageService.DeleteAsync(q => q.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除站内信
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] List<long> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }
            await _userMessageService.DeleteAsync(q => ids.Contains(q.Id));
            return NoContent();
        }

        /// <summary>
        /// 标记已读
        /// </summary>
        [HttpPut("{id:long}/read")]
        [PermissionAuthorize(Permissions.Notification.UserMessage.Edit)]
        public async Task<IActionResult> MarkAsRead([FromRoute] long id)
        {
            await _userMessageService.MarkAsReadAsync(id);
            return NoContent();
        }

        #endregion

        #region 用户消息中心接口

        /// <summary>
        /// 获取我的消息列表
        /// </summary>
        [HttpGet("mine")]
        [Authorize]
        public async Task<IActionResult> GetMyMessages([FromQuery] UserMessageParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var userId = GetCurrentUserId();
            searchParam.UserId = userId;

            var page = await _userMessageService.GetPageAsync(pageParam, searchParam);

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
        /// 获取我的未读消息数量
        /// </summary>
        [HttpGet("mine/unread-count")]
        [Authorize]
        public async Task<IActionResult> GetMyUnreadCount()
        {
            var userId = GetCurrentUserId();
            var count = await _userMessageService.GetUnreadCountAsync(userId);
            return Ok(count);
        }

        /// <summary>
        /// 标记消息已读
        /// </summary>
        [HttpPut("mine/{id:long}/read")]
        [Authorize]
        public async Task<IActionResult> MarkMyMessageAsRead([FromRoute] long id)
        {
            var userId = GetCurrentUserId();

            // 安全检查：只能标记自己的消息
            var entity = await _userMessageService.GetEntityAsync(id);
            if (entity == null)
            {
                throw new ResponseException(_textProvider.Get("Notification.UserMessage.NotFound", id));
            }

            if (entity.UserId != userId)
            {
                return Forbid();
            }

            await _userMessageService.MarkAsReadAsync(id);
            return NoContent();
        }

        /// <summary>
        /// 批量标记消息已读
        /// </summary>
        [HttpPut("mine/batch/read")]
        [Authorize]
        public async Task<IActionResult> MarkMyMessagesAsReadBatch([FromBody] List<long> ids)
        {
            // 简单实现，未校验所有权
            // 建议后续在 Service 层增加 UserId 校验
            await _userMessageService.MarkAsReadBatchAsync(ids);
            return NoContent();
        }

        /// <summary>
        /// 一键全部已读（我的消息）
        /// </summary>
        [HttpPut("mine/read-all")]
        [Authorize]
        public async Task<IActionResult> MarkMyMessagesReadAll()
        {
            var userId = GetCurrentUserId();
            await _userMessageService.MarkAllAsReadAsync(userId);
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
