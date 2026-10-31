/**
 * AI 助手功能开关。
 *
 * CHAT_ATTACHMENT_ENABLED：对话输入区的图片/视频附件入口。
 * 关闭原因：附件当前只是上传到 file-assets 后在正文拼一句 `[附件：N 个]`，
 * 图片内容并未进入模型请求（后端 AiChatMessageDto 只有 role/content），
 * 属于「能传不能用」，先隐藏入口止血。
 * 恢复条件：后端支持多模态内容项（图片走 Content 项传给视觉模型）后改为 true。
 */
export const CHAT_ATTACHMENT_ENABLED = false
