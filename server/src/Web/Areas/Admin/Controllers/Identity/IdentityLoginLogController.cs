using Web.Filters;
using Core.Constants;
using Core.Helpers;
using Contracts;
using Contracts.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 登录审计日志（后台查询）
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/identity/LoginLogs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class IdentityLoginLogController(ILoginLogService loginLogService) : ControllerBase
    {
        private readonly ILoginLogService _loginLogService = loginLogService;

        /// <summary>
        /// 分页查询登录日志
        /// 示例：/api/admin/identity/LoginLogs?pageSize=20&amp;pageIndex=1&amp;isSuccess=false
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> GetList([FromQuery] PageParameter pageParam,
            [FromQuery] string? userName, [FromQuery] bool? isSuccess)
        {
            var list = await _loginLogService.GetPageAsync(pageParam, userName, isSuccess);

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
    }
}
