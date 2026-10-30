using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Web.Filters;
using Core.Extensions;
using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Domain.Enums.System;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.OAuth
{
    /// <summary>
    /// 第三方开放平台配置
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/oauth/providers")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class OAuthProviderController(IOAuthProviderService oAuthService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IOAuthProviderService _oAuthService = oAuthService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 密钥掩码：列表/详情不返回明文，前端未修改时不回传
        /// </summary>
        private const string SecretMask = "******";

        private static string? MaskSecret(string? secret)
            => string.IsNullOrEmpty(secret) ? secret : SecretMask;

        /// <summary>
        /// 按 ID 取一条配置
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.OAuth.Provider.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequireProviderAsync(id);
            var dto = _mapper.Map<OAuthProvidersDto>(model);
            dto.ClientSecret = MaskSecret(dto.ClientSecret);
            return Ok(dto.ShapeData(param.Fields));
        }

        /// <summary>
        /// 取指定条数的配置列表
        /// 示例：/admin/site/oauth/view/10
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.OAuth.Provider.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: false);
            EnsureFieldsValid(searchParam);

            var list = await _oAuthService.GetListAsync(searchParam.Keyword, top, searchParam.OrderBy ?? "SortOrder,Id");
            // 声明为 IEnumerable：ShapeData 靠反射取属性，传 List 会命中索引器而报参数数不匹配
            IEnumerable<OAuthProvidersDto> dtos = _mapper.Map<List<OAuthProvidersDto>>(list);
            foreach (var dto in dtos)
            {
                dto.ClientSecret = MaskSecret(dto.ClientSecret);
            }
            return Ok(dtos.ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 分页查询配置列表
        /// 示例：/admin/site/oauth?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.OAuth.Provider.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: true);
            EnsureFieldsValid(searchParam);

            var page = await _oAuthService.GetPageAsync(pageParam, searchParam.Keyword, searchParam.OrderBy ?? "SortOrder,Id");

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            IEnumerable<OAuthProvidersDto> dtos = _mapper.Map<List<OAuthProvidersDto>>(page.Items);
            foreach (var dto in dtos)
            {
                dto.ClientSecret = MaskSecret(dto.ClientSecret);
            }
            return Ok(dtos.ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 新增一条配置
        /// 示例：/admin/site/oauth/
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.OAuth.Provider.Add)]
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
        [PermissionAuthorize(Permissions.OAuth.Provider.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] OAuthProvidersEditDto modelDto)
        {
            var model = await RequireProviderAsync(id);
            var originalSecret = model.ClientSecret;
            _mapper.Map(modelDto, model);

            // 密钥脱敏/空值语义：列表/详情只返回掩码，前端不改时不回传 → 保留原值
            if (string.IsNullOrWhiteSpace(modelDto.ClientSecret) || modelDto.ClientSecret == SecretMask)
            {
                model.ClientSecret = originalSecret;
            }

            await _oAuthService.SaveWithCacheAsync();
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条配置
        /// 示例：/admin/site/oauth/1
        /// Body：[{"op":"replace","path":"/title","value":"新标题"}]
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.OAuth.Provider.Edit)]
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
            await _oAuthService.SaveWithCacheAsync();
            return NoContent();
        }

        /// <summary>
        /// 删除一条配置
        /// 示例：/admin/site/oauth/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.OAuth.Provider.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var removed = await _oAuthService.DeleteAsync(id);
            return removed ? NoContent() : throw new ResponseException(_textProvider.Get("System.OAuthProvider.NotFound", id));
        }

        /// <summary>
        /// 批量删除配置（级联清理授权记录）
        /// 示例：/admin/site/oauth?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.OAuth.Provider.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var providerIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _oAuthService.DeleteByIdsAsync(providerIds);
            return NoContent();
        }

        /// <summary>
        /// 前台：按接口类型取启用中的开放平台（带缓存）
        /// 示例：/client/site/oauth/view/10
        /// </summary>
        [HttpGet("/client/site/oauth/view/{top}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClientList([FromRoute] int top, [FromQuery] OAuthParameter searchParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: false);
            EnsureFieldsValid(searchParam);

            // 接口类型以逗号分隔传入，需先拆成集合再参与过滤
            var listTypes = searchParam.Types.ToIEnumerable<string>();
            var list = await _oAuthService.GetClientListAsync(BuildCacheKey(), top, listTypes, searchParam.Keyword, searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<OAuthProvidersDto>>(list).ShapeData(searchParam.Fields));
        }

        private async Task<OAuthProviders> RequireProviderAsync(int id)
            => await _oAuthService.GetEntityAsync(id)
               ?? throw new ResponseException(_textProvider.Get("System.OAuthProvider.NotFound", id));

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", (new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }).SerializeJson());

        private string BuildCacheKey()
            => $"{HttpContext.Request.Host}{HttpContext.Request.Path}{HttpContext.Request.QueryString}";

        private void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }

        /// <summary>
        /// 校验排序字段；两种列表接口沿用各自原有的横线前缀处理方式
        /// </summary>
        private void EnsureOrderValid(BaseParameter searchParam, bool trimLeadingDashOnly)
        {
            if (searchParam.OrderBy == null)
            {
                return;
            }
            var field = trimLeadingDashOnly ? searchParam.OrderBy.TrimStart('-') : searchParam.OrderBy.Replace("-", "");
            if (!field.IsPropertyExists<OAuthProvidersDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }
        }
    }
}
