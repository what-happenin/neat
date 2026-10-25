using Microsoft.AspNetCore.Mvc;
using Contracts.Modules.Identity;
using Microsoft.AspNetCore.Authorization;
using Core.Exceptions;
using AutoMapper;
using Web.Filters;
using Core.Constants;
using Domain.Dtos.Identity;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 组织架构管理
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/identity/org")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class OrgController(IOrgService OrgService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IOrgService _OrgService = OrgService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 获取组织树
        /// </summary>
        /// <param name="keyword">关键字查询 (名称/编码)</param>
        /// <param name="isActive">状态过滤</param>
        /// <param name="parentId">父节点过滤</param>
        /// <returns></returns>
        [HttpGet("tree")]
        [PermissionAuthorize(Permissions.Identity.Org.View)]
        public async Task<IActionResult> GetTree([FromQuery] string? keyword, [FromQuery] bool? isActive, [FromQuery] long? parentId)
        {
            var tree = await _OrgService.GetTreeAsync(keyword, isActive, parentId);
            return Ok(tree);
        }

        /// <summary>
        /// 获取单个组织详情
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.Identity.Org.View)]
        public async Task<IActionResult> Get(long id)
        {
            var data = await _OrgService.GetAsync(id);
            return Ok(data);
        }

        /// <summary>
        /// 创建组织
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Identity.Org.Add)]
        public async Task<IActionResult> Create([FromBody] OrgReqDto reqDto)
        {
            var result = await _OrgService.AddAsync(reqDto);
            return Ok(result);
        }

        /// <summary>
        /// 更新组织
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.Identity.Org.Edit)]
        public async Task<IActionResult> Update(long id, [FromBody] OrgReqDto reqDto)
        {
            var result = await _OrgService.UpdateAsync(id, reqDto);
            return Ok(result);
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        [HttpGet("options")]
        [PermissionAuthorize(Permissions.Identity.Org.View)]
        public async Task<IActionResult> GetOptions([FromQuery] string? keyword, [FromQuery] long? parentId, [FromQuery] bool? isActive, [FromQuery] int limit = 500)
        {
            var options = await _OrgService.GetOptionsAsync(keyword, parentId, isActive, limit);
            return Ok(options);
        }

        /// <summary>
        /// 局部更新组织 (支持 SortOrder, IsActive 等)
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.Identity.Org.Edit)]
        public async Task<IActionResult> Patch([FromRoute] long id, [FromBody] Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<OrgReqDto> patchDocument)
        {
            // 1. 获取实体 (使用 QueryAsync 获取 Entity，以便 AutoMapper 准确映射)
            var entity = await _OrgService.GetEntityAsync(id)
                ?? throw new ResponseException(_textProvider.Get("Identity.Org.NotFound", id));

            // 2. 转换为 ReqDto
            var reqDto = _mapper.Map<OrgReqDto>(entity);

            // 3. 应用补丁
            patchDocument.ApplyTo(reqDto, ModelState);

            if (!TryValidateModel(reqDto))
            {
                return ValidationProblem(ModelState);
            }

            // 4. 调用 UpdateAsync 执行更新 (复用 Service 中的树形维护逻辑)
            var result = await _OrgService.UpdateAsync(id, reqDto);
            return Ok(result);
        }

        /// <summary>
        /// 删除组织
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.Identity.Org.Delete)]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _OrgService.DeleteAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 读取用户当前的附属组织归属（第 2 批打通 UserOrg 空壳）
        /// </summary>
        [HttpGet("user-orgs/{userId:int}")]
        [PermissionAuthorize(Permissions.Identity.Org.View)]
        public async Task<IActionResult> GetUserOrgs([FromRoute] int userId)
        {
            var orgIds = await _OrgService.GetUserOrgsAsync(userId);
            return Ok(orgIds);
        }

        /// <summary>
        /// 覆盖式设置用户的附属组织归属（第 2 批打通 UserOrg 空壳，仅写附属组织 SecondaryOrgIds）
        /// </summary>
        [HttpPut("user-orgs")]
        [PermissionAuthorize(Permissions.Identity.Org.Edit)]
        public async Task<IActionResult> SetUserOrgs([FromBody] UserOrgSetDto dto)
        {
            await _OrgService.SetUserOrgsAsync(dto.UserId, dto.SecondaryOrgIds);
            return NoContent();
        }
    }
}



