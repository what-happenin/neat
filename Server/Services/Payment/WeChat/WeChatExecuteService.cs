using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using IServices;
using IServices.WeChat;
using Model.WeChat;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography.X509Certificates;
using Common.Infrastructure.Security.Crypto;
using Common.Infrastructure.Storage;
using Common.Infrastructure.Http;

namespace Services.Payment.WeChat
{
    /// <summary>
    /// 微信支付接口实现
    /// </summary>
    public class WeChatExecuteService(IHttpContextAccessor httpContextAccessor, ISitePaymentService sitePaymentService,
        ISignatureService signatureService, HttpClientWrapper httpClient, IFileStorage fileStorage)
        : WeChatBase(sitePaymentService), IWeChatExecuteService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly ISignatureService _signatureService = signatureService;
        private readonly HttpClientWrapper _http = httpClient;
        private readonly IFileStorage _fileStorage = fileStorage;

        /// <summary>
        /// 扫码下单支付
        /// </summary>
        public async Task<WeChatPayNativeParamDto> NativePayAsync(WeChatPayDto modelDto)
        {
            //取得微信支付账户
            var wxAccount = await GetAccountAsync(modelDto.PaymentId);

            //赋值下单实体(注意附加数据为站点ID)
            WeChatPayBodyDto model = new WeChatPayBodyDto
            {
                AppId = wxAccount.AppId,
                MchId = wxAccount.MchId,
                Description = modelDto.Description,
                OutTradeNo = modelDto.OutTradeNo,
                NotifyUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}{wxAccount.NotifyUrl}/transactions/{modelDto.PaymentId}",
                Amount = new Amount { Total = (int)(modelDto.Total * 100), Currency = "CNY" }
            };
            var url = WeChatPayConfig.NativePayUrl;
            var content = model.ToJson();
            
            // 获取证书数据
            var certBytes = await GetCertBytesAsync(wxAccount.CertPath);
            var auth = BuildAuth(url, "POST", content, wxAccount.MchId, certBytes, wxAccount.MchId);
            
