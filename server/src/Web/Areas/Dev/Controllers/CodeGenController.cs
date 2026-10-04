using Microsoft.AspNetCore.Mvc;
using Services.Dev;
using Domain.Dtos.Dev;

namespace Web.Controllers.Dev
{
    /// <summary>
    /// 代码生成器控制器
    /// </summary>
    [Area("Dev")]
    [Route("api/dev/[controller]")]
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
        public IActionResult GetEntities()
        {
            var entities = _codeGenService.GetEntities();
            return Ok(entities);
        }

        /// <summary>
        /// 预览代码生成
        /// </summary>
        [HttpPost("preview")]
        public IActionResult Preview([FromBody] CodeGenConfigDto config)
        {
            var result = _codeGenService.Preview(config);
            return Ok(result);
        }

        /// <summary>
        /// 执行代码生成
        /// </summary>
        [HttpPost("generate")]
        public IActionResult Generate([FromBody] CodeGenConfigDto config)
        {
            _codeGenService.Generate(config);
            return Ok();
        }
    }
}
