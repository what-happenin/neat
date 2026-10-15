using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Core.Infrastructure.Security.Crypto
{
    /// <summary>
    /// 开放平台客户端密钥保护器（OpenApi AppSecret 加密）
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 采用 AEAD_AES_256_GCM 对 AppSecret 对称加密：随机 12 字节 nonce + 密文 + 16 字节 tag，
    ///    存储格式为 `encv1:{nonceB64}.{cipherB64}.{tagB64}`，密文可通过 encv1 前缀识别。
    /// 2. 加密密钥来自配置节点 <c>Security:OpenApiSecretEncryptionKey</c>（环境变量注入，禁止写进代码与配置文件）；
    ///    未配置时创建/验签会抛出可读异常，提示先注入密钥。
    /// 3. 选型说明：阿里云 V3 验签必须用 AppSecret 明文参与 HMAC-SHA256 计算，因此用对称加密而非单向哈希。
    /// 4. 历史明文数据不迁移：<see cref="Decrypt"/> 对无 encv1 前缀的旧数据返回 null，调用方按"凭据无效"处理（管理员重置密钥即可）。
    /// </remarks>
    public sealed class OpenApiSecretProtector
    {
        private const string Prefix = "encv1:";
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private readonly string _key;

        /// <summary>
        /// 构造函数：读取加解密密钥
        /// </summary>
        /// <param name="configuration">应用配置（读取 Security:OpenApiSecretEncryptionKey）</param>
        public OpenApiSecretProtector(IConfiguration configuration)
        {
            _key = configuration["Security:OpenApiSecretEncryptionKey"] ?? string.Empty;
        }

        /// <summary>
        /// 派生 AES-256 密钥：任意长度密钥统一 SHA-256 到 32 字节
        /// </summary>
        /// <returns>32 字节密钥</returns>
        private byte[] DeriveKey()
        {
            if (string.IsNullOrWhiteSpace(_key))
            {
                throw new InvalidOperationException(
                    "未配置开放平台密钥加密密钥（Security:OpenApiSecretEncryptionKey），请通过环境变量注入后重试。");
            }

            return SHA256.HashData(Encoding.UTF8.GetBytes(_key));
        }

        /// <summary>
        /// 加密明文为可入库密文
        /// </summary>
        /// <param name="plainText">明文（AppSecret）</param>
        /// <returns>encv1 前缀包装的密文</returns>
        public string Encrypt(string plainText)
        {
            ArgumentException.ThrowIfNullOrEmpty(plainText);

            var key = DeriveKey();
            var nonce = RandomNumberGenerator.GetBytes(NonceSize);
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = new byte[plainBytes.Length];
            var tagBytes = new byte[TagSize];

            using var aesGcm = new AesGcm(key, TagSize);
            aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tagBytes);

            return $"{Prefix}{Convert.ToBase64String(nonce)}.{Convert.ToBase64String(cipherBytes)}.{Convert.ToBase64String(tagBytes)}";
        }

        /// <summary>
        /// 解密密文为明文
        /// </summary>
        /// <param name="encrypted">encv1 包装的密文</param>
        /// <returns>明文；输入为空/非本系统格式（历史明文）/解密失败时返回 null</returns>
        public string? Decrypt(string encrypted)
        {
            if (string.IsNullOrEmpty(encrypted) || !encrypted.StartsWith(Prefix, StringComparison.Ordinal))
            {
                return null;
            }

            try
            {
                var parts = encrypted[Prefix.Length..].Split('.');
                if (parts.Length != 3)
                {
                    return null;
                }

                var key = DeriveKey();
                var nonceBytes = Convert.FromBase64String(parts[0]);
                var cipherBytes = Convert.FromBase64String(parts[1]);
                var tagBytes = Convert.FromBase64String(parts[2]);
                var plainBytes = new byte[cipherBytes.Length];

                using var aesGcm = new AesGcm(key, TagSize);
                aesGcm.Decrypt(nonceBytes, cipherBytes, tagBytes, plainBytes);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (CryptographicException)
            {
                return null;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        /// <summary>
        /// 生成新 AppSecret（32 字节密码学随机数，Base64）
        /// </summary>
        /// <returns>明文密钥（仅在创建/重置时返回一次）</returns>
        public static string GenerateSecret()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }
    }
}
