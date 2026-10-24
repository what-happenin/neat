using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

namespace Core.Infrastructure.Security.Hash
{
    /// <summary>
    /// MD5哈希服务实现
    /// </summary>
    [SuppressMessage("Security", "CA5351:Do Not Use Broken Cryptographic Algorithms",
        Justification = "本类仅用 MD5 生成非安全用途的短哈希/校验值（Hash16/Hash32/Hash64/Compute），不作为密码学安全保证；签名与加密统一使用 SHA256/RSA。")]
    public class Md5HashingService : IMd5HashingService
    {
        public string Hash16(string? input)
        {
            if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(input));
                string t2 = BitConverter.ToString(hash, 4, 8);
                t2 = t2.Replace("-", string.Empty);
                return t2;
            }
            return string.Empty;
        }

        public string Hash32(string? input = "")
        {
            string pwd = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
                {
                    byte[] s = MD5.HashData(Encoding.UTF8.GetBytes(input));
                    foreach (var item in s)
                    {
                        pwd = string.Concat(pwd, item.ToString("X2"));
                    }
                }
            }
            catch
            {
                throw new Exception($"错误的 input 字符串:【{input}】");
            }
            return pwd;
        }

        public string Hash64(string? input)
        {
            if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                byte[] s = MD5.HashData(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(s);
            }
            return string.Empty;
        }

        public string Compute(string? input)
        {
            if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                var hash = MD5.HashData(Encoding.UTF8.GetBytes(input));
                return Convert.ToHexString(hash);
            }
            return string.Empty;
        }
    }
}
