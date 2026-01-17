using AutoMapper;
using API.Filters;
using Common.Enums;
using Common.Extensions;
using Common.Helpers;
using Common.Exceptions;
using IServices;
using Model.Entities;
using Model.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Common.Constants;

namespace API.Controllers.System
{
    /// <summary>
    /// 站点菜单
    /// </summary>
    [Route("admin/site/menu")]
    [Route("api/system/site-menus")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class SiteMenuController(ISiteMenuService siteMenuService, IUserService userService, IMapper mapper) : ControllerBase
    {
        private readonly ISiteMenuService _siteMenuService = siteMenuService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;

        #region 管理员调用接口==========================
        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/site/menu/1
        /// </summary>
        [HttpGet("{id}")]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.View)]
        public async Task<IActionResult> GetById([FromRoute] long id, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<SiteMenusDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            var model = await _siteMenuService.QueryAsync<SiteMenus>(x => x.Id == id, null, WriteRoRead.Write);
            if (model == null)
            {
                throw new ResponseException($"数据[{id}]不存在或已删除");
            }
            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var result = _mapper.Map<SiteMenusDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取树目录列表
        /// 示例：/admin/site/menu/tree
        /// </summary>
        [HttpGet("tree")]
        [PermissionAuthorize(Permissions.System.SiteMenu.View)]
        public async Task<IActionResult> GetTree([FromQuery] string? keyword, [FromQuery] bool? isActive, [FromQuery] long? parentId)
        {
            var tree = await _siteMenuService.GetTreeAsync(keyword, isActive, parentId);
            return Ok(tree);
        }

        /// <summary>
        /// 获取轻量级选项树（用于下拉选择器）
        /// </summary>
        [HttpGet("options")]
        public async Task<IActionResult> GetOptions([FromQuery] string? keyword, [FromQuery] long? parentId, [FromQuery] bool? isActive, [FromQuery] int limit = 500)
        {
            var options = await _siteMenuService.GetOptionsAsync(keyword, parentId, isActive, limit);
            return Ok(options);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/site/menu
        /// </summary>
        [HttpPost]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.Add)]
        public async Task<IActionResult> Add([FromBody] SiteMenusEditDto modelDto)
        {
            //写入数据库
            var model = await _siteMenuService.AddAsync(modelDto);
            //映射成DTO再返回，否则出错
            var result = _mapper.Map<SiteMenusDto>(model);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/site/menu/1
        /// </summary>
        [HttpPut("{id}")]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.Edit)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] SiteMenusEditDto modelDto)
        {
            await _siteMenuService.UpdateAsync(id, modelDto);
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/site/menu/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{id}")]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.Edit)]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] JsonPatchDocument<SiteMenusEditDto> patchDocument)
        {
            var model = await _siteMenuService.QueryAsync<SiteMenus>(x => x.Id == id, null, WriteRoRead.Write)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            var modelToPatch = _mapper.Map<SiteMenusEditDto>(model);
            patchDocument.ApplyTo(modelToPatch, ModelState);
            //验证数据是否合法
            if (!TryValidateModel(modelToPatch))
            {
                return ValidationProblem(ModelState);
            }
            
            await _siteMenuService.UpdateAsync(id, modelToPatch);

            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/site/menu/1
        /// </summary>
        [HttpDelete("{id}")]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.Delete)]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            if (!await _siteMenuService.ExistsAsync<SiteMenus>(x => x.Id == id))
            {
                throw new ResponseException($"数据[{id}]不存在或已删除");
            }
            var result = await _siteMenuService.DeleteAsync(x => x.Id == id);

            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/site/menu?ids=1,2,3
        /// </summary>
        [HttpDelete]
        
        [PermissionAuthorize(Permissions.System.SiteMenu.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (Ids == null)
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var arrIds = Ids.ToIEnumerable<long>();
            if (arrIds == null)
            {
                throw new ResponseException("传输参数不符合规范");
            }
            //执行批量删除操作
            await _siteMenuService.DeleteAsync(x => arrIds.Contains(x.Id));

            return NoContent();
        }
        #endregion

        #region 前台调用接口============================
        /// <summary>
        /// 获取树目录列表
        /// 示例：/client/site/menu/1
        /// </summary>
        [HttpGet("/client/site/menu/{parentId}")]
        public async Task<IActionResult> ClientGetList([FromRoute] long parentId, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<SiteMenusDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            
            //获取缓存Key
            var cacheKey = $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";
            //获取数据库列表
            var resultFrom = await _siteMenuService.GetTreeAsync(cacheKey, parentId);
            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var resultDto = resultFrom.AsEnumerable().ShapeData(param.Fields);
            //返回成功200
            return Ok(resultDto);
        }
        #endregion
    }
}
