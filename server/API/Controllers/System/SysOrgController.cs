using Microsoft.AspNetCore.Mvc;
using IServices.System;
using Model.Dtos.System;
using API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Common.Enums;

namespace API.Controllers.System
{
    /// <summary>
    /// 组织架构管理
    /// </summary>
    [Route("api/system/[controller]")]
    [ApiController]
    [Authorize]
    public class SysOrgController(ISysOrgService sysOrgService) : ControllerBase
    {
        private readonly ISysOrgService _sysOrgService = sysOrgService;

        /// <summary>
        /// 获取组织树
        /// </summary>
        /// <param name="keyword">关键字查询 (名称/编码)</param>
        /// <param name="isActive">状态过滤</param>
        /// <returns></returns>
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree([FromQuery] string? keyword, [FromQuery] bool? isActive)
        {
            var tree = await _sysOrgService.GetTreeAsync(keyword, isActive);
            return Ok(tree);
        }

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var data = await _sysOrgService.GetAsync(id);
            return Ok(data);
        }

        /// <summary>
        /// 创建组织
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SysOrgReqDto reqDto)
        {
            var result = await _sysOrgService.AddAsync(reqDto);
            return Ok(result);
        }

        /// <summary>
        /// 更新组织
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] SysOrgReqDto reqDto)
        {
            var result = await _sysOrgService.UpdateAsync(id, reqDto);
            return Ok(result);
        }

        /// <summary>
        /// 删除组织
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _sysOrgService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
