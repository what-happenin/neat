using Web.Filters;
using Core.Constants;
using Core.Infrastructure.Serialization;
using Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 登录审计日志 - 查询后台登录成功/失败记录
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/login-logs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class LoginLogController(ILoginLogService loginLogService) : ControllerBase
    {
        private readonly ILoginLogService _loginLogService = loginLogService;

        /// <summary>
        /// 分页查询登录日志
        /// 示例：/api/admin/system/login-logs?pageSize=20&amp;pageIndex=1&amp;userName=admin&amp;isSuccess=false
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Log.View)]
        public async Task<IActionResult> GetList([FromQuery] PageParameter pageParam,
            [FromQuery] string? userName, [FromQuery] bool? isSuccess)
        {
            var page = await _loginLogService.GetPageAsync(pageParam, userName, isSuccess);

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
    }
}
