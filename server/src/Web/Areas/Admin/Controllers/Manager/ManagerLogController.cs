using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.Manager
{
    /// <summary>
    /// 管理日志 - 查询后台操作记录并定期清理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/manager/manager-logs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class ManagerLogController(IManagerLogService managerLogService, IMapper mapper) : ControllerBase
    {
        /// <summary>日志默认保留天数</summary>
        private const int RetainDays = 30;

        private readonly IManagerLogService _managerLogService = managerLogService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 分页查询管理日志
        /// 示例：/admin/manager/log?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> GetList([FromQuery] ManagerLogParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureOrderValid(searchParam);
            EnsureFieldsValid(searchParam);

            var page = await _managerLogService.GetPagedListAsync(searchParam, pageParam);
            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(_mapper.Map<IEnumerable<ManagerLogsDto>>(page.Items).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 查询单条日志详情
        /// 示例：/admin/manager/log/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _managerLogService.GetDetailAsync(id);
            return entity == null
                ? NotFound()
                : Ok(_mapper.Map<ManagerLogsDto>(entity));
        }

        /// <summary>
        /// 清理超出保留期的历史日志
        /// 示例：DELETE /admin/manager/log
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Log.Delete)]
        public async Task<IActionResult> Delete()
        {
            await _managerLogService.CleanupLogsAsync(RetainDays);
            return NoContent();
        }

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", JsonHelper.ToJson(new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }));

        private static void EnsureFieldsValid(BaseParameter searchParam)
        {
            if (!searchParam.Fields.IsPropertyExists<ManagerLogsDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
        }

        private static void EnsureOrderValid(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<ManagerLogsDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
        }
    }
}
