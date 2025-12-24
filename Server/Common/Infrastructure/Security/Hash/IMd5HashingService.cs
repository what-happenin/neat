namespace Common.Infrastructure.Security.Hash
{
    /// <summary>
    /// MD5哈希服务接口 (仅用于校验，非安全加密)
    /// </summary>
    public interface IMd5HashingService
    {
        /// <summary>
        /// 16位MD5
        /// </summary>
        string Hash16(string? input);

        /// <summary>
        /// 32位MD5
        /// </summary>
        string Hash32(string? input);

        /// <summary>
        /// 64位MD5
        /// </summary>
        string Hash64(string? input);

        /// <summary>
        /// 标准MD5计算
        /// </summary>
        string Compute(string? input);
    }
}
