using Contracts.Modules.Monitor;
using Core.Constants;
using Core.Enums;
using Core.Exceptions;
using Domain.Dtos.Monitor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.Monitor
{
    /// <summary>
    /// 缓存监控控制器：Redis 概览、键扫描与危险删除操作。
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/monitor/cache")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class CacheMonitorController(ICacheMonitorService cacheMonitorService) : ControllerBase
    {
        private const string ConfirmHeaderName = "X-Confirm-Action";
        private const string ConfirmHeaderValue = "确认";
        private readonly ICacheMonitorService _cacheMonitorService = cacheMonitorService;

        /// <summary>
        /// 获取缓存监控概览。
        /// </summary>
        /// <param name="db">当前选中的逻辑数据库。</param>
        /// <returns>缓存概览与命令统计。</returns>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Monitor.View)]
        public async Task<ActionResult<CacheMonitorDto>> GetOverview([FromQuery] int db = 0)
        {
            try
            {
                var result = await _cacheMonitorService.GetOverviewAsync(Math.Max(0, db));
                return result.Available ? Ok(result) : Conflict(result);
            }
            catch (NotSupportedException ex)
            {
                return Conflict(new CacheMonitorDto
                {
                    Available = false,
                    UnavailableReason = ex.Message,
                    Overview = new CacheOverviewDto
                    {
                        CurrentDatabase = Math.Max(0, db),
                        Status = "unavailable",
                    },
                });
            }
        }

        /// <summary>
        /// 获取缓存键列表（SCAN 游标分页）。
        /// </summary>
        /// <param name="param">查询参数。</param>
        /// <returns>键列表。</returns>
        [HttpGet("keys")]
        [PermissionAuthorize(Permissions.System.Monitor.Cache)]
        public async Task<ActionResult<CacheKeyListDto>> GetKeys([FromQuery] CacheKeyQueryParameter param)
        {
            try
            {
                return Ok(await _cacheMonitorService.GetKeysAsync(param));
            }
            catch (NotSupportedException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// 删除单个缓存键。
        /// </summary>
        /// <param name="key">逻辑键名。</param>
        /// <param name="db">逻辑数据库。</param>
        /// <returns>删除结果。</returns>
        [HttpDelete("keys/{key}")]
        [PermissionAuthorize(Permissions.System.Monitor.Cache)]
        public async Task<ActionResult<CacheKeyMutationResultDto>> DeleteKey([FromRoute] string key, [FromQuery] int db = 0)
        {
            EnsureDangerousActionConfirmed();
            try
            {
                return Ok(await _cacheMonitorService.DeleteKeyAsync(Math.Max(0, db), key));
            }
            catch (NotSupportedException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// 批量删除缓存键。
        /// </summary>
        /// <param name="request">批量删除请求。</param>
        /// <returns>删除结果。</returns>
        [HttpDelete("keys")]
        [PermissionAuthorize(Permissions.System.Monitor.Cache)]
        public async Task<ActionResult<CacheKeyMutationResultDto>> DeleteKeys([FromBody] CacheKeyBatchDeleteRequest request)
        {
            EnsureDangerousActionConfirmed();
            try
            {
                return Ok(await _cacheMonitorService.DeleteKeysAsync(request));
            }
            catch (NotSupportedException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// 按匹配条件清空缓存键。
        /// </summary>
        /// <param name="request">清空请求。</param>
        /// <returns>删除结果。</returns>
        [HttpPost("keys/flush")]
        [PermissionAuthorize(Permissions.System.Monitor.Cache)]
        public async Task<ActionResult<CacheKeyMutationResultDto>> FlushKeys([FromBody] CacheKeyFlushRequest request)
        {
            EnsureDangerousActionConfirmed();
            try
            {
                return Ok(await _cacheMonitorService.FlushKeysAsync(request));
            }
            catch (NotSupportedException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// 危险写操作必须显式带上“确认”头，避免绕过前端二次确认后直接调接口。
        /// </summary>
        private void EnsureDangerousActionConfirmed()
        {
            var confirmText = Request.Headers[ConfirmHeaderName].ToString();
            if (!string.Equals(confirmText, ConfirmHeaderValue, StringComparison.Ordinal))
            {
                throw new ResponseException("危险操作必须先输入“确认”后再提交。", ErrorCode.ParamError);
            }
        }
    }
}
