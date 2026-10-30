using Core.Exceptions;
using Core.Extensions;
using Core.Infrastructure.Serialization;
using Domain.Abstractions.Dtos;
using Microsoft.AspNetCore.Mvc;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Web.Hosting.Controllers
{
    /// <summary>
    /// Admin 区域控制器共享基类：收口列表页分页头与查询参数校验样板。
    /// <para>
    /// 历史各控制器复制粘贴的 <c>AttachPaginationHeader</c> / <c>EnsureFieldsValid</c> / <c>EnsureOrderValid</c>
    /// 统一收口于此，保证新列表接口无需再抄、行为一致。
    /// </para>
    /// </summary>
    public abstract class AdminControllerBase(ITextProvider textProvider) : ControllerBase
    {
        /// <summary>
        /// 本地化文案提供器（子类校验/提示复用）
        /// </summary>
        protected readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 写分页响应头 x-pagination（总条数/页大小/当前页/总页数）
        /// </summary>
        protected void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", (new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }).SerializeJson());

        /// <summary>
        /// 查询参数校验：排序字段与字段筛选必须落在 DTO 属性上。
        /// <para>
        /// <paramref name="trimLeadingDashOnly"/> 为 <c>true</c> 时仅去排序字段首横线（默认）；
        /// 为 <c>false</c> 时移除全部横线（个别老列表沿用的处理方式）。
        /// </para>
        /// </summary>
        protected void EnsureSearchParamValid<TDto>(BaseParameter searchParam, bool trimLeadingDashOnly = true)
            => EnsureSearchParamValid<TDto, TDto>(searchParam, trimLeadingDashOnly);

        /// <summary>
        /// 查询参数校验（双目标类型重载）
        /// <para>
        /// 排序字段按 <typeparamref name="TSortDto"/> 校验、字段筛选按 <typeparamref name="TFieldsDto"/> 校验，
        /// 适用于排序目标（Entity）与塑形目标（DTO）不一致的列表（如 IdentityUser 列表按实体排序、按 DTO 塑形）。
        /// </para>
        /// </summary>
        protected void EnsureSearchParamValid<TSortDto, TFieldsDto>(BaseParameter searchParam, bool trimLeadingDashOnly = true)
        {
            EnsureOrderValid<TSortDto>(searchParam, trimLeadingDashOnly);
            EnsureFieldsValid<TFieldsDto>(searchParam);
        }

        /// <summary>
        /// 字段筛选校验：Fields 必须落在 <typeparamref name="TFieldsDto"/> 属性上
        /// </summary>
        protected void EnsureFieldsValid<TFieldsDto>(BaseParameter searchParam)
        {
            if (!searchParam.Fields.IsPropertyExists<TFieldsDto>())
            {
                throw new ResponseException(_textProvider.Get("Identity.InvalidFieldParameter"));
            }
        }

        /// <summary>
        /// 排序字段校验：OrderBy 必须落在 <typeparamref name="TSortDto"/> 属性上
        /// <para>详见 <seealso cref="EnsureSearchParamValid{TDto}(BaseParameter, bool)"/> 的横线处理说明。</para>
        /// </summary>
        protected void EnsureOrderValid<TSortDto>(BaseParameter searchParam, bool trimLeadingDashOnly = true)
        {
            if (searchParam.OrderBy != null &&
                !(trimLeadingDashOnly
                    ? searchParam.OrderBy.TrimStart('-')
                    : searchParam.OrderBy.Replace("-", "")).IsPropertyExists<TSortDto>())
            {
                throw new ResponseException(_textProvider.Get("Common.InvalidSortParameter"));
            }
        }
    }
}
