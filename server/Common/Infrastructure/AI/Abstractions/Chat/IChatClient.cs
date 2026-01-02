using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Infrastructure.AI.Abstractions.Chat
{
    /// <summary>
    /// 定义通用的聊天模型客户端接口。
    /// 提供统一的对话生成能力，屏蔽底层模型差异。
    /// </summary>
    public interface IChatClient
    {
        /// <summary>
        /// 异步发送聊天请求并获取完整响应（非流式）。
        /// </summary>
        /// <param name="request">聊天请求参数，包含模型、消息历史等。</param>
        /// <param name="ct">取消令牌。</param>
        /// <returns>包含生成结果的响应对象。</returns>
        Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default);

        /// <summary>
        /// 异步发送聊天请求并获取流式响应。
        /// 适用于实时显示生成内容的场景。
        /// </summary>
        /// <param name="request">聊天请求参数，包含模型、消息历史等。</param>
        /// <param name="ct">取消令牌。</param>
        /// <returns>异步枚举的字符串流，通常是生成的文本片段。</returns>
        IAsyncEnumerable<string> ChatStreamAsync(ChatRequest request, CancellationToken ct = default);
    }
}
