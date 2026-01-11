using Microsoft.AspNetCore.Mvc;
using IServices.System;
using Model.Dtos.System;
using API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Common.Enums;
using Common.Exceptions;
using AutoMapper;

namespace API.Controllers.System
{
    /// <summary>
    /// 组织架构管理
    /// </summary>
    [Route("api/system/[controller]")]
    [ApiController]
    [Authorize]
    public class SysOrgController(ISysOrgService sysOrgService, IMapper mapper) : ControllerBase
    {
        private readonly ISysOrgService _sysOrgService = sysOrgService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取组织树
        /// </summary>
        /// <param name="keyword">关键字查询 (名称/编码)</param>
        /// <param name="isActive">状态过滤</param>
        /// <param name="parentId">父节点过滤</param>
        /// <returns></returns>
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree([FromQuery] string? keyword, [FromQuery] bool? isActive, [FromQuery] long? parentId)
        {
            var tree = await _sysOrgService.GetTreeAsync(keyword, isActive, parentId);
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
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> GetOptions([FromQuery] string? keyword, [FromQuery] long? parentId, [FromQuery] bool? isActive, [FromQuery] int limit = 500)
        {
            var options = await _sysOrgService.GetOptionsAsync(keyword, parentId, isActive, limit);
            return Ok(options);
        }

        /// <summary>
        /// 局部更新组织 (支持 SortOrder, IsActive 等)
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<SysOrgReqDto> patchDocument)
        {
            // 1. 获取实体 (使用 QueryAsync 获取 Entity，以便 AutoMapper 准确映射)
            var entity = await _sysOrgService.QueryAsync<Model.Entities.System.SysOrg>(x => x.Id == id)
                ?? throw new ResponseException($"组织[{id}]不存在");

            // 2. 转换为 ReqDto
            var reqDto = _mapper.Map<SysOrgReqDto>(entity);

            // 3. 应用补丁
            patchDocument.ApplyTo(reqDto, ModelState);

            if (!TryValidateModel(reqDto))
            {
                return ValidationProblem(ModelState);
            }

            // 4. 调用 UpdateAsync 执行更新 (复用 Service 中的树形维护逻辑)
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
