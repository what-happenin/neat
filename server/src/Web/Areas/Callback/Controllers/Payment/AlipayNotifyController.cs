using Contracts;
using Contracts.Alipay;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Callback.Controllers.Payment
{
    /// <summary>
    /// 支付宝支付回调
    /// </summary>
    [Area("Callback")]
    [Route("api/callback/payment/alipay/notify")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "callback")]
    public class AlipayNotifyController(IAlipayNotifyService alipayNotifyService, IOrderPaymentService orderPaymentService) : ControllerBase
    {
        private readonly IAlipayNotifyService _alipayNotifyService = alipayNotifyService;
        private readonly IOrderPaymentService _orderPaymentService = orderPaymentService;

        /// <summary>
        /// 支付成功回调
        /// 示例：/api/callback/payment/alipay/notify/transactions/app
        /// </summary>
        [HttpPost("transactions/{type}")]
        public async Task<IActionResult> Transactions([FromRoute] string type)
        {
            bool result = false;
            if (type.ToLower() == "pc")
            {
                var model = await _alipayNotifyService.PagePay(Request);
                if (model != null && model.OutTradeNo != null)
                {
                    //修改订单状态
                    result = await _orderPaymentService.ConfirmAsync(model.OutTradeNo);
                }
            }
            //返回结果
            if (!result)
            {
                return BadRequest("fail");
            }
            return Ok("success");
        }
    }
}
