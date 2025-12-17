using AutoMapper;
using API.Filters;
using Common.Emums;
using Common.Extensions;
using Common.Helpers;
using IServices;
using Model.Models;
using Model.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace API.Controllers
{
    /// <summary>
    /// 管理员
    /// </summary>
    [Route("admin/manager")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")] // 指定该控制器属于'admin'分组
    public class ManagerController(IManagerService managerService, IUserService userService, IMapper mapper
        , RoleManager<ApplicationRole> roleManager
        , UserManager<ApplicationUser> userManager
        , IConfigService configService) : ControllerBase
    {
        private readonly IManagerService _managerService = managerService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IConfigService _configService = configService;

        #region 管理员调用接口==========================
        /// <summary>
        /// 根据用户ID获取数据
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpGet("{userId}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.View)]
        public async Task<IActionResult> GetById([FromRoute] int userId, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            var model = await _managerService.QueryAsync<Managers>(x => x.UserId == userId, query => query.Include(x => x.User).ThenInclude(x => x!.UserRoles))
                ?? throw new ResponseException($"用户{userId}不存在或已删除");

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var result = _mapper.Map<ManagersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParamater pageParam)
        {
            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<ManagersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //获取当前用户是否超管
            byte roleType = 1; //系统管理员
            if (await _userService.IsSuperAdminAsync())
            {
                roleType = 2; //超级管理员
            }
            //获取数据列表
            var list = await _managerService.QueryPageAsync<Managers>(
                pageParam.PageSize,
                pageParam.PageIndex,
                x => x.User != null
                && x.User.UserRoles != null
                && x.User.UserRoles.Any(x => x.Role!.RoleType <= roleType)
                && (string.IsNullOrWhiteSpace(searchParam.Keyword)
                    || (x.User.UserName != null && x.User.UserName.Contains(searchParam.Keyword))
                    || (x.User.Email != null && x.User.Email.Contains(searchParam.Keyword))
                    || (x.User.PhoneNumber != null && x.User.PhoneNumber.Contains(searchParam.Keyword))
                    || (x.RealName != null && x.RealName.Contains(searchParam.Keyword))),
                query => query.Include(x => x.User).ThenInclude(x => x!.UserRoles),
                searchParam.OrderBy ?? "AddTime,Id");

            //x-pagination
            var paginationMetadata = new
            {
                totalCount = list.TotalCount,
                pageSize = list.PageSize,
                pageIndex = list.PageIndex,
                totalPages = list.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            //映射成DTO
            var resultDto = _mapper.Map<IEnumerable<ManagersDto>>(list.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/manager
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.Add)]
        public async Task<IActionResult> Add([FromBody] ManagersEditDto modelDto)
        {
            //判断用户名邮箱手机是否为空
            if (string.IsNullOrWhiteSpace(modelDto.UserName) 
                && string.IsNullOrWhiteSpace(modelDto.Email) && string.IsNullOrWhiteSpace(modelDto.Phone))
            {
                throw new ResponseException("用户名、邮箱、手机至少填写一项");
            }
            //判断密码是否为空
            if (string.IsNullOrWhiteSpace(modelDto.Password))
            {
                throw new ResponseException("请输入登录密码");
            }
            //如果用户名为空，则自动生成用户名
            if (string.IsNullOrWhiteSpace(modelDto.UserName))
            {
                modelDto.UserName = UtilConvert.GetGuidToString();
            }
            //判断用户名是否重复
            if(await _managerService.ExistsAsync<ApplicationUser>(x => x.UserName == modelDto.UserName))
            {
                throw new ResponseException("用户名已重复，请更换");
            }
            //判断邮箱是否重复
            if(!string.IsNullOrWhiteSpace(modelDto.Email) 
                && await _managerService.ExistsAsync<ApplicationUser>(x => x.Email == modelDto.Email))
            {
                throw new ResponseException("邮箱地址已重复，请更换");
            }
            //判断手机号是否重复
            if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                && await _managerService.ExistsAsync<ApplicationUser>(x => x.PhoneNumber == modelDto.Phone))
            {
                throw new ResponseException("手机号码已重复，请更换");
            }
            var roleModel = await _managerService.QueryAsync<ApplicationRole>(x => x.Id == modelDto.RoleId);
            if (roleModel == null)
            {
                throw new ResponseException("管理角色不存在或已删除");
            }
            //超管才能添加超级管理员
            if (roleModel.RoleType == (byte)RoleType.SuperAdmin && !await _userService.IsSuperAdminAsync())
            {
                throw new ResponseException("没有权限添加超级管理员");
            }
            var result = await _managerService.AddAsync(modelDto);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpPut("{userId}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.Edit)]
        public async Task<IActionResult> Update([FromRoute] int userId, [FromBody] ManagersEditDto modelDto)
        {
            //查找记录
            var model = await _managerService.QueryAsync<Managers>(x => x.UserId == userId);
            if (model == null)
            {
                throw new ResponseException($"管理员{userId}不存在或已删除");
            }
            //如果用户名发生改变，则检查重复
            if (!string.IsNullOrWhiteSpace(modelDto.UserName)
                && await _managerService.ExistsAsync<ApplicationUser>(x => x.Id != userId && x.UserName == modelDto.UserName))
            {
                throw new ResponseException("用户名已重复，请更换");
            }
            //如果邮箱发生改变，则检查重复
            if (!string.IsNullOrWhiteSpace(modelDto.Email)
                && await _managerService.ExistsAsync<ApplicationUser>(x => x.Id != userId && x.Email == modelDto.Email))
            {
                throw new ResponseException("邮箱地址已重复，请更换");
            }
            //如果手机号发生改变，刚检查重复
            if (!string.IsNullOrWhiteSpace(modelDto.Phone)
                && await _managerService.ExistsAsync<ApplicationUser>(x => x.Id != userId && x.PhoneNumber == modelDto.Phone))
            {
                throw new ResponseException("手机号码已重复，请更换");
            }
            //如果角色发生改变，则检查是否有权限
            var roleModel = await _managerService.QueryAsync<ApplicationRole>(x => x.Id == modelDto.RoleId);
            if (roleModel == null)
            {
                throw new ResponseException("管理角色不存在或已删除");
            }
            //超管才能添加超级管理员
            if (roleModel.RoleType == (byte)RoleType.SuperAdmin && !await _userService.IsSuperAdminAsync())
            {
                throw new ResponseException("没有权限添加超级管理员");
            }

            var result = await _managerService.UpdateAsync(userId, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/manager/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{userId}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.Edit)]
        public async Task<IActionResult> Update([FromRoute] int userId, [FromBody] JsonPatchDocument<ManagersDto> patchDocument)
        {
            var model = await _managerService.QueryAsync<Managers>(x => x.UserId == userId, null, WriteRoRead.Write)
                ?? throw new ResponseException($"数据[{userId}]不存在或已删除");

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
        /// 删除一条记录
        /// 示例：/admin/manager/1
        /// </summary>
        [HttpDelete("{userId}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int userId)
        {
            //系统默认不允许删除
            if (!await _managerService.ExistsAsync<Managers>(x => x.UserId == userId))
            {
                throw new ResponseException($"数据[{userId}]不存在或无权删除");
            }
            var result = await _managerService.DeleteAsync(userId);

            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/manager?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [Authorize(Roles = "SuperAdmin,Admin")]
        [AuthorizeFilter("Manager", ActionType.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (Ids == null)
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var listIds = Ids.ToIEnumerable<int>()
                ?? throw new ResponseException("传输参数不符合规范");
            //执行批量删除操作
            foreach (var userId in listIds)
            {
                await _managerService.DeleteAsync(userId);
            }
            return NoContent();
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
        /// 通过邮箱发起找回密码（不暴露邮箱是否存在）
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

            // 统一返回信息，避免邮箱枚举
            var genericOk = Ok(new { message = "如果邮箱存在，将发送重置邮件" });

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return genericOk;
            }

            // 生成 Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 读取系统邮件配置，构造邮件
            var sysJson = await _configService.QueryByTypeAsync(ConfigType.SysConfig);
            if (sysJson == null)
            {
                return genericOk; // 配置缺失时不暴露内部错误
            }
            var sysConfig = JsonHelper.ToJson<SysConfigDto>(sysJson.JsonData);
            if (sysConfig == null)
            {
                return genericOk;
            }

            // 生成重置链接（可按前端路由调整）
            var resetLink = $"{sysConfig.WebUrl?.TrimEnd('/')}/account/reset-password?email={WebUtility.UrlEncode(dto.Email)}&token={WebUtility.UrlEncode(token)}";

            // 邮件标题与内容（可后续切换模板）
            var subject = "重置密码";
            var body = $@"
                <p>您好，您正在申请重置密码。</p>
                <p>请在有效期内点击以下链接完成重置：</p>
                <p><a href='{resetLink}' target='_blank'>{resetLink}</a></p>
                <p>如果非本人操作，请忽略此邮件。</p>";

            try
            {
                MailHelper.Send(sysConfig.EmailSmtp,
                    sysConfig.EmailPort.GetValueOrDefault(),
                    sysConfig.EmailSSL > 0,
                    sysConfig.EmailUserName,
                    sysConfig.EmailPassword,
                    sysConfig.EmailNickname,
                    sysConfig.EmailFrom,
                    dto.Email,
                    subject,
                    body);
            }
            catch
            {
                // 不暴露内部错误，返回统一提示
                return genericOk;
            }

            return genericOk;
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
        [Authorize(Roles = "SuperAdmin,Admin")]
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
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> UpdatePassword([FromBody] PasswordDto modelDto)
        {
            await _userService.UpdatePasswordAsync(modelDto);
            return NoContent();
        }
        #endregion
    }
}
