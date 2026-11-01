import type { AiChatMessageDto } from '@/api/generated/system'
import { getBaseApi } from '@/config'
import { getToken } from '@/utils/auth'
import { getItem, STORAGE_KEYS } from '@/utils/storage'

/**
 * AI 对话流式（SSE）消费器。
 * ------------------------------------------------------------------
 * 为什么不用 axios：浏览器 XHR 无法读取增量响应，打字机效果必须走 fetch + ReadableStream。
 * 为什么不复用 EventSource：EventSource 只支持 GET 且不能带自定义请求头；对话是 POST +
 * 消息历史，因此手写 fetch 并用 fetch 流自行解析 `event:` / `data:` 帧。
 *
 * 鉴权：手工带 Authorization（与 request/http.ts 同口径）。若返回 401（令牌过期），
 * 直接抛 AiStreamUnavailableError，由调用方回落到非流式接口——那条路走 axios 拦截器，
 * 自带 token 刷新与登出处理，避免这里再造一套刷新逻辑。
 */

/** 流式事件回调 */
export interface ChatStreamHandlers {
  /** 思考增量（reasoning_content，模型不支持时不触发） */
  onReasoning?: (delta: string) => void
  /** 正文增量 */
  onContent?: (delta: string) => void
  /** 正常结束 */
  onDone?: (info: { model?: string, elapsedMs?: number }) => void
}

/** 流式通道不可用（404/401/网络错误）：调用方应回落到非流式接口 */
export class AiStreamUnavailableError extends Error {
  constructor(message: string) {
    super(message)
    this.name = 'AiStreamUnavailableError'
  }
}

/** 单帧 SSE 的解析结果 */
interface SseFrame {
  event: string
  data: string
}

/** 解析一个 `\n\n` 分隔的帧块 */
function parseFrame(block: string): SseFrame | null {
  let event = 'message'
  const dataLines: string[] = []
  for (const rawLine of block.split('\n')) {
    const line = rawLine.trimEnd()
    if (!line || line.startsWith(':'))
      continue
    if (line.startsWith('event:'))
      event = line.slice(6).trim()
    else if (line.startsWith('data:'))
      dataLines.push(line.slice(5).trim())
  }
  return dataLines.length > 0 ? { event, data: dataLines.join('\n') } : null
}

/** 读取业务错误文案（error 事件 / 非 2xx 响应体） */
function readErrorMessage(data: string): string {
  try {
    const parsed = JSON.parse(data) as { message?: string }
    return parsed.message || data
  }
  catch {
    return data || '请求失败'
  }
}

/** 发起流式对话；正常结束返回，业务错误抛 Error，通道不可用抛 AiStreamUnavailableError */
export async function streamChat(
  messages: AiChatMessageDto[],
  handlers: ChatStreamHandlers,
  signal?: AbortSignal,
): Promise<void> {
  const token = getToken()
  let response: Response
  try {
    response = await fetch(`${getBaseApi()}/api/admin/ai/chat/stream`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json;charset=utf-8',
        'Accept': 'text/event-stream',
        'Accept-Language': getItem(STORAGE_KEYS.lang) || 'zh-CN',
        ...(token?.accessToken ? { Authorization: `Bearer ${token.accessToken}` } : {}),
      },
      body: JSON.stringify({ messages }),
      signal,
    })
  }
  catch (error) {
    // 用户主动中断照常抛出，交由调用方区分；其余按通道不可用处理（回落非流式）
    if (error instanceof DOMException && error.name === 'AbortError')
      throw error
    throw new AiStreamUnavailableError('流式通道不可用')
  }

  if (response.status === 401 || response.status === 404 || response.status === 405)
    throw new AiStreamUnavailableError(`流式通道不可用（HTTP ${response.status}）`)
  if (!response.ok || !response.body)
    throw new AiStreamUnavailableError(readErrorMessage(await response.text().catch(() => '')))

  const reader = response.body.getReader()
  const decoder = new TextDecoder()
  let buffer = ''
  let done = false

  while (!done) {
    const chunk = await reader.read()
    if (chunk.done)
      break
    buffer += decoder.decode(chunk.value, { stream: true })

    // SSE 以空行分帧；最后一段可能不完整，留在 buffer 里等下一块
    let boundary = buffer.indexOf('\n\n')
    while (boundary >= 0) {
      const frame = parseFrame(buffer.slice(0, boundary))
      buffer = buffer.slice(boundary + 2)
      boundary = buffer.indexOf('\n\n')
      if (!frame)
        continue

      if (frame.event === 'reasoning') {
        handlers.onReasoning?.(JSON.parse(frame.data).delta ?? '')
      }
      else if (frame.event === 'content') {
        handlers.onContent?.(JSON.parse(frame.data).delta ?? '')
      }
      else if (frame.event === 'done') {
        const info = JSON.parse(frame.data) as { model?: string, elapsedMs?: number }
        handlers.onDone?.(info)
        done = true
      }
      else if (frame.event === 'error') {
        throw new Error(readErrorMessage(frame.data))
      }
    }
  }
}
