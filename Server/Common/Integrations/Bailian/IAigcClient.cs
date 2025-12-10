namespace Common.Integrations.Bailian
{
    /// <summary>
    /// AIGC 客户端接口
    /// </summary>
    public interface IAigcClient
    {
        /// <summary>
        /// 发送聊天请求（非流式）
        /// </summary>
        Task<AigcResponseDto> ChatAsync(AigcRequestDto request, CancellationToken ct = default);
    }
}