using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts.Modules.Notification;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.Notification
{
    /// <summary>
    /// 消息模板
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/notification/templates")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class NotifyTemplateController(INotifyTemplateService notifyTemplateService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        #region 查询接口

        /// <summary>
        /// 获取分页列表
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.View)]
        public async Task<IActionResult> GetList([FromQuery] NotifyTemplateParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<NotifyTemplateDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }

            var list = await _notifyTemplateService.GetPageAsync(pageParam, searchParam);

            var paginationMetadata = new
            {
                totalCount = list.TotalCount,
                pageSize = list.PageSize,
                pageIndex = list.PageIndex,
                totalPages = list.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            return Ok(list.Items);
        }

        /// <summary>
        /// 根据ID获取数据
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.View)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplate>(x => x.Id == id);
            if (model == null)
            {
                throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));
            }
            var result = _mapper.Map<NotifyTemplateDto>(model);
            return Ok(result);
        }

        /// <summary>
        /// 根据别名获取数据
        /// </summary>
        [HttpGet("{type}/{callIndex}")]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.View)]
        public async Task<IActionResult> GetCallIndex([FromRoute] int type, [FromRoute] string callIndex)
        {
            var model = await _notifyTemplateService.QueryAsync<NotifyTemplate>(
                x => x.Type == (byte)type
                && x.CallIndex != null
                && x.CallIndex == callIndex);

            if (model == null)
            {
                throw new ResponseException(_textProvider.Get("Common.DataNotFound", callIndex));
            }
            var result = _mapper.Map<NotifyTemplateDto>(model);
            return Ok(result);
        }

        #endregion

        #region 操作接口

        /// <summary>
        /// 添加
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Add)]
        public async Task<IActionResult> Add([FromBody] NotifyTemplateReqDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var model = await _notifyTemplateService.AddAsync(modelDto);
            var result = _mapper.Map<NotifyTemplateDto>(model);
            return Ok(result);
        }

        /// <summary>
        /// 修改
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] NotifyTemplateReqDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _notifyTemplateService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Edit)]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] JsonPatchDocument<NotifyTemplateReqDto> patchDocument)
        {
            await _notifyTemplateService.PatchAsync(id, patchDocument);
            return NoContent();
        }

        /// <summary>
        /// 删除
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var entity = await _notifyTemplateService.QueryAsync<NotifyTemplate>(x => x.Id == id);
            if (entity == null)
            {
                throw new ResponseException(_textProvider.Get("Common.DataNotFound", id));
            }
            if (entity.IsSystem == 1)
            {
                throw new ResponseException("系统默认模板不允许删除");
            }

            await _notifyTemplateService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.NotifyTemplate.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            if (string.IsNullOrEmpty(ids))
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }

            var listIds = ids.ToIEnumerable<int>();
            if (listIds == null || !listIds.Any())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            }

            // 仅删除非系统默认模板
            await _notifyTemplateService.DeleteAsync(x => listIds.Contains(x.Id) && x.IsSystem == 0);
            return NoContent();
        }

        #endregion
    }
}
