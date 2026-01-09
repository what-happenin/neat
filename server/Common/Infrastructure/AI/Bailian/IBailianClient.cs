using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Common.Infrastructure.Bailian;
namespace Common.Infrastructure.AI.Bailian
{
    /// <summary>
    /// 阿里云百炼通用客户端抽象（对话为主，预留流式）。
    /// </summary>
    public interface IBailianClient
    {
        /// <summary>
        /// 发送聊天请求（非流式）
        /// </summary>
        Task<BailianResponseDto> ChatAsync(BailianRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// 流式聊天（可选，MVP可不实现具体流式解析，先返回文本分片）
        /// </summary>
        IAsyncEnumerable<string> ChatStreamAsync(BailianRequestDto request, CancellationToken ct = default);
    }
}

