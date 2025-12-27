using Common.Helpers;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Model.WeChat;
using System.Collections.Concurrent;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Common.Infrastructure.Security.Crypto;
using Common.Infrastructure.Http;
using System.Net.Http;

namespace Services.Payment.WeChat
{
    /// <summary>
    /// 微信平台证书获取(回调验签)
    /// </summary>
    public class WeChatCertificate
    {
        private readonly IEncryptionService _encryptionService;
        private readonly ISignatureService _signatureService;
        private readonly HttpClientWrapper _http;
        private readonly ConcurrentDictionary<string, WeChatPayCertificateDto> _certs = new();

        public WeChatCertificate(IEncryptionService encryptionService, ISignatureService signatureService, HttpClientWrapper http)
        {
            _encryptionService = encryptionService;
            _signatureService = signatureService;
            _http = http;
        }

        /// <summary>
        /// 获取微信支付平台证书信息(指定证书序列号)。
        /// </summary>
        /// <param name="wxAccount">账户信息</param>
        /// <param name="serial">证书序列号</param>
        /// <returns>微信支付平台证书信息</returns>
        public async Task<WeChatPayCertificateDto> GetCertificateAsync(WeChatPayAccountDto wxAccount, string serial)
        {
            // 如果证书序列号已缓存，则直接使用缓存的证书
            if (_certs.TryGetValue(serial, out var platformCert))
            {
                return platformCert;
            }
            if (wxAccount.CertPath == null || wxAccount.MchId == null)
            {
                throw new ResponseException($"商户号和证书路径不可为空");
            }

            // 否则重新下载新的微信支付平台证书并更新缓存
            var url = WeChatPayConfig.CertificateUrl;
            var auth = BuildAuth(url, "GET", null, wxAccount.MchId, wxAccount.CertPath, wxAccount.MchId);
            Dictionary<string, string> headers = new()
            {
                { "Authorization", $"WECHATPAY2-SHA256-RSA2048 {auth}" },
                { "User-Agent", "Unknown" },
                { "Accept", "application/json" }
            };
            
            var resp = await _http.SendAsync(new Common.Infrastructure.Http.HttpRequest
            {
                Method = HttpMethod.Get,
                Url = url,
                Headers = headers
            });

            if (resp.StatusCode == global::System.Net.HttpStatusCode.OK)
            {
                var certList = JsonHelper.ToJson<CertificateList>(resp.Content);
                if (certList == null)
                {
                    throw new ResponseException($"微信平台上没有找到对应的证书");
                }
                foreach (var certificate in certList.Data)
                {
                    if (certificate.SerialNo == null || certificate.EffectiveTime == null || certificate.ExpireTime == null)
                    {
                        continue;
                    }
                    // 若证书序列号未被缓存，解密证书并加入缓存
                    if (!_certs.ContainsKey(certificate.SerialNo))
                    {
                        switch (certificate?.EncryptCertificate?.Algorithm)
                        {
                            case "AEAD_AES_256_GCM":
                                {
                                    if (certificate.EncryptCertificate != null)
                                    {
                                        var certStr = _encryptionService.Decrypt(
                                            certificate.EncryptCertificate.Nonce ?? string.Empty,
                                            certificate.EncryptCertificate.Ciphertext ?? string.Empty,
                                            certificate.EncryptCertificate.AssociatedData ?? string.Empty,
                                            wxAccount.Apiv3Key ?? string.Empty);

                                        var cert = new WeChatPayCertificateDto
                                        {
                                            SerialNo = certificate.SerialNo,
                                            EffectiveTime = DateTime.Parse(certificate.EffectiveTime),
                                            ExpireTime = DateTime.Parse(certificate.ExpireTime),
                                            Certificate = new X509Certificate2(Encoding.ASCII.GetBytes(certStr))
                                        };

                                        _certs.TryAdd(certificate.SerialNo, cert);
                                    }
                                }
                                break;
                            default:
                                throw new ResponseException($"Unknown algorithm: {certificate?.EncryptCertificate?.Algorithm}");
                        }
                    }
                }
            }
            else
            {
                throw new ResponseException($"Download certificates failed!Code：{resp.StatusCode},Body：{resp.Content},Auth：{auth}");
            }

            // 重新从缓存获取证书
            if (_certs.TryGetValue(serial, out platformCert))
            {
                return platformCert;
            }
            else
            {
                throw new ResponseException("Certificate not found!");
            }
        }

        /// <summary>
        /// 生成头部Authorization
        /// </summary>
        private string BuildAuth(string url, string method, string? body, string? mchId, string certPath, string certPwd)
        {
            var uri = new Uri(url).PathAndQuery;
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var nonce = Guid.NewGuid().ToString("N");
            var message = $"{method}\n{uri}\n{timestamp}\n{nonce}\n{body}\n";
            var certificate2 = new X509Certificate2(certPath, certPwd, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            var signature = _signatureService.Sign(certificate2.GetRSAPrivateKey()!, message);
            return $"mchid=\"{mchId}\",nonce_str=\"{nonce}\",timestamp=\"{timestamp}\",serial_no=\"{certificate2.GetSerialNumberString()}\",signature=\"{signature}\"";
        }
    }
}
