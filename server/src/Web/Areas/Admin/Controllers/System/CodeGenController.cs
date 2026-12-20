using Microsoft.AspNetCore.Mvc;
using Web.Filters;
using Core.Constants;
using Domain.Dtos.System;
using Contracts;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 代码生成器控制器
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/code-gen")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class CodeGenController : ControllerBase
    {
        private readonly ICodeGenService _codeGenService;

        public CodeGenController(ICodeGenService codeGenService)
        {
            _codeGenService = codeGenService;
        }

        /// <summary>
        /// 获取所有实体列表
        /// </summary>
        [HttpGet("entities")]
        [PermissionAuthorize(Permissions.System.DevTool.View)]
        public IActionResult GetEntities()
        {
            var entities = _codeGenService.GetEntities();
            return Ok(entities);
        }

        /// <summary>
        /// 获取某实体的表级元数据（字段配置），供前端字段配置预览
        /// </summary>
        [HttpPost("table-meta")]
        [PermissionAuthorize(Permissions.System.DevTool.View)]
        public IActionResult GetTableMeta([FromBody] CodeGenConfigDto config)
        {
            var meta = _codeGenService.GetTableMeta(config);
            return Ok(meta);
        }

        /// <summary>
        /// 预览代码生成（只读：仅拼装内容返回，不写文件）
        /// </summary>
        [HttpPost("preview")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public IActionResult Preview([FromBody] CodeGenConfigDto config)
        {
            var result = _codeGenService.Preview(config);
            return Ok(result);
        }

        /// <summary>
        /// 执行代码生成（写文件，需单独的 execute 权限）
        /// </summary>
        [HttpPost("generate")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGenExecute)]
        public async Task<IActionResult> Generate([FromBody] CodeGenConfigDto config)
        {
            _codeGenService.Generate(config);

            // 生成成功后刷新配置的累计次数与最近生成时间（失败不影响生成成功返回）
            try
            {
                await _codeGenService.BumpGenerateCountAsync(config.EntityName);
            }
            catch
            {
                // 计数刷新失败不阻断主流程（生成已落盘）
            }

            return Ok();
        }

        /// <summary>
        /// 按当前配置打包下载生成代码（zip，不落盘）
        /// </summary>
        [HttpPost("download")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public IActionResult Download([FromBody] CodeGenConfigDto config)
        {
            var bytes = _codeGenService.BuildCodeZip(config);

            var feature = string.IsNullOrWhiteSpace(config.FeatureName) ? config.EntityName : config.FeatureName;
            var entity = string.IsNullOrWhiteSpace(config.EntityName) ? "code" : config.EntityName;
            var fileName = $"{feature}-{entity}-gencode-{DateTime.Now:yyyyMMddHHmmss}.zip";

            return File(bytes, "application/zip", fileName);
        }

        // ==================== 配置持久化 ====================

        /// <summary>
        /// 获取已保存的实体生成配置列表
        /// </summary>
        [HttpGet("configs")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public async Task<IActionResult> GetConfigs()
        {
            return Ok(await _codeGenService.GetConfigsAsync());
        }

        /// <summary>
        /// 按实体名获取单条配置
        /// </summary>
        [HttpGet("config/{entityName}")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public async Task<IActionResult> GetConfig(string entityName)
        {
            var config = await _codeGenService.GetConfigAsync(entityName);
            return config == null ? NotFound() : Ok(config);
        }

        /// <summary>
        /// 保存/更新配置（upsert：实体名已存在则覆盖，不存在则插入）
        /// </summary>
        [HttpPut("config")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public async Task<IActionResult> SaveConfig([FromBody] CodeGenConfigDto config)
        {
            var saved = await _codeGenService.SaveConfigAsync(config);
            return Ok(saved);
        }

        /// <summary>
        /// 按实体名删除配置
        /// </summary>
        [HttpDelete("config/{entityName}")]
        [PermissionAuthorize(Permissions.System.DevTool.CodeGen)]
        public async Task<IActionResult> DeleteConfig(string entityName)
        {
            await _codeGenService.DeleteConfigAsync(entityName);
            return Ok();
        }
    }
}
