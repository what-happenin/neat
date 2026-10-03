using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Domain.Enums.System;
using System.Linq.Expressions;

namespace Web.Areas.Admin.Controllers.OAuth
{
    /// <summary>
    /// 第三方开放平台配置
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/oauth/providers")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class OAuthProviderController(IOAuthProviderService oAuthService, IMapper mapper) : ControllerBase
    {
        private readonly IOAuthProviderService _oAuthService = oAuthService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 按 ID 取一条配置
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireProviderAsync(id);
            return Ok(_mapper.Map<OAuthProvidersDto>(model).ShapeData(param.Fields));
        }

        /// <summary>
        /// 取指定条数的配置列表
        /// 示例：/admin/site/oauth/view/10
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: false);
            EnsureFieldsValid(searchParam);

            var list = await _oAuthService.QueryListAsync<OAuthProviders>(top,
                BuildKeywordFilter(searchParam.Keyword),
                null,
                searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<OAuthProvidersDto>>(list).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 分页查询配置列表
        /// 示例：/admin/site/oauth?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: true);
            EnsureFieldsValid(searchParam);

            var page = await _oAuthService.QueryPageAsync<OAuthProviders>(
                pageParam.PageSize,
                pageParam.PageIndex,
                BuildKeywordFilter(searchParam.Keyword),
                null,
                searchParam.OrderBy ?? "SortOrder,Id");

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(_mapper.Map<IEnumerable<OAuthProvidersDto>>(page.Items).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 新增一条配置
        /// 示例：/admin/site/oauth/
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.OAuth.Add)]
        public async Task<IActionResult> Add([FromBody] OAuthProvidersEditDto modelDto)
        {
            var model = _mapper.Map<OAuthProviders>(modelDto);
            await _oAuthService.AddAsync(model);
            return Ok(_mapper.Map<OAuthProvidersDto>(model));
        }

        /// <summary>
        /// 整体更新一条配置
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.OAuth.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] OAuthProvidersEditDto modelDto)
        {
            var model = await RequireProviderAsync(id);
            _mapper.Map(modelDto, model);
            await SaveWithCacheClearAsync();
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条配置
        /// 示例：/admin/site/oauth/1
        /// Body：[{"op":"replace","path":"/title","value":"新标题"}]
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.OAuth.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<OAuthProvidersEditDto> patchDocument)
        {
            var model = await RequireProviderAsync(id);

            var patched = _mapper.Map<OAuthProvidersEditDto>(model);
            patchDocument.ApplyTo(patched, ModelState);
            if (!TryValidateModel(patched))
            {
                return ValidationProblem(ModelState);
            }

            _mapper.Map(patched, model);
            await SaveWithCacheClearAsync();
            return NoContent();
        }

        /// <summary>
        /// 删除一条配置
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var removed = await _oAuthService.DeleteAsync<OAuthProviders>(x => x.Id == id);
            return removed ? NoContent() : throw new ResponseException($"数据[{id}]不存在或已删除");
        }

        /// <summary>
        /// 批量删除配置（级联清理授权记录）
        /// 示例：/admin/site/oauth?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            var providerIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException("传输参数不符合规范");
            await _oAuthService.DeleteAsync<OAuthProviders>(x => providerIds.Contains(x.Id));
            return NoContent();
        }

        /// <summary>
        /// 前台：按接口类型取启用中的开放平台（带缓存）
        /// 示例：/client/site/oauth/view/10
        /// </summary>
        [HttpGet("/client/site/oauth/view/{top}")]
        public async Task<IActionResult> GetClientList([FromRoute] int top, [FromQuery] OAuthParameter searchParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: false);
            EnsureFieldsValid(searchParam);

            // 接口类型以逗号分隔传入，需先拆成集合再参与过滤
            var listTypes = searchParam.Types.ToIEnumerable<string>();
            var list = await _oAuthService.QueryListAsync<OAuthProviders>(BuildCacheKey(), top,
                x => x.Status == EnableStatus.Enabled
                     && (listTypes == null || listTypes.Contains(x.Type))
                     && (string.IsNullOrWhiteSpace(searchParam.Keyword) || (x.Title != null && x.Title.Contains(searchParam.Keyword))),
                null,
                searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<OAuthProvidersDto>>(list).ShapeData(searchParam.Fields));
        }

        private async Task<OAuthProviders> RequireProviderAsync(int id)
            => await _oAuthService.QueryAsync<OAuthProviders>(x => x.Id == id)
               ?? throw new ResponseException($"数据[{id}]不存在或已删除");

        /// <summary>提交变更并失效开放平台缓存（服务层未走带缓存的方法，需手动清理）</summary>
        private async Task SaveWithCacheClearAsync()
        {
            if (await _oAuthService.SaveAsync())
            {
                await _oAuthService.RemoveCacheAsync<OAuthProviders>(true);
            }
        }

        private static Expression<Func<OAuthProviders, bool>> BuildKeywordFilter(string? keyword)
            => x => string.IsNullOrWhiteSpace(keyword) || (x.Title != null && x.Title.Contains(keyword));

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", JsonHelper.ToJson(new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }));

        private string BuildCacheKey()
            => $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";

        private static void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
        }

        /// <summary>校验排序字段；两种列表接口沿用各自原有的横线前缀处理方式</summary>
        private static void EnsureOrderValid(BaseParameter searchParam, bool trimLeadingDashOnly)
        {
            if (searchParam.OrderBy == null)
            {
                return;
            }
            var field = trimLeadingDashOnly ? searchParam.OrderBy.TrimStart('-') : searchParam.OrderBy.Replace("-", "");
            if (!field.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
        }
    }
}
