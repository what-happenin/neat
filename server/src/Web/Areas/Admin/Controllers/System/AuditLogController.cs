using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 管理日志 - 查询后台操作记录并定期清理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/audit-logs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class AuditLogController(IAuditLogService auditLogService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        /// <summary>
        /// 日志默认保留天数
        /// </summary>
        private const int RetainDays = 30;

        private readonly IAuditLogService _auditLogService = auditLogService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 分页查询管理日志
        /// 示例：/admin/manager/log?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> GetList([FromQuery] AuditLogParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            var page = await _auditLogService.GetPagedListAsync(searchParam, pageParam);
            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(_mapper.Map<IEnumerable<AuditLogsDto>>(page.Items).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 查询单条日志详情
        /// 示例：/admin/manager/log/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _auditLogService.GetDetailAsync(id);
            return entity == null
                ? NotFound()
                : Ok(_mapper.Map<AuditLogsDto>(entity));
        }

        /// <summary>
        /// 清理超出保留期的历史日志
        /// 示例：DELETE /admin/manager/log
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Log.Delete)]
        public async Task<IActionResult> Delete()
        {
            await _auditLogService.CleanupLogsAsync(RetainDays);
            return NoContent();
        }

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", (new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }).SerializeJson());

        private void EnsureFieldsValid(BaseParameter searchParam)
        {
            if (!searchParam.Fields.IsPropertyExists<AuditLogsDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }

        private void EnsureOrderValid(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<AuditLogsDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }
        }
    }
}
