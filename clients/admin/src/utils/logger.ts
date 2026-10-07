import { getJson, setJson } from './storage'
import config from '/public/config.js'

/**
 * 前端统一日志器（P1）
 *
 * 目的：补后端盲区的"前端运行时异常"（JS 未捕获异常 / Vue 渲染错误 / unhandledrejection），
 * 明文批量上报到后端 `POST /api/client/logs`，写入 Serilog 文件/Seq，供 AI 与后端日志同管道阅读。
 *
 * 设计要点：
 * - 明文队列持久化到 localStorage：断网/刷新不丢，且明文可取（不走 logan 加密上报，规避格式坑）。
 * - 上报用原生 fetch（不经 axios / 不带 token）：日志常发生于未登录/登录页，后端 AllowAnonymous。
 * - 批量 + 定时上报 + 失败回写重试，队列上限 500 条防止无限膨胀。
 * - 开发环境同时输出 console，方便本地直观排查。
 *
 * 遵守红线：**不重复上报请求/错误请求日志**（后端 GlobalRequestFilter 已记录），只报后端看不到的盲区。
 */

/** 日志级别（与后端 ClientLogEntryDto.Level 对应，小写） */
export type LogLevel = 'trace' | 'debug' | 'info' | 'warn' | 'error' | 'fatal'

/** 单条前端日志 */
export interface ClientLogEntry {
  level: LogLevel
  message: string
  stack?: string
  module?: string
  documentUri?: string
  line?: number
  column?: number
  occurredAt?: string
}

/** localStorage 键：待上报的明文日志队列 */
const QUEUE_KEY = 'neat_admin_client_logs_queue'
/** 攒够 N 条立即上报 */
const FLUSH_THRESHOLD = 10
/** 定时上报间隔（毫秒） */
const FLUSH_INTERVAL = 5_000
/** 单次上报条数上限（与后端熔断对齐） */
const MAX_BATCH = 200
/** 本地队列上限（超出丢弃最旧的） */
const MAX_QUEUE = 500

/** 读取本地明文队列 */
function getQueue(): ClientLogEntry[] {
  return getJson<ClientLogEntry[]>(QUEUE_KEY, []) ?? []
}

/** 写入本地明文队列 */
function persist(queue: ClientLogEntry[]): void {
  setJson(QUEUE_KEY, queue)
}

/** 定时上报计时器（避免重复起） */
let timer: ReturnType<typeof setTimeout> | null = null

/** 排程一次 flush（定时器只起一个） */
function scheduleFlush(): void {
  if (timer)
    return
  timer = setTimeout(() => {
    timer = null
    void flush()
  }, FLUSH_INTERVAL)
}

/** 失败时回写队列（供下次重试），超上限丢弃最旧 */
function requeue(batch: ClientLogEntry[]): void {
  const remaining = getQueue()
  remaining.unshift(...batch)
  persist(remaining.slice(-MAX_QUEUE))
}

/** 上报本地队列中的明文日志 */
async function flush(): Promise<void> {
  const queue = getQueue()
  if (queue.length === 0)
    return

  const batch = queue.slice(0, MAX_BATCH)
  persist(queue.slice(batch.length))

  try {
    const res = await fetch(`${config.baseApi}/api/client/logs`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(batch),
      keepalive: true, // 页面关闭/跳转时尽量发出
    })
    if (!res.ok)
      requeue(batch)
  }
  catch {
    requeue(batch)
  }
}

/** 入队一条日志 */
function push(entry: ClientLogEntry): void {
  const queue = getQueue()
  queue.push({ ...entry, occurredAt: entry.occurredAt ?? new Date().toISOString() })
  persist(queue.slice(-MAX_QUEUE))

  scheduleFlush()
  if (queue.length >= FLUSH_THRESHOLD)
    void flush()
}

/** 把 unknown 转成可读堆栈/信息 */
function describeError(error: unknown): string {
  if (error instanceof Error)
    return error.stack ?? error.message
  return String(error)
}

/**
 * 统一 logger
 */
export const logger = {
  /** 错误（JS 异常 / Vue 渲染错误 / 组件错误），自动带上堆栈 */
  error(message: string, error?: unknown, extra?: Partial<ClientLogEntry>): void {
    if (import.meta.env.DEV)
      console.error('[client]', message, error)
    push({
      level: 'error',
      message,
      ...(error ? { stack: describeError(error) } : {}),
      ...extra,
    })
  },
  warn(message: string, extra?: Partial<ClientLogEntry>): void {
    if (import.meta.env.DEV)
      console.warn('[client]', message)
    push({ level: 'warn', message, ...extra })
  },
  info(message: string, extra?: Partial<ClientLogEntry>): void {
    if (import.meta.env.DEV)
      console.info('[client]', message)
    push({ level: 'info', message, ...extra })
  },
  debug(message: string, extra?: Partial<ClientLogEntry>): void {
    if (import.meta.env.DEV)
      console.debug('[client]', message)
    push({ level: 'debug', message, ...extra })
  },
  /** 主动上报本地积压（供需要的场景调用） */
  flush,
}

/**
 * 初始化前端日志上报：
 * - 上报历史积压；
 * - 页面卸载时尽量发出；
 * - 挂载全局 JS 未捕获异常监听（window.onerror / unhandledrejection）。
 */
export function initClientLogging(): void {
  // 上报上一轮遗留的积压
  void flush()

  // 页面关闭/跳转前尝试把未发的队列发出
  window.addEventListener('pagehide', () => {
    void flush()
  })

  // 同步运行时异常 / 资源加载错误
  window.addEventListener('error', (event) => {
    logger.error(event.message || 'uncaught error', event.error, {
      documentUri: event.filename || undefined,
      line: event.lineno || undefined,
      column: event.colno || undefined,
      module: window.location.pathname || undefined,
    })
  })

  // 未处理的 Promise 拒绝（async 异常）
  window.addEventListener('unhandledrejection', (event) => {
    logger.error('unhandledrejection', event.reason, {
      module: window.location.pathname || undefined,
    })
  })
}
