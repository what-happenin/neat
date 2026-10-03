using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Constants;
using System.Linq.Expressions;

namespace Web.Controllers.OAuth
{
    /// <summary>
    /// 第三方授权记录
    /// </summary>
    [Route("admin/site/oauth/login")]
    [Route("api/system/site-oauth-logins")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "system")]
    public class OAuthLoginRecordController(IOAuthLoginRecordService loginRecordService, IMapper mapper) : ControllerBase
    {
        private readonly IOAuthLoginRecordService _loginRecordService = loginRecordService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 分页查询授权记录
        /// 示例：/admin/site/oauth/login?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.OAuth.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureSearchParamValid<OAuthLoginRecordsDto>(searchParam);

            var page = await _loginRecordService.QueryPageAsync<OAuthLoginRecords>(
                pageParam.PageSize,
                pageParam.PageIndex,
                BuildKeywordFilter(searchParam.Keyword),
                query => query.Include(static o => o.User).Include(static o => o.OAuth),
                searchParam.OrderBy ?? "Id");

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);

            var resultDto = _mapper.Map<IEnumerable<OAuthLoginRecordsDto>>(page.Items).ShapeData(searchParam.Fields);
            return Ok(resultDto);
        }

        /// <summary>
        /// 删除单条授权记录
        /// 示例：/admin/site/oauth/login/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            // 删除语句自带条件判断，未命中即为记录不存在，无需先查一次
            var removed = await _loginRecordService.DeleteAsync<OAuthLoginRecords>(x => x.Id == id);
            return removed ? NoContent() : throw new ResponseException($"数据{id}不存在或已删除");
        }

        /// <summary>
        /// 批量删除授权记录
        /// 示例：/admin/site/oauth/login?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.OAuth.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            var listIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException("传输参数不符合规范");
            await _loginRecordService.DeleteAsync<OAuthLoginRecords>(x => listIds.Contains(x.Id));
            return NoContent();
        }

        /// <summary>查询参数校验：排序字段与字段筛选必须落在 DTO 属性上</summary>
        private static void EnsureSearchParamValid<TDto>(BaseParameter searchParam)
        {
            if (searchParam.OrderBy != null && !searchParam.OrderBy.TrimStart('-').IsPropertyExists<TDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
            if (!searchParam.Fields.IsPropertyExists<TDto>())
            {
                throw new ResponseException("请输入正确的属性参数");
            }
        }

        private static Expression<Func<OAuthLoginRecords, bool>> BuildKeywordFilter(string? keyword)
            => x => string.IsNullOrWhiteSpace(keyword)
                || (x.Provider != null && x.Provider.Contains(keyword))
                || (x.User != null && x.User.UserName != null && x.User.UserName.Contains(keyword));

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", JsonHelper.ToJson(new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }));
    }
}
