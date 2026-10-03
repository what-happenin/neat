using AutoMapper;
using Web.Filters;
using Core.Enums;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 系统参数配置（历史兼容入口，新代码请改用 ConfigController）
    /// </summary>
    [Obsolete("Use ConfigController instead.")]
    [Area("Admin")]
    [Route("api/admin/system/settings")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class SettingController(IConfigService configService, ISmsService smsService, IMapper mapper, IAuthorizationService authorizationService) : ControllerBase
    {
        private readonly IConfigService _configService = configService;
        private readonly ISmsService _smsService = smsService;
        private readonly IMapper _mapper = mapper;
        private readonly IAuthorizationService _authorizationService = authorizationService;

        /// <summary>
        /// 按配置类型读取系统参数
        /// 示例：/admin/setting/sysconfig
        /// </summary>
        [HttpGet("{type}")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        public async Task<IActionResult> Get([FromRoute] ConfigType type)
        {
            // 账户注册设置归属于会员模块，权限也随模块走
            string permission = Permissions.System.Setting.View;
            #region (Member)
            if (type == ConfigType.AccountRegister)
            {
                permission = Permissions.Member.Setting.View;
            }
            #endregion
            await RequirePermissionAsync(permission);

            var model = await _configService.QueryAsync<SysConfig>(x => x.Type != null && x.Type == type.ToString(), null)
                ?? throw new ResponseException($"系统参数{type}无法找到");

            if (model.Type == ConfigType.SysConfig.ToString())
            {
                return Ok(JsonHelper.ToJson<SysConfigDto>(model.JsonData));
            }
            if (model.Type == ConfigType.AccountRegister.ToString())
            {
                return Ok(JsonHelper.ToJson<AccountRegisterConfig>(model.JsonData));
            }
            throw new ResponseException($"找不到{type}配置返回类型");
        }

        /// <summary>
        /// 整体保存系统配置
        /// 示例：/admin/setting/sysconfig
        /// </summary>
        [HttpPut("sysconfig")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> Update([FromBody] SysConfigDto modelDto)
        {
            await PersistJsonAsync(ConfigType.SysConfig, JsonHelper.GetJson(modelDto), "系统配置不存在或已删除。");
            return NoContent();
        }

        /// <summary>
        /// 局部更新系统配置（JSON Patch，仅使用 replace 操作）
        /// 示例：PATCH /admin/setting/sysconfig
        /// Body：[{ "op": "replace", "path": "/webName", "value": "新名称" }]
        /// </summary>
        [HttpPatch("sysconfig")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> PatchSysConfig([FromBody] JsonPatchDocument<SysConfigDto> patchDocument)
        {
            var problem = await ApplyPatchToJsonConfigAsync(
                patchDocument, ConfigType.SysConfig, "系统配置不存在或已删除。", "系统配置数据损坏，无法解析。");
            return problem ?? NoContent();
        }

        #region (Member)
        /// <summary>
        /// 保存账户注册设置
        /// 示例：/admin/setting/accountregister
        /// </summary>
        [HttpPut("accountregister")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.Member.Setting.Edit)]
        public async Task<IActionResult> Update([FromBody] AccountRegisterConfig modelDto)
        {
            await PersistJsonAsync(ConfigType.AccountRegister, JsonHelper.GetJson(modelDto), "会员配置不存在或已删除");
            return NoContent();
        }
        #endregion

        /// <summary>
        /// 获取系统管理配置（缓存）
        /// 示例：/admin/setting/center/config
        /// </summary>
        [HttpGet("center/config")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        public async Task<IActionResult> AdminGetSysConfig()
        {
            var model = await _configService.QueryByTypeAsync($"Admin-{ConfigType.SysConfig}", ConfigType.SysConfig)
                ?? throw new ResponseException($"找不到系统配置信息");

            return Ok(JsonHelper.ToJson<SysConfigClientDto>(model.JsonData));
        }

        /// <summary>
        /// 测试发送短信
        /// 示例：/admin/setting/sms/account/test
        /// </summary>
        [HttpPost("sms/account/test")]
        [Obsolete("请使用 ConfigController 或 SmsService 直接测试")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> SmsSend([FromBody] SmsMessageDto modelDto)
        {
            await _smsService.Send(modelDto);
            return NoContent();
        }

        /// <summary>
        /// 前台：按类型读取配置（上传配置与系统配置共用同一条记录，仅投影不同）
        /// 示例：/client/setting/sysconfig
        /// </summary>
        [HttpGet("/client/setting/{type}")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        public async Task<IActionResult> ClientGetSysConfig([FromRoute] ConfigType type)
        {
            var storedType = type == ConfigType.UploadConfig ? ConfigType.SysConfig : type;
            var model = await _configService.QueryByTypeAsync(storedType.ToString(), storedType)
                ?? throw new ResponseException($"找不到{type}配置返回类型");

            return type switch
            {
                ConfigType.SysConfig => Ok(JsonHelper.ToJson<SysConfigClientDto>(model.JsonData)),
                ConfigType.UploadConfig => Ok(_mapper.Map<UploadConfigDto>(JsonHelper.ToJson<SysConfigDto>(model.JsonData))),
                ConfigType.AccountRegister => Ok(JsonHelper.ToJson<AccountRegisterConfig>(model.JsonData)),
                _ => throw new ResponseException($"找不到{type}配置返回类型")
            };
        }

        /// <summary>动态权限校验：权限码按配置类型解析，不通过直接拒绝</summary>
        private async Task RequirePermissionAsync(string permission)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User, null, new OperationAuthorizationRequirement { Name = permission });
            if (!authResult.Succeeded)
            {
                throw new ResponseException($"您没有权限执行此操作: {permission}", ErrorCode.NoPermission);
            }
        }

        /// <summary>覆盖写入某类配置的 JSON 数据</summary>
        private async Task PersistJsonAsync(ConfigType type, string jsonData, string missingMessage)
        {
            var model = await _configService.QueryByTypeAsync(type)
                ?? throw new ResponseException(missingMessage);
            model.JsonData = jsonData;
            if (!await _configService.UpdateAsync(model))
            {
                throw new ResponseException("保存过程中发生错误。");
            }
        }

        /// <summary>
        /// 把 JSON Patch 应用到配置的强类型投影上并持久化。
        /// 校验不通过时返回问题详情，成功返回 null 由调用方回 204。
        /// </summary>
        private async Task<IActionResult?> ApplyPatchToJsonConfigAsync<TDto>(
            JsonPatchDocument<TDto> patchDocument,
            ConfigType type,
            string missingMessage,
            string brokenMessage) where TDto : class
        {
            if (patchDocument == null)
            {
                throw new ResponseException("请求体不能为空");
            }

            var model = await _configService.QueryByTypeAsync(type)
                ?? throw new ResponseException(missingMessage);

            // 先反序列化成可变的强类型副本，补丁只作用在这份内存对象上
            var dto = JsonHelper.ToJson<TDto>(model.JsonData);
            if (dto == null)
            {
                throw new ResponseException(brokenMessage);
            }

            patchDocument.ApplyTo(dto, ModelState);
            // 局部修改后仍要满足整体约束
            if (!TryValidateModel(dto))
            {
                return ValidationProblem(ModelState);
            }

            model.JsonData = JsonHelper.GetJson(dto);
            if (!await _configService.UpdateAsync(model))
            {
                throw new ResponseException("保存过程中发生错误。");
            }
            return null;
        }
    }
}
