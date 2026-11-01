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
        public IActionResult Generate([FromBody] CodeGenConfigDto config)
        {
            _codeGenService.Generate(config);
            return Ok();
        }
    }
}
