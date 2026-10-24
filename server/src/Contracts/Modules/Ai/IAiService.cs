using Domain.Dtos.Ai;

namespace Contracts.Modules.Ai
{
    /// <summary>
    /// AI 能力服务接口：统一收口对话与文生图，屏蔽底层 Provider 差异
    /// </summary>
    public interface IAiService
    {
        /// <summary>
        /// 对话（非流式）：按消息历史生成助手回复
        /// </summary>
        /// <param name="request">对话请求（含消息历史）</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>助手回复内容</returns>
        Task<AiChatResponseDto> ChatAsync(AiChatRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// 文生图：按描述生成图片
        /// </summary>
        /// <param name="request">文生图请求（描述/尺寸）</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>图片 URL 列表</returns>
        Task<AiImageResponseDto> GenerateImageAsync(AiImageRequestDto request, CancellationToken ct = default);
    }
}