using AutoMapper;
using Web.Filters;
using Core.Enums;
using Core.Extensions;
using Core.Exceptions;
using Contracts;
using Contracts.Foundation.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.Identity
{
    /// <summary>
    /// 后台导航菜单 - 管理端维护接口与当前登录账号的菜单树
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/identity/menus")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class MenuController(IMenuService MenuService, ICurrentUserService currentUserService, IMapper mapper, IPermissionService permissionService, ITextProvider textProvider) : ControllerBase
    {
        private readonly IMenuService _MenuService = MenuService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IMapper _mapper = mapper;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 获取导航树目录列表
        /// 示例：/admin/manager/menu
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.Identity.Menu.View)]
        public async Task<IActionResult> GetList([FromQuery] MenuParameter param)
        {
            EnsureFieldsValid(param);
            var tree = await _MenuService.QueryListAsync(param);
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>
        /// 按 ID 取单个菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpGet("{navId}")]
        [PermissionAuthorize(Permissions.Identity.Menu.View)]
        public async Task<IActionResult> GetById([FromRoute] int navId, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireMenuAsync(navId, _textProvider.Get("Identity.Menu.NotFound", navId));
            return Ok(_mapper.Map<MenusDto>(model).ShapeData(param.Fields));
        }

        /// <summary>
        /// 新增一条菜单
        /// 示例：/admin/manager/menu
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.Identity.Menu.Add)]
        public async Task<IActionResult> Add([FromBody] MenusEditDto modelDto)
        {
            await EnsureIdentifierAvailableAsync(modelDto.Name);
            var model = _mapper.Map<Menus>(modelDto);
            // 审计字段由模型层负责时间，创建人取当前登录账号
            model.CreatedBy = _currentUserService.GetUserName();
            model.CreatedTime = DateTime.Now;
            var saved = await _MenuService.AddAsync(model);
            return Ok(_mapper.Map<MenusDto>(saved));
        }

        /// <summary>
        /// 整体更新一条菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpPut("{navId}")]
        [PermissionAuthorize(Permissions.Identity.Menu.Edit)]
        public async Task<IActionResult> Update([FromRoute] int navId, [FromBody] MenusEditDto modelDto)
        {
            var model = await RequireMenuAsync(navId, _textProvider.Get("Identity.Menu.NotFound", navId));
            _mapper.Map(modelDto, model);
            // 交由服务层处理标识唯一性与路径级联
            await _MenuService.UpdateAsync(model);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条菜单
        /// 示例：/admin/manager/menu/1
        /// Body：[{"op":"replace","path":"/name","value":"new-name"}]
        /// </summary>
        [HttpPatch("{navId}")]
        [PermissionAuthorize(Permissions.Identity.Menu.Edit)]
        public async Task<IActionResult> Patch([FromRoute] int navId, [FromBody] JsonPatchDocument<MenusEditDto> patchDocument)
        {
            var model = await RequireMenuAsync(navId, _textProvider.Get("Identity.Menu.NotFound", navId));

            var patched = _mapper.Map<MenusEditDto>(model);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }
            _mapper.Map(patched, model);
            await _MenuService.UpdateAsync(model);
            return Ok();
        }

        /// <summary>
        /// 删除一条菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpDelete("{navId}")]
        [PermissionAuthorize(Permissions.Identity.Menu.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int navId)
        {
            await RequireMenuAsync(navId, _textProvider.Get("Identity.Menu.NotFound", navId));
            await _MenuService.DeleteAsync(x => x.Id == navId);
            return NoContent();
        }

        /// <summary>
        /// 批量删除菜单（级联清理子菜单）
        /// 示例：/admin/manager/menu?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.Identity.Menu.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var menuIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _MenuService.DeleteAsync(x => menuIds.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 当前账号：获取自己有权限的导航树
        /// 示例：/api/admin/identity/account/menu
        /// </summary>
        [HttpGet("/api/admin/identity/account/menu")]
        [Authorize]
        public async Task<IActionResult> GetNavList([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var tree = await _MenuService.QueryListAsync();
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>
        /// 当前账号：获取自己拥有的全部权限码数组（按钮级权限真值来源）
        /// 示例：/api/admin/identity/account/permissions
        /// </summary>
        /// <remarks>与鉴权链路同源（直接复用 <see cref="IPermissionService"/>），避免"按钮显示但接口 403"的错位。</remarks>
        [HttpGet("/api/admin/identity/account/permissions")]
        [Authorize]
        public async Task<IActionResult> GetMyPermissions()
        {
            var permissions = await _permissionService.GetPermissionsAsync(_currentUserService.GetUserId());
            return Ok(permissions);
        }

        /// <summary>
        /// 按 ID 取菜单，缺失时给出调用方指定的提示
        /// </summary>
        private async Task<Menus> RequireMenuAsync(int navId, string message)
            => await _MenuService.GetAsync(navId) ?? throw new ResponseException(message);

        /// <summary>
        /// 菜单标识（Code）不允许重复
        /// </summary>
        private async Task EnsureIdentifierAvailableAsync(string? name)
        {
            var identifier = (name ?? string.Empty).ToLower();
            if (await _MenuService.ExistsByCodeAsync(identifier))
            {
                throw new ResponseException(_textProvider.Get("Identity.Menu.NameExists", name), ErrorCode.RepeatField);
            }
        }

        private void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<MenusDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }
    }
}
