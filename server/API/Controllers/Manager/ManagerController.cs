using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Exceptions;
using Common.Infrastructure.Email;
using IServices;
using Model.Entities;
using Model.Entities.Manager;
using Model.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Models;
using Common.Constants;

namespace API.Controllers.Manager
{
    /// <summary>
    /// 管理员
    /// </summary>
    [Route("admin/manager")]
    [Route("api/system/managers")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")] // 指定该控制器属于'admin'分组
    public class ManagerController(IManagerService managerService, IUserService userService, IMapper mapper
        , ILogger<ManagerController> logger
        , DataExporterFactory exporterFactory) : ControllerBase
    {
        private readonly IManagerService _managerService = managerService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<ManagerController> _logger = logger;
        private readonly DataExporterFactory _exporterFactory = exporterFactory;

        #region 管理员调用接口==========================
        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
#pragma warning disable CS8620 // 由于引用类型的可为 null 性差异，实参不能用于形参
            var model = await _managerService.QueryAsync<Managers>(x => x.Id == id, query => query.Include(x => x.User).ThenInclude(x => x!.UserRoles).ThenInclude(ur => ur.Role))
                ?? throw new ResponseException($"数据{id}不存在或已删除");
#pragma warning restore CS8620 // 由于引用类型的可为 null 性差异，实参不能用于形参

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var result = _mapper.Map<ManagersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> GetList([FromQuery] ManagerParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            //检测参数是否合法
            // OrderBy 校验改为针对 Entity (Managers) 而非 DTO，以支持嵌套属性排序 (e.g. User.LastLoginTime)
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<Managers>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            
            var list = await _managerService.GetPageAsync(pageParam, searchParam);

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
        public async Task<IActionResult> Add([FromBody] ManagersEditDto modelDto)
        {
            var result = await _managerService.AddAsync(modelDto);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ManagersEditDto modelDto)
        {
            await _managerService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/manager/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<ManagersDto> patchDocument)
        {
            var model = await _managerService.QueryAsync<Managers>(x => x.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            var modelToPatch = _mapper.Map<ManagersDto>(model);
            patchDocument.ApplyTo(modelToPatch, ModelState);
            //验证数据是否合法
            if (!TryValidateModel(modelToPatch))
            {
                return ValidationProblem(ModelState);
            }
            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelToPatch, model);
            await _managerService.SaveAsync();
            return NoContent();
        }

        /// <summary>
        /// 解锁账号
        /// </summary>
        [HttpPost("{id}/unlock")]
        [PermissionAuthorize(Permissions.System.User.Edit)]
        public async Task<IActionResult> Unlock([FromRoute] int id)
        {
            await _managerService.UnlockAsync(id);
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
            await _managerService.DeleteAsync(id);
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
            
            await _managerService.DeleteBatchAsync(ids);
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
            
            await _managerService.UpdateStatusBatchAsync(dto.Ids, dto.Status);
            return NoContent();
        }
        #endregion

        
        #region 导入导出接口 ==========================

        /// <summary>
        /// 导出管理员列表
        /// </summary>
        [HttpGet("export")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> Export([FromQuery] ManagerParameter searchParam)
        {
            try
            {
                var list = await _managerService.GetAllForExportAsync(searchParam);
                if (list == null || !list.Any())
                {
                    return BadRequest(new { message = "没有符合条件的数据" });
                }

                var exporter = _exporterFactory.GetExporter(searchParam.Format ?? "xlsx");
                var options = new ExportOptions
                {
                    ColumnMapping = ManagerExportConfig.GetColumns(),
                    FileName = $"管理员列表_{DateTime.Now:yyyyMMddHHmmss}{exporter.FileExtension}",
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
                return BadRequest(new { message = "请上传文件" });

            using var stream = file.OpenReadStream();

            var result = await _managerService.ImportAsync(stream, Path.GetExtension(file.FileName));
            return Ok(result);
        }

        /// <summary>
        /// 下载导入模板
        /// </summary>
        [HttpGet("import/template")]
        [PermissionAuthorize(Permissions.System.User.View)]
        public async Task<IActionResult> ImportTemplate([FromQuery] string format = "xlsx")
        {
            var result = await _managerService.GenerateTemplateAsync(format);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        #endregion


        #region 公开接口：注册/找回密码 ========================

        /// <summary>
        /// 管理员注册（当前阶段仅注册教师角色）
        /// 示例：POST /account/manager/register
        /// Body: { "userName":"teacher01", "password":"P@ssw0rd!" }
        /// </summary>
        [HttpPost("/account/manager/register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] ManagerRegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            
            var result = await _managerService.RegisterManagerAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 通过邮箱发起找回密码（直接提示邮箱是否存在，使用模板发送）
        /// 示例：POST /account/manager/forgot-password
        /// </summary>
        [HttpPost("/account/manager/forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _managerService.ForgotPasswordAsync(dto);
            return Ok(new { message = "如果您的邮箱已注册，您将收到一封包含重置密码链接的邮件。" });
        }

        /// <summary>
        /// 通过邮箱Token重置密码
        /// 示例：PUT /account/manager/reset-password
        /// </summary>
        [HttpPut("/account/manager/reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordByEmailDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _managerService.ResetPasswordAsync(dto);
            return NoContent();
        }

        #endregion

        #region 当前账户调用接口========================
        /// <summary>
        /// 获取当前管理员信息
        /// 示例：/account/manager/info
        /// </summary>
        [HttpGet("/account/manager/info")]
        [Authorize]
        public async Task<IActionResult> GetInfo([FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            int userId = _userService.GetUserId();
            var model = await _managerService.QueryAsync<Managers>(x => x.UserId == userId, query => query.Include(x => x.User).ThenInclude(x => x!.UserRoles))
                ?? throw new ResponseException("用户不存在或已删除，请重试");

            //根据字段进行塑形
            var result = _mapper.Map<ManagersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 当前管理员修改密码
        /// 示例：/account/manager/password
        /// </summary>
        [HttpPut("/account/manager/password")]

        public async Task<IActionResult> UpdatePassword([FromBody] PasswordDto modelDto)
        {
            await _userService.UpdatePasswordAsync(modelDto);
            return NoContent();
        }
        #endregion
    }
}

