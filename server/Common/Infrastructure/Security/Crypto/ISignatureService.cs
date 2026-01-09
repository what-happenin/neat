using System.Security.Cryptography;

namespace Common.Infrastructure.Security.Crypto
{
    /// <summary>
    /// 签名服务接口
    /// </summary>
    public interface ISignatureService
    {
        /// <summary>
        /// 数据签名
        /// </summary>
        /// <param name="data">待签名数据</param>
        /// <param name="privateKey">私钥(Base64)</param>
        /// <returns>签名(Base64)</returns>
        string Sign(string data, string privateKey);

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="data">待验证数据</param>
        /// <param name="sign">签名(Base64)</param>
        /// <param name="publicKey">公钥(Base64)</param>
        /// <returns>是否验证通过</returns>
        bool Verify(string data, string sign, string publicKey);

        /// <summary>
        /// 数据签名 (使用RSA对象)
        /// </summary>
        string Sign(RSA rsa, string data);

        /// <summary>
        /// 验证签名 (使用RSA对象)
        /// </summary>
        bool Verify(RSA rsa, string data, string sign);
    }
}
