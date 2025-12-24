namespace Common.Infrastructure.Security.Crypto
{
    /// <summary>
    /// 加密服务接口
    /// </summary>
    public interface IEncryptionService
    {
        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="nonce">加密使用的随机串初始化向量</param>
        /// <param name="ciphertext">Base64编码后的密文</param>
        /// <param name="associatedData">附加数据包(可为空)</param>
        /// <param name="key">密钥</param>
        /// <returns>明文</returns>
        string Decrypt(string nonce, string ciphertext, string associatedData, string key);
    }
}
