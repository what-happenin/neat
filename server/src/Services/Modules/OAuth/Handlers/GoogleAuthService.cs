using System.Text.Json.Serialization;
using Contracts.Modules.OAuth;
using Core.Exceptions;
using Core.Infrastructure.Http;
using Core.Infrastructure.Serialization;
using Domain.Entities.OAuth;

namespace Services.Modules.OAuth.Handlers
{
    /// <summary>
    /// Google 登录处理器（OIDC 授权码 + PKCE）
    /// <para>
    /// 端点：authorize → token → userinfo；scope 只用 <c>openid email profile</c>（非敏感）。
    /// 唯一标识取 <c>sub</c>；邮箱需 <c>email_verified=true</c> 才可信。
    /// </para>
    /// </summary>
    public class GoogleAuthService(
        IOAuthLoginRecordService loginRecordService,
        IEnumerable<IOAuthAccountProvisioner> accountProvisioners,
        HttpClientWrapper httpClient,
        ITextProvider textProvider) : IOAuthLoginHandler
    {
        /// <summary>
        /// 平台标识
        /// </summary>
        public const string ProviderName = "google";

        private const string AuthorizeEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
        private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
        private const string UserInfoEndpoint = "https://openidconnect.googleapis.com/v1/userinfo";

        private readonly IOAuthLoginRecordService _loginRecordService = loginRecordService;
        private readonly IOAuthAccountProvisioner? _accountProvisioner = accountProvisioners.FirstOrDefault();
        private readonly HttpClientWrapper _http = httpClient;
        private readonly ITextProvider _textProvider = textProvider;

        /// <inheritdoc />
        public string Provider => ProviderName;

        /// <inheritdoc />
        public bool SupportsPkce => true;

        /// <inheritdoc />
        public Task<string> BuildAuthorizeUrlAsync(OAuthProviders entity, string redirectUri, string state, string? codeChallenge = null)
        {
            var url = $"{AuthorizeEndpoint}?response_type=code" +
                      $"&client_id={Uri.EscapeDataString(entity.ClientId ?? string.Empty)}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                      "&scope=openid%20email%20profile" +
                      $"&state={Uri.EscapeDataString(state)}";

            if (!string.IsNullOrWhiteSpace(codeChallenge))
            {
                url += $"&code_challenge={Uri.EscapeDataString(codeChallenge)}&code_challenge_method=S256";
            }

            return Task.FromResult(url);
        }

        /// <inheritdoc />
        public async Task<int> LoginAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
        {
            var accessToken = await ExchangeTokenAsync(entity, code, redirectUri, codeVerifier);
            var user = await FetchUserAsync(accessToken);
            var openId = user.Sub ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", ProviderName, "sub"));

            var exists = await _loginRecordService.GetByOpenIdAsync(ProviderName, openId);
            if (exists != null)
            {
                return exists.UserId ?? 0;
            }

            // 策略 A（先绑）：邮箱未验证时不作为可信依据，仅提示先绑定已有账号
            if (!user.EmailVerified)
            {
                throw new ResponseException(_textProvider.Get("OAuth.Provision.NotProvisioned"));
            }

            var userId = await OAuthAccountProvision.ProvisionAsync(
                _accountProvisioner, ProviderName, openId, user.Name, user.Picture, _textProvider)
                ?? throw new ResponseException(_textProvider.Get("OAuth.Provision.ProvisionFailed"));

            await _loginRecordService.AddAsync(new OAuthLoginRecords
            {
                OAuthId = entity.Id,
                Provider = ProviderName,
                UserId = userId,
                OpenId = openId
            });

            return userId;
        }

        /// <inheritdoc />
        public async Task<OAuthIdentity> FetchIdentityAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
        {
            var accessToken = await ExchangeTokenAsync(entity, code, redirectUri, codeVerifier);
            var user = await FetchUserAsync(accessToken);
            var openId = user.Sub ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", ProviderName, "sub"));
            return new OAuthIdentity(openId, user.Name, user.Picture, user.Email, user.EmailVerified);
        }

        /// <summary>
        /// 用 code + verifier 换 access_token
        /// </summary>
        private async Task<string> ExchangeTokenAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier)
        {
            var fields = new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = entity.ClientId ?? string.Empty,
                ["client_secret"] = entity.ClientSecret ?? string.Empty,
                ["code"] = code,
                ["redirect_uri"] = redirectUri
            };
            if (!string.IsNullOrWhiteSpace(codeVerifier))
            {
                fields["code_verifier"] = codeVerifier;
            }

            using var form = new FormUrlEncodedContent(fields);
            var response = await _http.SendAsync(new HttpRequest
            {
                Method = HttpMethod.Post,
                Url = TokenEndpoint,
                Body = form,
                Headers = new Dictionary<string, string> { ["Accept"] = "application/json" }
            });

            var token = response.Content.DeserializeJson<GoogleTokenResult>();
            if (string.IsNullOrWhiteSpace(token?.AccessToken))
            {
                throw new ResponseException(_textProvider.Get("OAuth.Token.ExchangeFailed"));
            }

            return token.AccessToken;
        }

        /// <summary>
        /// 拉取 OIDC userinfo
        /// </summary>
        private async Task<GoogleUser> FetchUserAsync(string accessToken)
        {
            var response = await _http.SendAsync(new HttpRequest
            {
                Url = UserInfoEndpoint,
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {accessToken}",
                    ["Accept"] = "application/json"
                }
            });

            return response.Content.DeserializeJson<GoogleUser>()
                   ?? throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", ProviderName, "userinfo"));
        }

        private sealed class GoogleTokenResult
        {
            [JsonPropertyName("access_token")]
            public string? AccessToken { get; set; }

            [JsonPropertyName("token_type")]
            public string? TokenType { get; set; }

            [JsonPropertyName("error")]
            public string? Error { get; set; }
        }

        private sealed class GoogleUser
        {
            [JsonPropertyName("sub")]
            public string? Sub { get; set; }

            [JsonPropertyName("email")]
            public string? Email { get; set; }

            [JsonPropertyName("email_verified")]
            public bool EmailVerified { get; set; }

            [JsonPropertyName("name")]
            public string? Name { get; set; }

            [JsonPropertyName("picture")]
            public string? Picture { get; set; }
        }
    }
}
