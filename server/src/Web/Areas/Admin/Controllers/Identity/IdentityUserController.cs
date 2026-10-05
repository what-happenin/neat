using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Contracts.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Models;
using Core.Constants;
using System.IdentityModel.Tokens.Jwt;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 管理员
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/identity/IdentityUsers")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class IdentityUserController(IIdentityUserService IdentityUserService, ICurrentUserService currentUserService, IMapper mapper
        , ILogger<IdentityUserController> logger
        , DataExporterFactory exporterFactory
        , IAuthSecurityService authSecurityService
        , ILoginLogService loginLogService) : ControllerBase
    {
        private readonly IIdentityUserService _IdentityUserService = IdentityUserService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<IdentityUserController> _logger = logger;
        private readonly DataExporterFactory _exporterFactory = exporterFactory;
        private readonly IAuthSecurityService _authSecurityService = authSecurityService;
        private readonly ILoginLogService _loginLogService = loginLogService;

        #region CRUD接口==========================
        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<IdentityUsersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
#pragma warning disable CS8620 // 由于引用类型的可为 null 性差异，实参不能用于形参
            var model = await _IdentityUserService.QueryAsync<ApplicationUser>(x => x.Id == id, query => query.Include(x => x.UserRoles).ThenInclude(ur => ur.Role))
                ?? throw new ResponseException($"数据{id}不存在或已删除");
#pragma warning restore CS8620 // 由于引用类型的可为 null 性差异，实参不能用于形参

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var result = _mapper.Map<IdentityUsersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> GetList([FromQuery] UserParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            //检测参数是否合法
            // OrderBy 校验改为针对 Entity (ApplicationUser) 而非 DTO，以支持嵌套属性排序 (e.g. LastLoginTime)
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<ApplicationUser>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<IdentityUsersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }

            var list = await _IdentityUserService.GetPageAsync(pageParam, searchParam);

            //x-pagination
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
        /// 添加一条记录
        /// 示例：/admin/manager
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.User.Add)]
        public async Task<IActionResult> Add([FromBody] IdentityUsersEditDto modelDto)
        {
            var result = await _IdentityUserService.AddAsync(modelDto);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] IdentityUsersEditDto modelDto)
        {
            await _IdentityUserService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/manager/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<IdentityUsersDto> patchDocument)
        {
            var model = await _IdentityUserService.QueryAsync<ApplicationUser>(x => x.Id == id, null)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            var modelToPatch = _mapper.Map<IdentityUsersDto>(model);
            patchDocument.ApplyTo(modelToPatch, ModelState);
            //验证数据是否合法
            if (!TryValidateModel(modelToPatch))
            {
                return ValidationProblem(ModelState);
            }
            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelToPatch, model);
            await _IdentityUserService.SaveAsync();
            return NoContent();
        }

        /// <summary>
        /// 解锁账号
        /// </summary>
        [HttpPost("{id}/unlock")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Unlock([FromRoute] int id)
        {
            await _IdentityUserService.UnlockAsync(id);
            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.User.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _IdentityUserService.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/manager?ids=1&amp;ids=2
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.System.User.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] int[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                throw new ResponseException("传输参数不可为空");
            }

            await _IdentityUserService.DeleteBatchAsync(ids);
            return NoContent();
        }

        /// <summary>
        /// 批量更新状态
        /// 示例：PATCH /admin/manager/status/batch
        /// Body: { "ids": [1, 2], "status": 1 }
        /// </summary>
        [HttpPatch("status/batch")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> UpdateStatusBatch([FromBody] BatchStatusDto dto)
        {
            if (dto == null || dto.Ids == null || dto.Ids.Count == 0)
            {
                throw new ResponseException("传输参数不可为空");
            }

            await _IdentityUserService.UpdateStatusBatchAsync(dto.Ids, dto.Status);
            return NoContent();
        }

        /// <summary>
        /// 强制指定用户下线（踢人）：写踢出时间戳并吊销其全部会话
        /// 示例：POST /api/admin/identity/IdentityUsers/1/kickout
        /// </summary>
        [HttpPost("{id}/kickout")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Kickout([FromRoute] int id)
        {
            if (id <= 0)
            {
                throw new ResponseException("请输入正确的用户ID");
            }

            await _authSecurityService.KickoutAsync(id, "管理员手动踢出");
            return NoContent();
        }
        #endregion


        #region 导入导出接口 ==========================

        /// <summary>
        /// 导出管理员列表
        /// </summary>
        [HttpGet("export")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> Export([FromQuery] UserParameter searchParam)
        {
            try
            {
                var list = await _IdentityUserService.GetAllForExportAsync(searchParam);
                if (list == null || !list.Any())
                {
                    return BadRequest(new { message = "没有符合条件的数据" });
                }

                var exporter = _exporterFactory.GetExporter(searchParam.Format ?? "xlsx");
                var options = new ExportOptions
                {
                    ColumnMapping = UserExportConfig.GetColumns(),
                    FileName = $"用户列表_{DateTime.Now:yyyyMMddHHmmss}{exporter.FileExtension}",
                };

                var bytes = await exporter.ExportAsync(list, options);
                return File(bytes, exporter.MimeType, options.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导出管理员失败");
                return StatusCode(500, new { message = "导出失败，请稍后重试" });
            }
        }

        /// <summary>
        /// 导入管理员数据
        /// </summary>
        [HttpPost("import")]
        [PermissionAuthorize(Permissions.System.User.Add)]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "请上传文件" });
            }

            using var stream = file.OpenReadStream();

            var result = await _IdentityUserService.ImportAsync(stream, Path.GetExtension(file.FileName));
            return Ok(result);
        }

        /// <summary>
        /// 下载导入模板
        /// </summary>
        [HttpGet("import/template")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> ImportTemplate([FromQuery] string format = "xlsx")
        {
            var result = await _IdentityUserService.GenerateTemplateAsync(format);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        #endregion


        #region 公开接口：注册/找回密码 ========================

        /// <summary>
        /// 管理员注册（当前阶段仅注册教师角色）
        /// 示例：POST /api/admin/identity/account/register
        /// Body: { "userName":"teacher01", "password":"P@ssw0rd!" }
        /// </summary>
        [HttpPost("/api/admin/identity/account/register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var created = await _IdentityUserService.RegisterAsync(dto);

            // 公开接口只回传必要的账号标识：避免匿名调用方拿到组织、状态、审计等内部字段
            return Ok(new UserRegisterResultDto
            {
                Id = created.Id,
                UserName = created.UserName
            });
        }

        /// <summary>
        /// 通过邮箱发起找回密码（直接提示邮箱是否存在，使用模板发送）
        /// 示例：POST /api/admin/identity/account/forgot-password
        /// </summary>
        [HttpPost("/api/admin/identity/account/forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _IdentityUserService.ForgotPasswordAsync(dto);
            return Ok(new { message = "如果您的邮箱已注册，您将收到一封包含重置密码链接的邮件。" });
        }

        /// <summary>
        /// 通过邮箱Token重置密码
        /// 示例：PUT /api/admin/identity/account/reset-password
        /// </summary>
        [HttpPut("/api/admin/identity/account/reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordByEmailDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _IdentityUserService.ResetPasswordAsync(dto);
            return NoContent();
        }

        #endregion

        #region 当前账户调用接口========================
        /// <summary>
        /// 获取当前管理员信息
        /// 示例：/api/admin/identity/account/info
        /// </summary>
        [HttpGet("/api/admin/identity/account/info")]
        [Authorize]
        public async Task<IActionResult> GetInfo([FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<IdentityUsersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            int userId = _currentUserService.GetUserId();
            var model = await _IdentityUserService.QueryAsync<ApplicationUser>(x => x.Id == userId, query => query.Include(x => x.UserRoles))
                ?? throw new ResponseException("用户不存在或已删除，请重试");

            //根据字段进行塑形
            var result = _mapper.Map<IdentityUsersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 当前管理员修改密码
        /// 示例：/api/admin/identity/account/password
        /// </summary>
        [HttpPut("/api/admin/identity/account/password")]

        public async Task<IActionResult> UpdatePassword([FromBody] PasswordDto modelDto)
        {
            await _currentUserService.UpdatePasswordAsync(modelDto);
            return NoContent();
        }

        /// <summary>
        /// 获取当前登录用户个人资料（防 IDOR：不接受 userId 入参）
        /// 示例：GET /api/admin/identity/account/profile
        /// </summary>
        [HttpGet("/api/admin/identity/account/profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
            => Ok(await _IdentityUserService.GetProfileAsync());

        /// <summary>
        /// 修改当前登录用户资料（仅姓名与头像）
        /// 示例：PUT /api/admin/identity/account/profile
        /// Body: { "realName":"张三", "avatar":"https://..." }
        /// </summary>
        [HttpPut("/api/admin/identity/account/profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] ProfileUpdateDto dto)
            => Ok(await _IdentityUserService.UpdateProfileAsync(dto));

        /// <summary>
        /// 账号注销（逻辑删除，注销后立即下线且无法再登录）
        /// 示例：POST /api/admin/identity/account/cancel
        /// Body: { "password":"***", "confirm":true, "reason":"不再使用" }
        /// </summary>
        [HttpPost("/api/admin/identity/account/cancel")]
        [Authorize]
        public async Task<IActionResult> CancelAccount([FromBody] AccountCancelDto dto)
        {
            await _IdentityUserService.SelfCancelAccountAsync(dto);
            return NoContent();
        }

        /// <summary>
        /// 查询当前用户在线会话（登录设备）列表
        /// 示例：GET /api/admin/identity/account/sessions
        /// </summary>
        [HttpGet("/api/admin/identity/account/sessions")]
        [Authorize]
        public async Task<IActionResult> GetSessions()
        {
            var userId = _currentUserService.GetUserId();
            var sessions = await _authSecurityService.GetSessionsAsync(userId);

            var currentSessionId = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            foreach (var session in sessions)
            {
                session.IsCurrent = !string.IsNullOrEmpty(currentSessionId)
                    && string.Equals(session.SessionId, currentSessionId, StringComparison.Ordinal);
            }

            return Ok(sessions);
        }

        /// <summary>
        /// 踢出当前用户的指定登录设备
        /// 示例：DELETE /api/admin/identity/account/sessions/{sessionId}
        /// </summary>
        [HttpDelete("/api/admin/identity/account/sessions/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> RevokeSession([FromRoute] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                throw new ResponseException("请输入正确的会话标识");
            }

            var removed = await _authSecurityService.RevokeSessionAsync(_currentUserService.GetUserId(), sessionId);
            if (!removed)
            {
                throw new ResponseException("会话不存在或已失效");
            }

            return NoContent();
        }

        /// <summary>
        /// 查询当前用户最近登录记录（个人中心"最近登录"）
        /// 示例：GET /api/admin/identity/account/login-logs?limit=10
        /// </summary>
        [HttpGet("/api/admin/identity/account/login-logs")]
        [Authorize]
        public async Task<IActionResult> GetLoginLogs([FromQuery] int limit = 10)
            => Ok(await _loginLogService.GetRecentAsync(_currentUserService.GetUserId(), limit));
        #endregion
    }
}

