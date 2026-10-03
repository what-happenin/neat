using AutoMapper;
using Web.Filters;
using Core.Extensions;
using Core.Helpers;
using Core.Exceptions;
using Contracts;
using Domain.Enums.System;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Core.Constants;
using System.Linq.Expressions;

namespace Web.Areas.Admin.Controllers.System
{
    /// <summary>
    /// 支付方式接口
    /// </summary>
    [Area("Admin")]
    [Route("api/admin/system/payment-configs")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class PaymentController(IPaymentService paymentService, IMapper mapper) : ControllerBase
    {
        private readonly IPaymentService _paymentService = paymentService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 取启用中的支付方式列表
        /// 示例：/admin/payment/view/10
        /// </summary>
        [HttpGet("view/{top}")]
        [PermissionAuthorize(Permissions.System.Payment.View)]
        public async Task<IActionResult> GetList([FromRoute] int top, [FromQuery] BaseParameter searchParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: false);
            EnsureFieldsValid(searchParam);

            var list = await _paymentService.QueryListAsync<Payments>(top,
                BuildEnabledKeywordFilter(searchParam.Keyword),
                null,
                searchParam.OrderBy ?? "SortOrder,Id");
            return Ok(_mapper.Map<IEnumerable<PaymentsDto>>(list).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 分页查询支付方式（含停用项）
        /// 示例：/admin/payment?pageSize=10&amp;pageIndex=1
        /// </summary>
        [HttpGet]
        [PermissionAuthorize(Permissions.System.Payment.View)]
        public async Task<IActionResult> GetList([FromQuery] BaseParameter searchParam, [FromQuery] PageParameter pageParam)
        {
            EnsureOrderValid(searchParam, trimLeadingDashOnly: true);
            EnsureFieldsValid(searchParam);

            var page = await _paymentService.QueryPageAsync<Payments>(
                pageParam.PageSize,
                pageParam.PageIndex,
                BuildKeywordFilter(searchParam.Keyword),
                null,
                searchParam.OrderBy ?? "Id");

            AttachPaginationHeader(page.TotalCount, page.PageSize, page.PageIndex, page.TotalPages);
            return Ok(_mapper.Map<IEnumerable<PaymentsDto>>(page.Items).ShapeData(searchParam.Fields));
        }

        /// <summary>
        /// 按 ID 取一条支付方式
        /// 示例：/admin/payment/1
        /// </summary>
        [HttpGet("{id}")]
        [PermissionAuthorize(Permissions.System.Payment.View)]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] BaseParameter param)
        {
            EnsureFieldsValid(param);
            var model = await RequirePaymentAsync(id, $"数据[{id}]不存在或已删除");
            return Ok(_mapper.Map<PaymentsDto>(model).ShapeData(param.Fields));
        }

        /// <summary>
        /// 新增一条支付方式
        /// 示例：/admin/payment/
        /// </summary>
        [HttpPost]
        [PermissionAuthorize(Permissions.System.Payment.Add)]
        public async Task<IActionResult> Add([FromBody] PaymentsEditDto modelDto)
        {
            var model = _mapper.Map<Payments>(modelDto);
            await _paymentService.AddAsync(model);
            return Ok(_mapper.Map<PaymentsDto>(model));
        }

        /// <summary>
        /// 整体更新一条支付方式
        /// 示例：/admin/payment/1
        /// </summary>
        [HttpPut("{id}")]
        [PermissionAuthorize(Permissions.System.Payment.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PaymentsEditDto modelDto)
        {
            var model = await RequirePaymentAsync(id, $"数据{id}不存在或已删除");
            _mapper.Map(modelDto, model);
            await SaveWithCacheClearAsync();
            return NoContent();
        }

        /// <summary>
        /// 局部更新一条支付方式
        /// 示例：/admin/payment/1
        /// Body：[{"op":"replace","path":"/title","value":"新标题"}]
        /// </summary>
        [HttpPatch("{id}")]
        [PermissionAuthorize(Permissions.System.Payment.Edit)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] JsonPatchDocument<PaymentsEditDto> patchDocument)
        {
            var model = await RequirePaymentAsync(id, $"数据{id}不存在或已删除");

            var patched = _mapper.Map<PaymentsEditDto>(model);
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
        /// 删除一条支付方式
        /// 示例：/admin/payment/1
        /// </summary>
        [HttpDelete("{id}")]
        [PermissionAuthorize(Permissions.System.Payment.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            // 删除同时会清理该支付方式下的站点接入配置，需先确认记录存在
            await RequirePaymentAsync(id, $"数据[{id}]不存在或已删除");
            await _paymentService.DeleteAsync(x => x.Id == id);
            return NoContent();
        }

        /// <summary>
        /// 批量删除支付方式（级联清理站点接入配置）
        /// 示例：/admin/payment?ids=1,2,3
        /// </summary>
        [HttpDelete]
        [PermissionAuthorize(Permissions.System.Payment.Delete)]
        public async Task<IActionResult> DeleteByIds([FromQuery] string Ids)
        {
            if (string.IsNullOrWhiteSpace(Ids))
            {
                throw new ResponseException("传输参数不可为空");
            }
            var paymentIds = Ids.ToIEnumerable<int>() ?? throw new ResponseException("传输参数不符合规范");
            await _paymentService.DeleteAsync(x => paymentIds.Contains(x.Id));
            return NoContent();
        }

        private async Task<Payments> RequirePaymentAsync(int id, string message)
            => await _paymentService.QueryAsync<Payments>(x => x.Id == id, null) ?? throw new ResponseException(message);

        /// <summary>提交变更并失效支付方式缓存（未走服务层带缓存的方法，需手动清理）</summary>
        private async Task SaveWithCacheClearAsync()
        {
            if (await _paymentService.SaveAsync())
            {
                await _paymentService.RemoveCacheAsync<Payments>(true);
            }
        }

        private static Expression<Func<Payments, bool>> BuildKeywordFilter(string? keyword)
            => x => string.IsNullOrWhiteSpace(keyword) || (x.Title != null && x.Title.Contains(keyword));

        /// <summary>前台列表只暴露启用中的支付方式</summary>
        private static Expression<Func<Payments, bool>> BuildEnabledKeywordFilter(string? keyword)
            => x => x.Status == EnableStatus.Enabled
                    && (string.IsNullOrWhiteSpace(keyword) || (x.Title != null && x.Title.Contains(keyword)));

        private void AttachPaginationHeader(int totalCount, int pageSize, int pageIndex, int totalPages)
            => Response.Headers.Append("x-pagination", JsonHelper.ToJson(new
            {
                totalCount,
                pageSize,
                pageIndex,
                totalPages
            }));

        private static void EnsureFieldsValid(BaseParameter param)
        {
            if (!param.Fields.IsPropertyExists<PaymentsDto>())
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
            if (!field.IsPropertyExists<PaymentsDto>())
            {
                throw new ResponseException("请输入正确的排序参数");
            }
        }
    }
}
