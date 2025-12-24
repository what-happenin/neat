using System.Security.Cryptography;
using System.Text;

namespace Common.Infrastructure.Security.Hash
{
    /// <summary>
    /// MD5哈希服务实现
    /// </summary>
    public class Md5HashingService : IMd5HashingService
    {
        public string Hash16(string? input)
        {
             if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                using var md5 = MD5.Create();
                string t2 = BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(input)), 4, 8);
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
                    using var md5 = MD5.Create();
                    byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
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
                using var md5 = MD5.Create();
                byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(s);
            }
            return string.Empty;
        }

        public string Compute(string? input)
        {
             if (!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                using var md5 = MD5.Create();
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "");
            }
            return string.Empty;
        }
    }
}
