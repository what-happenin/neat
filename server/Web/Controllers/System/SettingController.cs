using AutoMapper;
using Web.Filters;
using Core.Enums;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Domain.Entities;
using Domain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Core.Constants;

namespace Web.Controllers.System
{
    /// <summary>
    /// 系统参数配置
    /// </summary>
    [Obsolete("Use ConfigController instead.")]
    [Route("admin/setting")]
    [Route("api/system/settings")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class SettingController(IConfigService configService, ISmsService smsService, IMapper mapper, IAuthorizationService authorizationService) : ControllerBase
    {
        private readonly IConfigService _configService = configService;
        private readonly ISmsService _smsService = smsService;
        private readonly IMapper _mapper = mapper;
        private readonly IAuthorizationService _authorizationService = authorizationService;


        #region 管理员调用接口==========================
        /// <summary>
        /// 获取系统配置
        /// 示例：/admin/setting/sysconfig
        /// </summary>
        [HttpGet("{type}")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        public async Task<IActionResult> Get([FromRoute] ConfigType type)
        {
            // 动态权限检查
            string permission = Permissions.System.Setting.View;
            if (type == ConfigType.MemberConfig)
            {
                permission = Permissions.Member.Setting.View;
            }

            var authResult = await _authorizationService.AuthorizeAsync(User, null, new OperationAuthorizationRequirement() { Name = permission });
            if (!authResult.Succeeded)
            {
                throw new ResponseException($"您没有权限执行此操作: {permission}", ErrorCode.NoPermission);
            }

            var model = await _configService.QueryAsync<SysConfig>(x => x.Type != null && x.Type == type.ToString(), null, WriteRoRead.Write)
                ?? throw new ResponseException($"系统参数{type}无法找到");
            if (model.Type == ConfigType.SysConfig.ToString())
            {
                return Ok(JsonHelper.ToJson<SysConfigDto>(model.JsonData));
            }
            else if (model.Type == ConfigType.MemberConfig.ToString())
            {
                return Ok(JsonHelper.ToJson<MemberConfigDto>(model.JsonData));
            }
            throw new ResponseException($"找不到{type}配置返回类型");
        }

        /// <summary>
        /// 修改系统配置
        /// 示例：/admin/setting/sysconfig
        /// </summary>
        [HttpPut("sysconfig")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> Update([FromBody] SysConfigDto modelDto)
        {
            var model = await _configService.QueryByTypeAsync(ConfigType.SysConfig, WriteRoRead.Write)
                ?? throw new ResponseException($"系统配置不存在或已删除。");

            model.JsonData = JsonHelper.GetJson(modelDto);
            var result = await _configService.UpdateAsync<SysConfig>(model);
            if (!result)
            {
                //抛出自定义异常错误
                throw new ResponseException("保存过程中发生错误。");
            }
            return NoContent();
        }

        /// <summary>
        /// 局部更新系统配置（仅更新提交的字段）
        /// 示例：PATCH /admin/setting/sysconfig
        /// Body（JSON Patch，RFC 6902）： 
        /// [
        ///   { "op": "replace", "path": "/webName", "value": "新名称" },
        ///   { "op": "replace", "path": "/emailPort", "value": 25 }
        /// ]
        /// 说明：
        /// - 这里使用的是 JSON Patch（RFC 6902 标准），不是传统的部分字段 JSON。
        /// - 前端按“操作(op)+路径(path)+值(value)”构造一个操作列表，后端按序应用到 DTO 上。
        /// - 我们仅使用 replace 操作，避免 remove/move/copy 等高风险操作（可在服务端限制）。
        /// </summary>
        [HttpPatch("sysconfig")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.System.Setting.Edit)]
        public async Task<IActionResult> PatchSysConfig([FromBody] JsonPatchDocument<SysConfigDto> patchDocument)
        {
            // 1) 安全校验：请求体不能为空
            if (patchDocument == null)
            {
                throw new ResponseException("请求体不能为空");
            }

            // 2) 读取当前系统配置（从数据库主库/写库读取，确保拿到可更新的最新数据）
            //    QueryByTypeAsync(ConfigType.SysConfig, WriteRoRead.Write) 会按类型加载 SysConfig 记录，
            //    其中 model.JsonData 为数据库里存储的 JSON 字符串（完整配置）。
            var model = await _configService.QueryByTypeAsync(ConfigType.SysConfig, WriteRoRead.Write)
                ?? throw new ResponseException("系统配置不存在或已删除。");

            // 3) 反序列化为 DTO 的“可变副本”
            //    将 JSON 文本转为强类型 SysConfigDto 对象，后续所有补丁都应用在这个内存对象上。
            var dto = JsonHelper.ToJson<SysConfigDto>(model.JsonData);
            if (dto == null)
            {
                throw new ResponseException("系统配置数据损坏，无法解析。");
            }

            // 4) 应用 JSON Patch 到 DTO
            //    patchDocument 来自 Microsoft.AspNetCore.JsonPatch（底层依赖 Newtonsoft.Json）。
            //    - 按顺序执行每个 op（这里我们仅使用 replace）：
            //        op: "replace"  path: "/webName"  value: "新名称"
            //      对应执行：dto.WebName = "新名称"
            //    - path 是以 / 开头的 JSON Pointer，需与 DTO 属性名匹配（大小写敏感）。
            //    - 如果路径不存在、类型不匹配、或 op 非法，ApplyTo 会把错误写入 ModelState。
            patchDocument.ApplyTo(dto, ModelState);

            // 5) 对“已变更后的 DTO”做一次完整对象级校验
            //    TryValidateModel 会触发 MVC 的对象验证管线（IObjectModelValidator）：
            //    - 读取 DTO 上的 DataAnnotations（必填、范围、正则等）
            //    - 若你集成了 FluentValidation，也会在这里触发规则
            //    - 所有验证错误会写入 ModelState
            //    这样可以保证“局部修改后，整体对象仍满足所有约束”
            if (!TryValidateModel(dto))
            {
                // 将 ModelState 中的错误按标准 ProblemDetails 返回给前端
                return ValidationProblem(ModelState);
            }

            // 6) 验证通过：把修改后的 DTO 序列化回 JSON，并持久化到数据库
            model.JsonData = JsonHelper.GetJson(dto);
            var result = await _configService.UpdateAsync<SysConfig>(model);
            if (!result)
            {
                throw new ResponseException("保存过程中发生错误。");
            }

            // 7) 语义正确的响应：204 No Content 表示“更新成功但无返回体”
            return NoContent();
        }

        /// <summary>
        /// 修改会员配置
        /// 示例：/admin/setting/memberconfig
        /// </summary>
        [HttpPut("memberconfig")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        [PermissionAuthorize(Permissions.Member.Setting.Edit)]
        public async Task<IActionResult> Update([FromBody] MemberConfigDto modelDto)
        {
            var model = await _configService.QueryByTypeAsync(ConfigType.MemberConfig, WriteRoRead.Write)
                ?? throw new ResponseException($"会员配置不存在或已删除");

            model.JsonData = JsonHelper.GetJson(modelDto);
            var result = await _configService.UpdateAsync<SysConfig>(model);
            if (!result)
            {
                //抛出自定义异常错误
                throw new ResponseException("保存过程中发生错误。");
            }
            return NoContent();
        }

        /// <summary>
        /// 获取系统管理配置(缓存)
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
        #endregion

        #region 前台调用接口============================
        /// <summary>
        /// 获取系统基本配置(缓存)
        /// 示例：/client/setting/sysconfig
        /// </summary>
        [HttpGet("/client/setting/{type}")]
        [Obsolete("请使用 ConfigController 相关接口替代")]
        public async Task<IActionResult> ClientGetSysConfig([FromRoute] ConfigType type)
        {
            var configType = type;
            if (type == ConfigType.UploadConfig)
            {
                configType = ConfigType.SysConfig;
            }

            var model = await _configService.QueryByTypeAsync(configType.ToString(), configType)
                ?? throw new ResponseException($"找不到{type}配置返回类型");

            switch (type)
            {
                case ConfigType.SysConfig:
                    return Ok(JsonHelper.ToJson<SysConfigClientDto>(model.JsonData));
                case ConfigType.UploadConfig:
                    var sysConfig = JsonHelper.ToJson<SysConfigDto>(model.JsonData);
                    var uploadConfig = _mapper.Map<UploadConfigDto>(sysConfig);
                    return Ok(uploadConfig);
                case ConfigType.MemberConfig:
                    return Ok(JsonHelper.ToJson<MemberConfigDto>(model.JsonData));
                default:
                    throw new ResponseException($"找不到{type}配置返回类型");
            }
        }
        #endregion
    }
}
