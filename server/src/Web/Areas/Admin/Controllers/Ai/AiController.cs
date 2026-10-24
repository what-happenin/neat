using Contracts.Modules.Ai;
using Domain.Dtos.Ai;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        /// AI 文生图（服务端任务式轮询）
        /// </summary>
        /// <param name="request">图片描述与尺寸</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>图片 URL 列表</returns>
        [HttpPost("image")]
        public async Task<ActionResult<AiImageResponseDto>> GenerateImage([FromBody] AiImageRequestDto request, CancellationToken ct)
            => Ok(await _aiService.GenerateImageAsync(request, ct));
    }
}