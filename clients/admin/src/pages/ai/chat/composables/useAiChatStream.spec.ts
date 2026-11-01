/**
 * useAiChatStream 单测：SSE 帧解析与降级判定
 *
 * 为什么值得测：这条链路手写解析 text/event-stream，出错的表现是「对话突然空回复 / 思考区不出现」，
 * 既不报错也不好复现；且它承担「流式不可用 → 回落非流式」的判定，判定写错会让 401 静默吞掉。
 *
 * 本文件锁定：
 *   1. reasoning / content / done 三类事件按到达顺序回调，done 携带 model；
 *   2. 一帧被网络切成多块（半帧）时仍能正确拼接；
 *   3. error 事件抛业务错误文案；
 *   4. 401/404 抛 AiStreamUnavailableError（调用方据此回落非流式）。
 */
import { afterEach, describe, expect, it, vi } from 'vitest'
import { AiStreamUnavailableError, streamChat } from './useAiChatStream'

// 让被测模块在 node 环境下不碰浏览器存储与真实 baseApi
vi.mock('@/config', () => ({ getBaseApi: () => '' }))
vi.mock('@/utils/auth', () => ({ getToken: () => ({ accessToken: 'token-1' }) }))
vi.mock('@/utils/storage', () => ({ getItem: () => 'zh-CN', STORAGE_KEYS: { lang: 'lang' } }))

/** 构造一个按块吐出的 SSE 响应 */
function sseResponse(chunks: string[], status = 200): Response {
  const encoder = new TextEncoder()
  const stream = new ReadableStream<Uint8Array>({
    start(controller) {
      for (const chunk of chunks)
        controller.enqueue(encoder.encode(chunk))
      controller.close()
    },
  })
  return new Response(stream, { status, headers: { 'Content-Type': 'text/event-stream' } })
}

function frame(event: string, data: Record<string, unknown>): string {
  return `event: ${event}\ndata: ${JSON.stringify(data)}\n\n`
}

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('streamChat', () => {
  it('按顺序回调思考/正文/结束事件', async () => {
    const payload = [
      frame('reasoning', { delta: '先想' }),
      frame('reasoning', { delta: '一下' }),
      frame('content', { delta: '答案' }),
      frame('done', { model: 'qwen3.8-flash', elapsedMs: 12 }),
    ].join('')
    vi.stubGlobal('fetch', vi.fn(async () => sseResponse([payload])))

    const reasoning: string[] = []
    const content: string[] = []
    let doneModel: string | undefined

    await streamChat([{ role: 'user', content: '你好' }], {
      onReasoning: delta => reasoning.push(delta),
      onContent: delta => content.push(delta),
      onDone: (info) => {
        doneModel = info.model
      },
    })

    expect(reasoning).toEqual(['先想', '一下'])
    expect(content).toEqual(['答案'])
    expect(doneModel).toBe('qwen3.8-flash')
  })

  it('一帧被切成多块时仍能正确拼接', async () => {
    // 故意在帧中间断开，模拟网络分块
    const chunks = ['event: reason', 'ing\ndata: {"delta":"半', '帧"}\n\nevent: content\ndata: {"delta":"x"}\n\n', frame('done', {})]
    vi.stubGlobal('fetch', vi.fn(async () => sseResponse(chunks)))

    const reasoning: string[] = []
    const content: string[] = []

    await streamChat([{ role: 'user', content: 'hi' }], {
      onReasoning: delta => reasoning.push(delta),
      onContent: delta => content.push(delta),
    })

    expect(reasoning).toEqual(['半帧'])
    expect(content).toEqual(['x'])
  })

  it('error 事件抛出业务错误文案', async () => {
    vi.stubGlobal('fetch', vi.fn(async () => sseResponse([
      frame('error', { code: 'Ai.Chat.EmptyResponse', message: '模型未返回内容' }),
    ])))

    await expect(streamChat([{ role: 'user', content: 'hi' }], {})).rejects.toThrow('模型未返回内容')
  })

  it.each([401, 404])('hTTP %i 视为通道不可用（触发非流式回落）', async (status) => {
    vi.stubGlobal('fetch', vi.fn(async () => new Response('', { status })))

    await expect(streamChat([{ role: 'user', content: 'hi' }], {})).rejects.toBeInstanceOf(AiStreamUnavailableError)
  })
})
