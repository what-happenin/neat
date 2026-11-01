using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Contracts.Modules.System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace Web.Hosting.OpenApi
{
    /// <summary>
    /// 开放平台 V3 请求签名认证处理器（ACS3-HMAC-SHA256）
    /// </summary>
    /// <remarks>
    /// 校验流程对齐阿里云 V3 签名机制：
    /// 1. 解析 <c>Authorization: ACS3-HMAC-SHA256 Credential=&lt;AppKey&gt;,SignedHeaders=&lt;...&gt;,Signature=&lt;hex&gt;</c>
    /// 2. 校验 x-acs-date 处于 ±15 分钟窗口、x-acs-content-sha256 与请求体 SHA-256 一致
    /// 3. x-acs-signature-nonce 一次性消费（防重放）
    /// 4. 重组 CanonicalRequest → StringToSign → 用客户端 AppSecret 明文做 HMAC-SHA256 与请求签名比对
    /// 5. 通过后构造含 client_id / app_id / scope 声明的身份，供限流与授权消费
    /// 本处理器只服务 OpenApi 域（scheme 显式指定），不改变默认 JWT 认证链路。
    /// </remarks>
    public class OpenApiSignatureHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IServiceScopeFactory scopeFactory,
        INonceStore nonceStore)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        /// <summary>
        /// 签名必须覆盖的头（其余头由 SignedHeaders 声明为准）
        /// </summary>
        private static readonly string[] RequiredSignedHeaders =
            ["host", "x-acs-date", "x-acs-content-sha256", "x-acs-signature-nonce"];

        /// <summary>
        /// 请求时间有效窗口
        /// </summary>
        private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(15);

        /// <inheritdoc />
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var authHeader = Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(authHeader)
                || !authHeader.StartsWith($"{OpenApiSignatureDefaults.Algorithm} ", StringComparison.Ordinal))
            {
                return AuthenticateResult.NoResult();
            }

            // 1. 解析 Authorization 中的 Credential / SignedHeaders / Signature
            var fields = authHeader[OpenApiSignatureDefaults.Algorithm.Length..].Trim().Split(',');
            string? credential = null;
            string? signedHeadersValue = null;
            string? signature = null;
            foreach (var field in fields)
            {
                var idx = field.IndexOf('=');
                if (idx < 0)
                {
                    continue;
                }

                var key = field[..idx];
                var value = field[(idx + 1)..];
                if (key.Equals("Credential", StringComparison.Ordinal))
                {
                    credential = value;
                }
                else if (key.Equals("SignedHeaders", StringComparison.Ordinal))
                {
                    signedHeadersValue = value;
                }
                else if (key.Equals("Signature", StringComparison.Ordinal))
                {
                    signature = value;
                }
            }

            if (string.IsNullOrEmpty(credential) || string.IsNullOrEmpty(signedHeadersValue) || string.IsNullOrEmpty(signature))
            {
                return AuthenticateResult.Fail("签名头缺少 Credential/SignedHeaders/Signature 字段");
            }

            var signedHeaders = signedHeadersValue.Split(',').Select(h => h.Trim().ToLowerInvariant()).ToArray();
            if (signedHeaders.Length == 0 || !RequiredSignedHeaders.All(signedHeaders.Contains))
            {
                return AuthenticateResult.Fail("SignedHeaders 必须覆盖 host/x-acs-date/x-acs-content-sha256/x-acs-signature-nonce");
            }

            // 2. 时间窗口校验：x-acs-date（ISO8601 UTC）
            var dateRaw = Request.Headers["x-acs-date"].ToString();
            if (!DateTime.TryParseExact(dateRaw, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var requestTime)
                || Math.Abs((DateTime.UtcNow - requestTime).TotalMinutes) > ClockSkew.TotalMinutes)
            {
                return AuthenticateResult.Fail("请求时间缺失、格式非法或超出 15 分钟有效窗口");
            }

            // 3. 防重放：x-acs-signature-nonce 一次性消费
            var nonce = Request.Headers["x-acs-signature-nonce"].ToString();
            if (string.IsNullOrEmpty(nonce) || !nonceStore.TryConsume(nonce, ClockSkew))
            {
                return AuthenticateResult.Fail("x-acs-signature-nonce 缺失或已被使用");
            }

            // 4. 请求体哈希校验
            var body = await ReadBodyAsync();
            var hashedPayload = Hex(SHA256.HashData(Encoding.UTF8.GetBytes(body)));
            if (!hashedPayload.Equals(Request.Headers["x-acs-content-sha256"].ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.Fail("请求体 SHA-256 摘要校验失败（x-acs-content-sha256 不匹配）");
            }

            // 5. 重组 CanonicalRequest 并计算 StringToSign
            var canonicalRequest = BuildCanonicalRequest(signedHeaders, hashedPayload);
            var stringToSign = $"{OpenApiSignatureDefaults.Algorithm}\n{Hex(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest)))}";

            // 6. 取客户端明文密钥并验签
            using var scope = scopeFactory.CreateScope();
            var clientService = scope.ServiceProvider.GetRequiredService<IOpenApiClientService>();
            var client = await clientService.GetActiveClientSecretByAppKeyAsync(credential);
            if (client?.AppSecret == null)
            {
                return AuthenticateResult.Fail("客户端不存在、未启用或密钥不可用");
            }

            var expectedSignature = Hex(HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(client.AppSecret),
                Encoding.UTF8.GetBytes(stringToSign)));
            if (!FixedTimeHexEquals(expectedSignature, signature))
            {
                return AuthenticateResult.Fail("请求签名不匹配");
            }

            // 7. 构造开放域身份（client_id 供按客户端限流；scope 供将来授权使用，本轮仅记录）
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, credential),
                new("client_id", credential),
                new("app_id", client.Id.ToString(CultureInfo.InvariantCulture)),
            };
            if (!string.IsNullOrWhiteSpace(client.Scope))
            {
                claims.Add(new Claim("scope", client.Scope));
            }

            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            var ticket = new AuthenticationTicket(principal, Scheme.Name);
            return AuthenticateResult.Success(ticket);
        }

        /// <summary>
        /// 重组 CanonicalRequest：method + uri + query + headers + signedHeaders + payload 摘要
        /// </summary>
        private string BuildCanonicalRequest(string[] signedHeaders, string hashedPayload)
        {
            return string.Join('\n',
                Request.Method.ToUpperInvariant(),
                BuildCanonicalUri(),
                BuildCanonicalQueryString(),
                BuildCanonicalHeaders(signedHeaders),
                string.Join(';', signedHeaders),
                hashedPayload);
        }

        /// <summary>
        /// Canonical URI：取原始路径，空路径归一为 /
        /// </summary>
        private string BuildCanonicalUri()
        {
            var path = Request.Path.Value;
            return string.IsNullOrEmpty(path) ? "/" : path;
        }

        /// <summary>
        /// Canonical Query String：基于原始 QueryString 按 key 字典序排列（不做二次编码，保持客户端原始形态）
        /// </summary>
        private string BuildCanonicalQueryString()
        {
            var raw = Request.QueryString.Value;
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            var query = raw[0] == '?' ? raw[1..] : raw;
            var pairs = new List<(string Key, string Value)>();
            foreach (var segment in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var idx = segment.IndexOf('=');
                if (idx < 0)
                {
                    pairs.Add((segment, string.Empty));
                }
                else
                {
                    pairs.Add((segment[..idx], segment[(idx + 1)..]));
                }
            }

            pairs.Sort(static (a, b) => string.CompareOrdinal(a.Key, b.Key));
            return string.Join('&', pairs.Select(p => $"{p.Key}={p.Value}"));
        }

        /// <summary>
        /// Canonical Headers：按已排序的 SignedHeaders 逐个取头，拼成 name:value 每行带换行
        /// </summary>
        private string BuildCanonicalHeaders(string[] signedHeaders)
        {
            var builder = new StringBuilder();
            foreach (var name in signedHeaders)
            {
                var value = name == "host"
                    ? (Request.Headers.Host.ToString() ?? string.Empty)
                    : (Request.Headers[name].ToString() ?? string.Empty);
                builder.Append(name.ToLowerInvariant()).Append(':').Append(value.Trim()).Append('\n');
            }

            return builder.ToString();
        }

        /// <summary>
        /// 读取请求体（缓冲后复用，便于后续模型绑定继续消费）
        /// </summary>
        private async Task<string> ReadBodyAsync()
        {
            if (!Request.Body.CanSeek)
            {
                Request.EnableBuffering();
            }

            Request.Body.Position = 0;
            using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            Request.Body.Position = 0;
            return body;
        }

        /// <summary>
        /// hex 转字节后恒定时间比较（防时序攻击）
        /// </summary>
        private static bool FixedTimeHexEquals(string left, string right)
        {
            if (left.Length != right.Length || left.Length % 2 != 0)
            {
                return false;
            }

            try
            {
                var a = Convert.FromHexString(left);
                var b = Convert.FromHexString(right);
                return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// 字节数组转小写 hex
        /// </summary>
        private static string Hex(byte[] data) => Convert.ToHexString(data).ToLowerInvariant();
    }
}
