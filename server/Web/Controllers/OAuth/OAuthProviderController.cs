using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Constants;

namespace Web.Controllers.OAuth
{
    /// <summary>
    /// 授权登录
    /// </summary>
    [Route("admin/site/oauth")]
    [Route("api/system/site-oauths")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class OAuthProviderController(IOAuthProviderService oAuthService, IUserService userService, IMapper mapper) : ControllerBase
    {
        private readonly IOAuthProviderService _oAuthService = oAuthService;
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;

        #region 管理员调用接口==========================
        /// <summary>
        /// 根据ID获取数据
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpGet("{id}")]

        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            //检测参数是否合法
            if (!param.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //查询数据库获取实体
            var model = await _oAuthService.QueryAsync<OAuthProviders>(x => x.Id == id, query => query.Include(o => o.Site))
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var result = _mapper.Map<OAuthProvidersDto>(model).ShapeData(param.Fields);
            return Ok(result);
        }

        /// <summary>
        /// 获取指定数量列表
        /// 示例：/admin/site/oauth/view/10
        /// </summary>
        [HttpGet("view/{top}")]

        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
            //获取数据库列表
            var resultFrom = await _oAuthService.QueryListAsync<OAuthProviders>(top,
                x => string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword)),
                query => query.Include(o => o.Site),
                searchParam.OrderBy ?? "SortId,Id");

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var resultDto = _mapper.Map<IEnumerable<OAuthProvidersDto>>(resultFrom).ShapeData(searchParam.Fields);
            //返回成功200
            return Ok(resultDto);
        }

        /// <summary>
        /// 获取分页列表
        /// 示例：/admin/site/oauth?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]

        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }

            //获取数据列表
            var list = await _oAuthService.QueryPageAsync<OAuthProviders>(
                pageParam.PageSize,
                pageParam.PageIndex,
                x => string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword)),
                query => query.Include(o => o.Site),
                searchParam.OrderBy ?? "SortId,Id");

            //x-pagination
            var paginationMetadata = new
            {
                totalCount = list.TotalCount,
                pageSize = list.PageSize,
                pageIndex = list.PageIndex,
                totalPages = list.TotalPages
            };
            Response.Headers.Append("x-pagination", JsonHelper.ToJson(paginationMetadata));

            //映射成DTO
            var resultDto = _mapper.Map<IEnumerable<OAuthProvidersDto>>(list.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 添加一条记录
        /// 示例：/admin/site/oauth/
        /// </summary>
        [HttpPost]

        [PermissionAuthorize(Permissions.System.OAuth.Add)]
        public async Task<IActionResult> Add([FromBody] OAuthProvidersEditDto modelDto)
        {
            //映射成实体
            var model = _mapper.Map<OAuthProviders>(modelDto);
            //获取当前用户名
            model.AddBy = _userService.GetUserName();
            model.AddTime = DateTime.Now;
            //写入数据库
            await _oAuthService.AddAsync(model);
            //映射成DTO再返回，否则出错
            var result = _mapper.Map<OAuthProvidersDto>(model);
            return Ok(result);
        }

        /// <summary>
        /// 修改一条记录
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpPut("{id}")]

        [PermissionAuthorize(Permissions.System.OAuth.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] OAuthProvidersEditDto modelDto)
        {
            //查找记录
            var model = await _oAuthService.QueryAsync<OAuthProviders>(x => x.Id == id, null)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelDto, model);
            var result = await _oAuthService.SaveAsync();

            //由于没有调用方法，手动清空缓存
            if (result)
            {
                await _oAuthService.RemoveCacheAsync<OAuthProviders>(true);
            }

            return NoContent();
        }

        /// <summary>
        /// 局部更新一条记录
        /// 示例：/admin/site/oauth/1
        /// Body：[{"op":"replace","path":"/title","value":"new title"}]
        /// </summary>
        [HttpPatch("{id}")]

        [PermissionAuthorize(Permissions.System.OAuth.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<OAuthProvidersEditDto> patchDocument)
        {
            var model = await _oAuthService.QueryAsync<OAuthProviders>(x => x.Id == id, null)
                ?? throw new ResponseException($"数据[{id}]不存在或已删除");

            var modelToPatch = _mapper.Map<OAuthProvidersEditDto>(model);
            patchDocument.ApplyTo(modelToPatch, ModelState);
            //验证数据是否合法
            if (!TryValidateModel(modelToPatch))
            {
                return ValidationProblem(ModelState);
            }
            //更新操作AutoMapper替我们完成，只需要调用保存即可
            _mapper.Map(modelToPatch, model);
            var result = await _oAuthService.SaveAsync();

            //由于没有调用方法，手动清空缓存
            if (result)
            {
                await _oAuthService.RemoveCacheAsync<OAuthProviders>(true);
            }

            return NoContent();
        }

        /// <summary>
        /// 删除一条记录
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpDelete("{id}")]

        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!await _oAuthService.ExistsAsync<OAuthProviders>(x => x.Id == id))
            {
                throw new ResponseException($"数据[{id}]不存在或已删除");
            }
            var result = await _oAuthService.DeleteAsync<OAuthProviders>(x => x.Id == id);

            return NoContent();
        }

        /// <summary>
        /// 批量删除记录(级联数据)
        /// 示例：/admin/site/oauth?ids=1,2,3
        /// </summary>
        [HttpDelete]

        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (Ids == null)
            {
                throw new ResponseException("传输参数不可为空");
            }
            //将ID列表转换成IEnumerable
            var listIds = Ids.ToIEnumerable<int>();
            if (listIds == null)
            {
                throw new ResponseException("传输参数不符合规范");
            }
            //执行批量删除操作
            await _oAuthService.DeleteAsync<OAuthProviders>(x => listIds.Contains(x.Id));

            return NoContent();
        }
        #endregion

        #region 前台调用接口============================
        /// <summary>
        /// 获取指定数量列表(缓存)
        /// 示例：/client/site/oauth/view/10
        /// </summary>
        [HttpGet("/client/site/oauth/view/{top}")]
        public async Task<IActionResult> GetClientList([FromRoute] int top, [FromQuery] OAuthParameter searchParam)
        {
            //检测参数是否合法
            if (searchParam.OrderBy != null
                && !searchParam.OrderBy.Replace("-", "").IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }

            //将接口类型转换成IEnumerable
            var listTypes = searchParam.Types.ToIEnumerable<string>();
            //获取缓存Key
            var cacheKey = $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";
            //获取数据库列表
            var resultFrom = await _oAuthService.QueryListAsync<OAuthProviders>(cacheKey, top,
                x => x.Status == 0
                && (searchParam.SiteId < 0 || x.SiteId == searchParam.SiteId)
                && (listTypes == null || listTypes.Contains(x.Type))
                && (string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword))),
                null,
                searchParam.OrderBy ?? "SortId,Id");

            //使用AutoMapper转换成ViewModel，根据字段进行塑形
            var resultDto = _mapper.Map<IEnumerable<OAuthProvidersDto>>(resultFrom).ShapeData(searchParam.Fields);
            //返回成功200
            return Ok(resultDto);
        }
        #endregion
    }
}

