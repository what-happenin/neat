using AutoMapper;
using Web.Filters;
using Core.Enums;
using Core.Extensions;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;

namespace Web.Areas.Admin.Controllers.Manager
{
    /// <summary>
    /// 后台导航菜单 - 管理端维护接口与当前登录账号的菜单树
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/manager/manager-menus")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class ManagerMenuController(IManagerMenuService managerMenuService, IUserService userService, IMapper mapper) : ControllerBase
    {
        private readonly IManagerMenuService _managerMenuService = managerMenuService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 获取导航树目录列表
        /// 示例：/admin/manager/menu
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Menu.View)]
        public async Task<IActionResult> GetList([FromQuery] ManagerMenuParameter param)
        {
            EnsureFieldsValid(param);
            var tree = await _managerMenuService.QueryListAsync(param);
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>
        /// 按 ID 取单个菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpGet("{navId}")]
        [PermissionAuthorize(Permissions.System.Menu.View)]
        public async Task<IActionResult> GetById([FromRoute] int navId, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireMenuAsync(navId, $"数据{navId}不存在或已删除");
            return Ok(_mapper.Map<ManagerMenusDto>(model).ShapeData(param.Fields));
        }

        /// <summary>
        /// 新增一条菜单
        /// 示例：/admin/manager/menu
        /// </summary>
        [HttpPost]
        [PermissionAuthorize("system:menu:add")]
        public async Task<IActionResult> Add([FromBody] ManagerMenusEditDto modelDto)
        {
            await EnsureIdentifierAvailableAsync(modelDto.Name);
            var model = _mapper.Map<ManagerMenus>(modelDto);
            // 审计字段由模型层负责时间，创建人取当前登录账号
            model.CreatedBy = _userService.GetUserName();
            model.CreatedTime = DateTime.Now;
            var saved = await _managerMenuService.AddAsync(model);
            return Ok(_mapper.Map<ManagerMenusDto>(saved));
        }

        /// <summary>
        /// 整体更新一条菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpPut("{navId}")]
        [PermissionAuthorize(Permissions.System.Menu.Edit)]
        public async Task<IActionResult> Update([FromRoute] int navId, [FromBody] ManagerMenusEditDto modelDto)
        {
            var model = await RequireMenuAsync(navId, "数据不存在或已删除");
            _mapper.Map(modelDto, model);
            // 交由服务层处理标识唯一性与路径级联
            await _managerMenuService.UpdateAsync(model);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条菜单
        /// 示例：/admin/manager/menu/1
        /// Body：[{"op":"replace","path":"/name","value":"new-name"}]
        /// </summary>
        [HttpPatch("{navId}")]
        [PermissionAuthorize(Permissions.System.Menu.Edit)]
        public async Task<IActionResult> Patch([FromRoute] int navId, [FromBody] JsonPatchDocument<ManagerMenusEditDto> patchDocument)
        {
            var model = await RequireMenuAsync(navId, $"数据[{navId}]不存在或已删除");

            var patched = _mapper.Map<ManagerMenusEditDto>(model);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }
            _mapper.Map(patched, model);
            await _managerMenuService.UpdateAsync(model);
            return Ok();
        }

        /// <summary>
        /// 删除一条菜单
        /// 示例：/admin/manager/menu/1
        /// </summary>
        [HttpDelete("{navId}")]
        [PermissionAuthorize(Permissions.System.Menu.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int navId)
        {
            await RequireMenuAsync(navId, $"数据[{navId}]不存在或已删除");
            await _managerMenuService.DeleteAsync(x => x.Id == navId);
            return NoContent();
        }

        /// <summary>
        /// 批量删除菜单（级联清理子菜单）
        /// 示例：/admin/manager/menu?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Menu.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            var menuIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException("传输参数不符合规范");
            await _managerMenuService.DeleteAsync(x => menuIds.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 当前账号：获取自己有权限的导航树
        /// 示例：/account/manager/menu
        /// </summary>
        [HttpGet("/account/manager/menu")]
        [Authorize]
        public async Task<IActionResult> GetNavList([FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var tree = await _managerMenuService.QueryListAsync();
            return Ok(tree.AsEnumerable().ShapeData(param.Fields));
        }

        /// <summary>按 ID 取菜单，缺失时给出调用方指定的提示</summary>
        private async Task<ManagerMenus> RequireMenuAsync(int navId, string message)
            => await _managerMenuService.GetAsync(navId) ?? throw new ResponseException(message);

        /// <summary>菜单标识（Code）不允许重复</summary>
        private async Task EnsureIdentifierAvailableAsync(string? name)
        {
            var identifier = (name ?? string.Empty).ToLower();
            if (await _managerMenuService.ExistsAsync<ManagerMenus>(x => x.Code != null && x.Code.ToLower() == identifier))
            {
                throw new ResponseException($"菜单名称[{name}]已存在，请更换后重试", ErrorCode.RepeatField);
            }
        }

        private static void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<ManagerMenusDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
        }
    }
}
