using System.Text.Json;
using Contracts.Modules.Ai;
using Domain.Dtos.Ai;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Filters;

namespace Web.Areas.Admin.Controllers.Ai
{
    /// <summary>
    /// AI 能力控制器：对话与文生图入口（Provider 细节由 AiService 屏蔽）
    /// </summary>
    [Area("Admin")]
    [ApiController]
    [Route("api/admin/ai")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize]
    public class AiController(IAiService aiService) : ControllerBase
    {
        /// <summary>
        /// SSE 事件体序列化选项：camelCase，与前端解析对齐
        /// </summary>
        private static readonly JsonSerializerOptions SseJsonOptions = new(JsonSerializerDefaults.Web);

        private readonly IAiService _aiService = aiService;

        /// <summary>
        /// AI 对话（非流式）
        /// </summary>
        /// <param name="request">消息历史（最后一条为当前输入）</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>助手回复</returns>
        [HttpPost("chat")]
        public async Task<ActionResult<AiChatResponseDto>> Chat([FromBody] AiChatRequestDto request, CancellationToken ct)
            => Ok(await _aiService.ChatAsync(request, ct));

        /// <summary>
        /// AI 对话（流式 SSE）：事件头为 reasoning / content / done / error
        /// </summary>
        /// <param name="request">消息历史（最后一条为当前输入）</param>
        /// <param name="ct">取消令牌（客户端断开时触发）</param>
        /// <returns>无返回值：内容通过 text/event-stream 逐帧写出</returns>
        /// <remarks>
        /// 标记 [NoResponseAudit]：跳过全局审计的响应体捕获（否则 Body 被换成 MemoryStream，
        /// 整个流会被缓冲到结束才写出，前端就看不到逐字效果）。
        /// </remarks>
        [HttpPost("chat/stream")]
        [NoResponseAudit]
        public async Task ChatStream([FromBody] AiChatRequestDto request, CancellationToken ct)
        {
            Response.ContentType = "text/event-stream; charset=utf-8";
            Response.Headers.CacheControl = "no-cache";
            // 关闭 Nginx 等反向代理的响应缓冲，保证逐帧到达
            Response.Headers["X-Accel-Buffering"] = "no";

            var started = false;
            try
            {
                await foreach (var evt in _aiService.ChatStreamAsync(request, ct))
                {
                    await WriteSseEventAsync(evt, ct);
                    started = true;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // 用户点「停止生成」：前端已 abort，无需再写任何内容
            }
            catch (Exception ex) when (started)
            {
                // 已输出过事件（状态码已提交），只能以 error 事件告知前端
                await WriteSseEventAsync(new AiChatStreamEventDto
                {
                    Type = "error",
                    Code = "Ai.Chat.StreamAborted",
                    Message = ex.Message
                }, ct);
            }
        }

        /// <summary>
        /// 写出单帧 SSE（event + data 两行 + 空行分隔），并立即 flush
        /// </summary>
        /// <param name="evt">事件内容（Type 作为事件名）</param>
        /// <param name="ct">取消令牌</param>
        private async Task WriteSseEventAsync(AiChatStreamEventDto evt, CancellationToken ct)
        {
            var payload = JsonSerializer.Serialize(evt, SseJsonOptions);
            await Response.WriteAsync($"event: {evt.Type}\ndata: {payload}\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }

        /// <summary>
        /// AI 文生图（服务端任务式轮询）
        /// </summary>
        /// <param name="request">图片描述与尺寸</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>图片 URL 列表（已转存到站内存储）</returns>
        [HttpPost("image")]
        public async Task<ActionResult<AiImageResponseDto>> GenerateImage([FromBody] AiImageRequestDto request, CancellationToken ct)
            => Ok(await _aiService.GenerateImageAsync(request, ct));
    }
}
