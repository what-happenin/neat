using System.Security.Cryptography;
using System.Text;

namespace Contracts.Modules.OAuth
{
    /// <summary>
    /// PKCE（RFC 7636）工具：verifier 随机生成，challenge = BASE64URL(SHA256(verifier))
    /// </summary>
    public static class PkceHelper
    {
        /// <summary>
        /// 生成 verifier 与对应的 S256 challenge
        /// </summary>
        public static (string Verifier, string Challenge) CreatePair()
        {
            var verifier = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            var challenge = Base64UrlEncode(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
            return (verifier, challenge);
        }

        private static string Base64UrlEncode(byte[] bytes)
            => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
