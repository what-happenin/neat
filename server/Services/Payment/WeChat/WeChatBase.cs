using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;
using Model.Entities;
using Model.WeChat;
using Microsoft.EntityFrameworkCore;

namespace Services.Payment.WeChat
{
    /// <summary>
    /// 微信支付基类
    /// </summary>
    public class WeChatBase(ISitePaymentService sitePaymentService)
    {
        private readonly ISitePaymentService _sitePaymentService = sitePaymentService;

        /// <summary>
        /// 获取微信支付账户
        /// </summary>
        public async Task<WeChatPayAccountDto> GetAccountAsync(int id)
        {
            //取得微信支付账户
            var payModel = await _sitePaymentService.QueryAsync<SitePayments>(x => x.Id == id, query => query.Include(x => x.Payment))
                ?? throw new ResponseException("支付方式有误，请联系客服");

            var model = new WeChatPayAccountDto
            {
                SiteId = payModel.SiteId,
                AppId = payModel.Key1,
                AppSecret = payModel.Key2,
                MchId = payModel.Key3,
                Apiv3Key = payModel.Key4,
                CertPath = payModel.Key5,
                NotifyUrl = payModel.Payment?.NotifyUrl
            };
            if (string.IsNullOrEmpty(model.AppId)
                || string.IsNullOrEmpty(model.AppSecret)
                || string.IsNullOrEmpty(model.MchId)
                || string.IsNullOrEmpty(model.Apiv3Key)
                || string.IsNullOrEmpty(model.CertPath)
                || string.IsNullOrEmpty(model.NotifyUrl))
            {
                throw new ResponseException("支付方式设置有误，请联系客服");
            }
            // 确保证书路径是相对路径 (ObjectKey)
            model.CertPath = model.CertPath.TrimStart('/').Replace('\\', '/');
            
            return model;
        }
    }
}
