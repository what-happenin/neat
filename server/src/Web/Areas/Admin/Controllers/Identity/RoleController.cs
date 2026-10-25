using Web.Filters;
using Core.Extensions;
using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Contracts.Modules.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 管理角色
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/identity/roles")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class RoleController(IRoleService RoleService, IMenuService MenuService, ITextProvider textProvider) : ControllerBase
    {
        private readonly IRoleService _RoleService = RoleService;
        private readonly IMenuService _MenuService = MenuService;
        private readonly ITextProvider _textProvider = textProvider;

        #region 管理员调用接口==========================


        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.Identity.Role.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //查询数据库获取实体
            var model = await _RoleService.QueryAsync(x => x.Id == id);
            //根据字段进行塑形
            var result = model.ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取指定数量列表
        /// 示例：/admin/manager/role/view/10
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.Identity.Role.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] RoleParameter searchParam)
        {
            // Limit override
            searchParam.Limit = top;

            //获取数据库列表
            var list = await _RoleService.GetListAsync(searchParam);

            //根据字段进行塑形
            var resultDto = list.ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager/role?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.Identity.Role.View)]
        public async Task<IActionResult> GetList([FromQuery] RoleParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _RoleService.GetPageAsync(pageParam, searchParam);

            // x-pagination 响应头
            var paginationMetadata = new
            {
                totalCount = page.TotalCount,
                pageSize = page.PageSize,
                pageIndex = page.PageIndex,
                totalPages = page.TotalPages
            };
            Response.Headers.Append("x-pagination", paginationMetadata.SerializeJson());

            return Ok(page.Items);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/manager/role
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Identity.Role.Add)]
        public async Task<IActionResult> Add([FromBody] RolesEditDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            var result = await _RoleService.AddAsync(modelDto);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.Identity.Role.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] RolesEditDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            await _RoleService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.Identity.Role.Edit)]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] JsonPatchDocument<RolesEditDto> patchDoc)
        {
            if (patchDoc == null)
            {
                throw new ResponseException(_textProvider.Get("Identity.Role.ParameterRequired"));
            }
            await _RoleService.PatchAsync(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.Identity.Role.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _RoleService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除记录
        /// 示例：/admin/manager/role?ids=1,2,3
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.Identity.Role.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new ResponseException(_textProvider.Get("Identity.Role.SelectRecordsToDelete"));
            }

            await _RoleService.DeleteAsync(x => ids.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 根据ID获取菜单授权树（M2：修复硬编码 0，按角色返回已选权限）
        /// 示例：/admin/manager/role/menu-tree/3
        /// </summary>
        [HttpGet("menu-tree/{roleId:int}")]
        [PermissionAuthorize(Permissions.Identity.Role.View)]
        public async Task<IActionResult> GetNavigation([FromRoute] int roleId)
        {
            //查询数据库获取实体
            var result = await _MenuService.QueryListByRoleIdAsync(roleId);
            if (result == null)
            {
                throw new ResponseException(_textProvider.Get("Identity.Menu.NavigationNotFound"));
            }
            return Ok(result);
        }

        /// <summary>
        /// 获取角色授权信息 (DataScope + Menu Permissions)
        /// </summary>
        /// <remarks>
        /// 获取角色的数据范围和已分配的菜单/API权限点。
        /// 需要 ManagerRole.View 权限。
        /// </remarks>
        [HttpGet("{id}/authorize")]
        [PermissionAuthorize(Permissions.Identity.Role.View)]
        public async Task<IActionResult> GetAuthorize([FromRoute] int id)
        {
            var result = await _RoleService.GetAuthorizeAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 保存角色授权信息
        /// </summary>
        /// <remarks>
        /// 更新角色的数据范围和菜单/API权限点。
        /// 需要 ManagerRole.Edit 权限。
        /// </remarks>
        [HttpPut("{id}/authorize")]
        [PermissionAuthorize(Permissions.Identity.Role.Edit)] // 授权通常属于编辑权限
        public async Task<IActionResult> SaveAuthorize([FromRoute] int id, [FromBody] RoleAuthorizeDto dto)
        {
            if (id != dto.RoleId)
            {
                throw new ResponseException(_textProvider.Get("Identity.Role.IdMismatch"));
            }
            await _RoleService.SaveAuthorizeAsync(dto);
            return NoContent();
        }
        #endregion
    }
}
