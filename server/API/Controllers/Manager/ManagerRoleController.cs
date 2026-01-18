using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Exceptions;
using IServices;
using IServices.Manager;
using Model.Entities;
using Model.Dtos;
using Model.Dtos.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Entities.System;
using Microsoft.AspNetCore.JsonPatch;
using Common.Constants;

namespace API.Controllers.Manager
{
    /// <summary>
    /// 管理角色
    /// </summary>
    [Route("admin/manager/role")]
    [Route("api/system/manager-roles")]
    [Route("api/manager/role")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class ManagerRoleController(IManagerRoleService managerRoleService, IManagerMenuService managerMenuService) : ControllerBase
    {
        private readonly IManagerRoleService _managerRoleService = managerRoleService;
        private readonly IManagerMenuService _managerMenuService = managerMenuService;

        #region 管理员调用接口==========================
        

        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.Role.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //查询数据库获取实体
            var model = await _managerRoleService.QueryAsync(x => x.Id == id, WriteRoRead.Write);
            //根据字段进行塑形
            var result = model.ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取指定数量列表
        /// 示例：/admin/manager/role/view/10
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.System.Role.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] ManagerRoleParameter searchParam)
        {
            // Limit override
            searchParam.Limit = top;

            //获取数据库列表
            var list = await _managerRoleService.GetListAsync(searchParam);

            //根据字段进行塑形
            var resultDto = list.ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/manager/role?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Role.View)]
        public async Task<IActionResult> GetList([FromQuery] ManagerRoleParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            var page = await _managerRoleService.GetPageAsync(pageParam, searchParam);

            // x-pagination 响应头
            var paginationMetadata = new
            {
                totalCount = page.TotalCount,
                pageSize = page.PageSize,
                pageIndex = page.PageIndex,
                totalPages = page.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            return Ok(page.Items);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/manager/role
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.Role.Add)]
        public async Task<IActionResult> Add([FromBody] ManagerRolesEditDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            var result = await _managerRoleService.AddAsync(modelDto);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.Role.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ManagerRolesEditDto modelDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            await _managerRoleService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.Role.Edit)]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] JsonPatchDocument<ManagerRolesEditDto> patchDoc)
        {
            if (patchDoc == null)
            {
                throw new ResponseException("请求参数不能为空");
            }
            await _managerRoleService.PatchAsync(id, patchDoc);
            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/manager/role/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.Role.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _managerRoleService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除记录
        /// 示例：/admin/manager/role?ids=1,2,3
        /// </summary>
        [HttpDelete("batch")]
        [PermissionAuthorize(Permissions.System.Role.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new ResponseException("请选择要删除的记录");
            }
            
            await _managerRoleService.DeleteAsync(x => ids.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/manager/role/menu
        /// </summary>
        [HttpGet("menu-tree")]
        [PermissionAuthorize(Permissions.System.Role.View)]
        public async Task<IActionResult> GetNavigation()
        {
            //查询数据库获取实体
            var result = await _managerMenuService.QueryListByRoleIdAsync(0, WriteRoRead.Write);
            if (result == null)
            {
                throw new ResponseException("菜单导航不存在或已删除");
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
        [PermissionAuthorize(Permissions.System.Role.View)] 
        public async Task<IActionResult> GetAuthorize([FromRoute] int id)
        {
            var result = await _managerRoleService.GetAuthorizeAsync(id);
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
        [PermissionAuthorize(Permissions.System.Role.Edit)] // 授权通常属于编辑权限
        public async Task<IActionResult> SaveAuthorize([FromRoute] int id, [FromBody] RoleAuthorizeDto dto)
        {
            if (id != dto.RoleId)
            {
                throw new ResponseException("角色ID不匹配");
            }
            await _managerRoleService.SaveAuthorizeAsync(dto);
            return NoContent();
        }
        #endregion
    }
}
