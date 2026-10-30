using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Infrastructure.Serialization;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Areas.Admin.Controllers.OAuth
{
    /// <summary>
    /// 第三方授权记录
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/oauth/login-records")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class OAuthLoginRecordController(IOAuthLoginRecordService loginRecordService, IMapper mapper, ITextProvider textProvider) : ControllerBase
    {
        private readonly IOAuthLoginRecordService _loginRecordService = loginRecordService;
        private readonly IMapper _mapper = mapper;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 分页查询授权记录
        /// 示例：/admin/site/oauth/login?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.OAuth.Record.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureSearchParamValid<OAuthLoginRecordsDto>(searchParam);

            var page = await _loginRecordService.GetPageAsync(pageParam, searchParam.Keyword, searchParam.OrderBy ?? "Id");

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);

            var resultDto = _mapper.Map<IEnumerable<OAuthLoginRecordsDto>>(page.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 删除单条授权记录
        /// 示例：/admin/site/oauth/login/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.OAuth.Record.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            // 删除语句自带条件判断，未命中即为记录不存在，无需先查一次
            var removed = await _loginRecordService.DeleteAsync(id);
            return removed ? NoContent() : throw new ResponseException(_textProvider.Get("System.OAuthLoginRecord.NotFound", id));
        }

        /// <summary>
        /// 批量删除授权记录
        /// 示例：/admin/site/oauth/login?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.OAuth.Record.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException(_textProvider.Get("Identity.ParameterRequired"));
            }
            var listIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException(_textProvider.Get("Common.InvalidParameter"));
            await _loginRecordService.DeleteByIdsAsync(listIds);
            return NoContent();
        }

        /// <summary>
        /// 查询参数校验：排序字段与字段筛选必须落在 DTO 属性上
        /// </summary>
        private void EnsureSearchParamValid<TDto>(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<TDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }
            if (!searchParam.Fields.IsPropertyExists<TDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", (new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }).SerializeJson());
    }
}
