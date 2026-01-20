using Domain.WeChat;
using Microsoft.AspNetCore.Http;

namespace Contracts.WeChat
{
    public interface IWeChatNotifyService
    {
        /// <summary>
        /// 确认解密回调信息
        /// </summary>
        Task<WeChatPayNotifyDecryptDto?> ConfirmAsync(HttpRequest request, int paymentId);
    }
}
