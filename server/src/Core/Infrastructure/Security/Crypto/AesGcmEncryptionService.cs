using System.Security.Cryptography;
using System.Text;

namespace Core.Infrastructure.Security.Crypto
{
    /// <summary>
    /// 基于AEAD_AES_256_GCM的加密服务
    /// </summary>
    public class AesGcmEncryptionService : IEncryptionService
    {
        public string Decrypt(string nonce, string ciphertext, string associatedData, string key)
        {
            if (string.IsNullOrEmpty(nonce))
            {
                throw new ArgumentNullException(nameof(nonce));
            }

            if (string.IsNullOrEmpty(ciphertext))
            {
                throw new ArgumentNullException(nameof(ciphertext));
            }

            if (string.IsNullOrEmpty(associatedData))
            {
                throw new ArgumentNullException(nameof(associatedData));
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key));
            }

            using var aesGcm = new AesGcm(Encoding.UTF8.GetBytes(key), 256);
            var nonceBytes = Encoding.UTF8.GetBytes(nonce);
            var ciphertextWithTagBytes = Convert.FromBase64String(ciphertext);
            var ciphertextBytes = ciphertextWithTagBytes[0..^16]; // 排除尾部16字节
            var tagBytes = ciphertextWithTagBytes[^16..]; // 获取尾部16字节
            var plaintextBytes = new byte[ciphertextBytes.Length];
            var associatedDataBytes = Encoding.UTF8.GetBytes(associatedData);
            aesGcm.Decrypt(nonceBytes, ciphertextBytes, tagBytes, plaintextBytes, associatedDataBytes);
            return Encoding.UTF8.GetString(plaintextBytes);
        }
    }
}
