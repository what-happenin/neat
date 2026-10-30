using System.Text.Json.Serialization;
using Contracts.Modules.OAuth;
using Core.Exceptions;
using Core.Infrastructure.Http;
using Core.Infrastructure.Serialization;
using Domain.Entities.OAuth;

namespace Services.Modules.OAuth.Handlers
{
    /// <summary>
    /// GitHub 登录处理器
    /// <para>
    /// 端点：authorize → access_token → /user + /user/emails；不支持 PKCE（必须后端换 token）。
    /// scope 用最小集 <c>read:user user:email</c>，邮箱取 primary + verified 才作为可信绑定依据。
    /// </para>
    /// </summary>
    public class GitHubAuthService(
        IOAuthLoginRecordService loginRecordService,
        IEnumerable<IOAuthAccountProvisioner> accountProvisioners,
        HttpClientWrapper httpClient,
        ITextProvider textProvider) : IOAuthLoginHandler
    {
        /// <summary>
        /// 平台标识
        /// </summary>
        public const string ProviderName = "github";

        private const string AuthorizeEndpoint = "https://github.com/login/oauth/authorize";
        private const string TokenEndpoint = "https://github.com/login/oauth/access_token";
        private const string UserEndpoint = "https://api.github.com/user";
        private const string EmailsEndpoint = "https://api.github.com/user/emails";

        private readonly IOAuthLoginRecordService _loginRecordService = loginRecordService;
        private readonly IOAuthAccountProvisioner? _accountProvisioner = accountProvisioners.FirstOrDefault();
        private readonly HttpClientWrapper _http = httpClient;
        private readonly ITextProvider _textProvider = textProvider;

        /// <inheritdoc />
        public string Provider => ProviderName;

        /// <inheritdoc />
        public bool SupportsPkce => false;

        /// <inheritdoc />
        public Task<string> BuildAuthorizeUrlAsync(OAuthProviders entity, string redirectUri, string state, string? codeChallenge = null)
        {
            var url = $"{AuthorizeEndpoint}?response_type=code" +
                      $"&client_id={Uri.EscapeDataString(entity.ClientId ?? string.Empty)}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                      "&scope=read%3Auser%20user%3Aemail" +
                      $"&state={Uri.EscapeDataString(state)}";
            return Task.FromResult(url);
        }

        /// <inheritdoc />
        public async Task<int> LoginAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
        {
            var accessToken = await ExchangeTokenAsync(entity, code, redirectUri);
            var user = await FetchUserAsync(accessToken);
            var openId = user.Id.ToString();

            // 已绑定：直接复用
            var exists = await _loginRecordService.GetByOpenIdAsync(ProviderName, openId);
            if (exists != null)
            {
                return exists.UserId ?? 0;
            }

            var email = await ResolveVerifiedEmailAsync(accessToken);
            var userId = await OAuthAccountProvision.ProvisionAsync(
                _accountProvisioner, ProviderName, openId, user.Name ?? user.Login, user.AvatarUrl, _textProvider)
                ?? throw new ResponseException(_textProvider.Get("OAuth.Provision.ProvisionFailed"));

            await _loginRecordService.AddAsync(new OAuthLoginRecords
            {
                OAuthId = entity.Id,
                Provider = ProviderName,
                UserId = userId,
                OpenId = openId
            });

            _ = email; // 邮箱仅用于后续核对，不做自动开户依据
            return userId;
        }

        /// <inheritdoc />
        public async Task<OAuthIdentity> FetchIdentityAsync(OAuthProviders entity, string code, string redirectUri, string? codeVerifier = null)
        {
            var accessToken = await ExchangeTokenAsync(entity, code, redirectUri);
            var user = await FetchUserAsync(accessToken);
            var email = await ResolveVerifiedEmailAsync(accessToken);
            return new OAuthIdentity(user.Id.ToString(), user.Name ?? user.Login, user.AvatarUrl, email, !string.IsNullOrWhiteSpace(email));
        }

        /// <summary>
        /// 用 code 换 access_token（form POST，Accept: application/json）
        /// </summary>
        private async Task<string> ExchangeTokenAsync(OAuthProviders entity, string code, string redirectUri)
        {
            using var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = entity.ClientId ?? string.Empty,
                ["client_secret"] = entity.ClientSecret ?? string.Empty,
                ["code"] = code,
                ["redirect_uri"] = redirectUri
            });

            var response = await _http.SendAsync(new HttpRequest
            {
                Method = HttpMethod.Post,
                Url = TokenEndpoint,
                Body = form,
                Headers = new Dictionary<string, string> { ["Accept"] = "application/json" }
            });

            var token = response.Content.DeserializeJson<GitHubTokenResult>();
            if (string.IsNullOrWhiteSpace(token?.AccessToken))
            {
                throw new ResponseException(_textProvider.Get("OAuth.Token.ExchangeFailed"));
            }

            return token.AccessToken;
        }

        /// <summary>
        /// 拉取 GitHub 用户资料
        /// </summary>
        private async Task<GitHubUser> FetchUserAsync(string accessToken)
        {
            var response = await _http.SendAsync(new HttpRequest
            {
                Url = UserEndpoint,
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {accessToken}",
                    ["Accept"] = "application/vnd.github+json",
                    ["User-Agent"] = "neat-oauth"
                }
            });

            var user = response.Content.DeserializeJson<GitHubUser>();
            if (user == null || user.Id == 0)
            {
                throw new ResponseException(_textProvider.Get("OAuth.Provider.UserInfoFailed", "github", "user"));
            }

            return user;
        }

        /// <summary>
        /// 取 primary 且 verified 的邮箱（私有邮箱需单独调用 /user/emails）
        /// </summary>
        private async Task<string?> ResolveVerifiedEmailAsync(string accessToken)
        {
            try
            {
                var response = await _http.SendAsync(new HttpRequest
                {
                    Url = EmailsEndpoint,
                    Headers = new Dictionary<string, string>
                    {
                        ["Authorization"] = $"Bearer {accessToken}",
                        ["Accept"] = "application/vnd.github+json",
                        ["User-Agent"] = "neat-oauth"
                    }
                });

                var emails = response.Content.DeserializeJson<List<GitHubEmail>>();
                return emails?.FirstOrDefault(x => x.Primary && x.Verified)?.Email;
            }
            catch (HttpRequestException)
            {
                // 邮箱接口失败不阻断登录：仅意味着无法用于核对
                return null;
            }
        }

        private sealed class GitHubTokenResult
        {
            [JsonPropertyName("access_token")]
            public string? AccessToken { get; set; }

            [JsonPropertyName("token_type")]
            public string? TokenType { get; set; }

            [JsonPropertyName("error")]
            public string? Error { get; set; }
        }

        private sealed class GitHubUser
        {
            [JsonPropertyName("id")]
            public long Id { get; set; }

            [JsonPropertyName("login")]
            public string? Login { get; set; }

            [JsonPropertyName("name")]
            public string? Name { get; set; }

            [JsonPropertyName("avatar_url")]
            public string? AvatarUrl { get; set; }
        }

        private sealed class GitHubEmail
        {
            [JsonPropertyName("email")]
            public string? Email { get; set; }

            [JsonPropertyName("primary")]
            public bool Primary { get; set; }

            [JsonPropertyName("verified")]
            public bool Verified { get; set; }
        }
    }
}