            //发送POST请求
            ICollection<KeyValuePair<string, string>> headers = new List<KeyValuePair<string, string>>();
            headers.Add(new KeyValuePair<string, string>("Authorization", $"WECHATPAY2-SHA256-RSA2048 {auth}"));
            headers.Add(new KeyValuePair<string, string>("User-Agent", "Unknown"));
            headers.Add(new KeyValuePair<string, string>("Accept", "application/json"));
            var resp = await _http.SendAsync(new Common.Infrastructure.Http.HttpRequest
            {
                Method = HttpMethod.Post,
                Url = url,
                Body = model,
                Headers = headers.ToDictionary(h => h.Key, h => h.Value)
            });
            var codeUrl = JsonHelper.ToJson<WeChatPayNativeResultDto>(resp.Content)?.CodeUrl;
            if (codeUrl == null)
            {
                throw new ResponseException($"无法获取二维码地址");
            }
            //生成Base64图片
#pragma warning disable CA1416 // Validate platform compatibility
            var codeData = QRCodeHelper.GenerateToString(codeUrl);
#pragma warning restore CA1416 // Validate platform compatibility
            return new WeChatPayNativeParamDto { CodeData = codeData };
        }

        /// <summary>
        /// 拼接OAuth2的URI
        /// </summary>
        public async Task<string> OAuthAsync(WeChatPayOAuthDto modelDto)
        {
            //取得微信支付账户
            var wxAccount = await GetAccountAsync(modelDto.PaymentId);
            //拼接地址
            var url = WeChatPayConfig.OAuth2Url 
                + $"?appid={wxAccount.AppId}&redirect_uri={modelDto.RedirectUri}&response_type=code&scope=snsapi_base&state={modelDto.OutTradeNo}#wechat_redirect";
            return url;
        }

        /// <summary>
        /// 申请退款
        /// </summary>
        public async Task<bool> RefundAsync(WeChatPayRefundDto modelDto)
        {
            //取得微信支付账户
            var wxAccount = await GetAccountAsync(modelDto.PaymentId);
            //赋值退款参数实体
            WeChatPayRefundBodyDto model = new()
            {
                OutTradeNo = modelDto.OutTradeNo,
                OutRefundNo = modelDto.OutRefundId.ToString(),
                Reason = modelDto.Reason,
                Amount = new RefundBodyAmount
                {
                    Refund = (int)(modelDto.Refund * 100),
                    Total = (int)(modelDto.Total * 100),
                    Currency = "CNY"
                }
            };
            var url = WeChatPayConfig.RefundsUrl;
            var content = model.ToJson();
            // 获取证书数据
            var certBytes = await GetCertBytesAsync(wxAccount.CertPath);
            var auth = BuildAuth(url, "POST", content, wxAccount.MchId, certBytes, wxAccount.MchId);
            //发送POST请求
            ICollection<KeyValuePair<string, string>> headers = new List<KeyValuePair<string, string>>();
            headers.Add(new KeyValuePair<string, string>("Authorization", $"WECHATPAY2-SHA256-RSA2048 {auth}"));
            headers.Add(new KeyValuePair<string, string>("User-Agent", "Unknown"));
            headers.Add(new KeyValuePair<string, string>("Accept", "application/json"));
            var resp = await _http.SendAsync(new Common.Infrastructure.Http.HttpRequest
            {
                Method = HttpMethod.Post,
                Url = url,
                Body = model,
                Headers = headers.ToDictionary(h => h.Key, h => h.Value)
            });
            var result = JsonHelper.ToJson<WeChatPayRefundResultDto>(resp.Content);
            if (result != null && result.Status != null && (result.Status.Equals("SUCCESS") || result.Status.Equals("PROCESSING")))
            {
                return true;
            }

            return false;
        }

        #region 私有辅助方法
        /// <summary>
        /// 获取JSCODE微信用户OPENID
        /// </summary>
        private async Task<string> JsOAuthOpenId(string? appId, string? appSecret, string? jsCode)
        {
            string url = $"{WeChatPayConfig.JsOAuthUrl}?appid={appId}&secret={appSecret}&js_code={jsCode}";
            var resp = await _http.SendAsync(new Common.Infrastructure.Http.HttpRequest { Url = url });
            var dic = JsonHelper.ToJson<Dictionary<string, string>>(resp.Content);
            if (dic != null && dic.ContainsKey("openid"))
            {
                return dic["openid"];
            }
            throw new ResponseException($"无法获取OpenID，应填写小程序的AppID和AppSecret");
        }

        /// <summary>
        /// 获取OAuth2微信用户OPENID
        /// </summary>
        private async Task<string> OAuth2OpenId(string? appId, string? appSecret, string? code)
        {
            string url = $"{WeChatPayConfig.AccessTokenUrl}?appid={appId}&secret={appSecret}&code={code}&grant_type=authorization_code";
            var resp = await _http.SendAsync(new Common.Infrastructure.Http.HttpRequest { Url = url });
            var dic = JsonHelper.ToJson<Dictionary<string, string>>(resp.Content);
            if (dic != null && dic.ContainsKey("openid"))
            {
                return dic["openid"];
            }
            throw new ResponseException($"获取OpenId出错：{code}，{resp.Content}");
        }

        /// <summary>
        /// 生成头部Authorization
        /// </summary>
        private string BuildAuth(string url, string method, string? body, string? mchId, byte[] certBytes, string? certPwd)
        {
            if (certBytes == null || certBytes.Length == 0)
            {
                throw new ResponseException($"证书文件为空，请检查后重试");
            }
            var uri = new Uri(url).PathAndQuery;
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var nonce = Guid.NewGuid().ToString("N");
            var message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n";
            var certificate2 = new X509Certificate2(certBytes, certPwd, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            var signature = _signatureService.Sign(certificate2.GetRSAPrivateKey()!, message);
            return $"mchid=\"{mchId}\",nonce_str=\"{nonce}\",timestamp=\"{timestamp}\",serial_no=\"{certificate2.GetSerialNumberString()}\",signature=\"{signature}\"";
        }

        private async Task<byte[]> GetCertBytesAsync(string? certPath)
        {
            if (string.IsNullOrEmpty(certPath))
            {
                 throw new ResponseException($"证书路径为空");
            }
            using var stream = await _fileStorage.GetAsync(certPath);
            if (stream == null)
            {
                throw new ResponseException($"证书文件不存在: {certPath}");
            }
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return ms.ToArray();
        }
        #endregion
    }
}
