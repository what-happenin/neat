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
        , RoleManager<ApplicationRole> roleManager
        , UserManager<ApplicationUser> userManager
        , IConfigService configService
        , INotifyTemplateService notifyTemplateService
        , ILogger<ManagerController> logger
        , IEmailSender emailSender
        , DataExporterFactory exporterFactory) : ControllerBase
    {
        private readonly IManagerService _managerService = managerService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IConfigService _configService = configService;
        private readonly INotifyTemplateService _notifyTemplateService = notifyTemplateService;
        private readonly ILogger<ManagerController> _logger = logger;
        private readonly IEmailSender _emailSender = emailSender;
        private readonly DataExporterFactory _exporterFactory = exporterFactory;

        #region 管理员调用接口==========================
        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpGet("{id}")]
        [AuthorizeFilter("Manager", ActionType.View)]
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
        [AuthorizeFilter("Manager", ActionType.View)]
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
        [AuthorizeFilter("Manager", ActionType.Add)]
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
        [AuthorizeFilter("Manager", ActionType.Edit)]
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
        [AuthorizeFilter("Manager", ActionType.Edit)]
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
        [AuthorizeFilter("Manager", ActionType.Edit)]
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
        [AuthorizeFilter("Manager", ActionType.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _managerService.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/manager?ids=1,2,3
        /// </summary>
        [HttpDelete("batch")]
        [AuthorizeFilter("Manager", ActionType.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string ids)
        {
            if (string.IsNullOrEmpty(ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var listIds = ids.ToIEnumerable<int>()
                ?? throw new ResponseException("传输参数不符合规范");
            
            await _managerService.DeleteBatchAsync(listIds);
            return NoContent();
        }

        /// <summary>
        /// 批量更新状态
        /// 示例：/admin/manager/status/batch?ids=1,2,3&amp;status=0
        /// </summary>
        [HttpPatch("status/batch")]
        [AuthorizeFilter("Manager", ActionType.Edit)]
        public async Task<IActionResult> UpdateStatusBatch([FromQuery] string ids, [FromQuery] int status)
        {
            if (string.IsNullOrEmpty(ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var listIds = ids.ToIEnumerable<int>()
                ?? throw new ResponseException("传输参数不符合规范");
            
            await _managerService.UpdateStatusBatchAsync(listIds, status);
            return NoContent();
        }
        #endregion

        
        #region 导入导出接口 ==========================

        /// <summary>
        /// 导出管理员列表
        /// </summary>
        [HttpGet("export")]
        [AuthorizeFilter("Manager", ActionType.View)]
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
        [AuthorizeFilter("Manager", ActionType.Add)]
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
        [AuthorizeFilter("Manager", ActionType.View)]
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
            // 用户名预校验（Identity 也会校验，但先给出更友好提示）
            if (await _managerService.ExistsAsync<ApplicationUser>(x => x.UserName == dto.UserName))
            {
                throw new ResponseException("用户名已存在，请更换");
            }

            // 查找 Teacher 角色（优先 Name，其次 Title 兜底）
            var role = await _roleManager.FindByNameAsync("Teacher");
            role ??= await _managerService.QueryAsync<ApplicationRole>(x => x.Title == "教师");
            if (role == null)
            {
                throw new ResponseException("教师角色未初始化，请联系管理员");
            }

            // 复用既有 AddAsync（通过 RoleId 指定教师角色）
            var modelDto = new ManagersEditDto
            {
                UserName = dto.UserName,
                Password = dto.Password,
                RoleId = role.Id,
                Status = 0
            };
            var result = await _managerService.AddAsync(modelDto);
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

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return NotFound(new { message = "该邮箱未注册或不存在，请检查后重试。" });
            }

            // 生成 Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 读取系统邮件配置，构造邮件
            var sysJson = await _configService.QueryByTypeAsync(ConfigType.SysConfig);
            if (sysJson == null)
            {
                return BadRequest(new { message = "系统邮件配置缺失，请联系管理员。" });
            }
            var sysConfig = JsonHelper.ToJson<SysConfigDto>(sysJson.JsonData);
            if (sysConfig == null)
            {
                return BadRequest(new { message = "系统邮件配置不完整，请联系管理员。" });
            }

            // 生成重置链接（可按前端路由调整）
            var resetLink = $"{sysConfig.WebUrl?.TrimEnd('/')}/#/account/forgot-password?email={WebUtility.UrlEncode(dto.Email)}&token={WebUtility.UrlEncode(token)}";

            // 从通知模板读取（Type=1 邮件，CallIndex=manager_forgot_password），支持占位符
            string subject;
            string body;
            try
            {
                // bugfix:EF Core 无法将 string.Equals 的 StringComparison 重载（如 Equals(..., StringComparison.CurrentCultureIgnoreCase)）翻译为 SQL，因此出现“could not be translated”错误
                var template = await _notifyTemplateService.QueryAsync<NotifyTemplates>(
                    x => x.Type == 1
                         && x.CallIndex != null
                         && EF.Functions.Like(x.CallIndex, "manager_forgot_password"),
                    null,
                    WriteRoRead.Write
                );

                var tokens = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
                {
                    ["ResetLink"] = resetLink,
                    ["Email"] = dto.Email,
                    ["UserName"] = user.UserName ?? dto.Email
                };
                static string ReplaceTokens(string? text, IDictionary<string, string> tks)
                {
                    if (string.IsNullOrEmpty(text)) return string.Empty;
                    foreach (var kv in tks)
                    {
                        text = text.Replace("{" + kv.Key + "}", kv.Value, StringComparison.InvariantCulture);
                    }
                    return text;
                }

                if (template != null)
                {
                    subject = ReplaceTokens(template.Title, tokens);
                    body = ReplaceTokens(template.Content, tokens);
                    if (string.IsNullOrWhiteSpace(subject))
                        subject = "重置密码";
                }
                else
                {
                    // 模板缺失兜底
                    subject = "重置密码";
                    body = $@"
<p>您好，{user.UserName ?? dto.Email}（{dto.Email}），您正在申请重置密码。</p>
<p>请在有效期内点击以下链接完成重置：</p>
<p><a href='{resetLink}' target='_blank'>{resetLink}</a></p>
<p>如果非本人操作，请忽略此邮件。</p>";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "读取找回密码邮件模板失败");
                return BadRequest(new { message = "读取邮件模板失败，请稍后重试或联系管理员。" });
            }

            try
            {
                var emailOptions = new EmailOptions
                {
                    Host = sysConfig.EmailSmtp,
                    Port = sysConfig.EmailPort.GetValueOrDefault(),
                    UseSsl = sysConfig.EmailSSL > 0,
                    UserName = sysConfig.EmailUserName,
                    Password = sysConfig.EmailPassword,
                    FromName = sysConfig.EmailNickname,
                    FromAddress = sysConfig.EmailFrom
                };
                await _emailSender.SendAsync(emailOptions, dto.Email, subject, body);
            }
            catch (Exception ex)
            {
                // 友好提示 + 记录详细异常
                _logger.LogError(ex, "发送重置密码邮件失败，收件人：{Email}", dto.Email);
                return BadRequest(new { message = "邮件发送失败，请稍后重试或联系管理员。" });
            }

            return Ok(new { message = "重置密码邮件已发送，请查收。" });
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

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // 同样避免邮箱枚举
                return NoContent();
            }
            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                throw new ResponseException(result.Errors.FirstOrDefault()?.Description ?? "重置密码失败");
            }
            // 可选：使刷新令牌失效/登出所有会话（后续补充）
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

