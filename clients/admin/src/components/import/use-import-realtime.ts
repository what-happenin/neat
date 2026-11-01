// 异步导入作业实时等待（ImportDialog 配 realtimeDoneEvent 时使用）
// 说明：上传接口返回 { [jobIdField]: jobId } 后，订阅 done/failed/progress 实时事件并按 jobId 过滤，
// 实现「无轮询」的结果等待；调用方关闭/卸载时必须调 unsubscribe 退订。

import { ref } from 'vue'
import realtime from '@/utils/realtime'

/** job.* 实时事件载荷（与后端统一任务域推送字段对齐） */
export interface JobTaskRealtimePayload {
  jobId?: number | string
  status?: string
  progress?: number
  total?: number
  succeeded?: number
  failed?: number
  inserted?: number
  updated?: number
  message?: string
}

/** useImportRealtime 选项 */
export interface UseImportRealtimeOptions {
  /** 完成事件名（如 job.completed） */
  doneEvent: string
  /** 失败事件名（如 job.failed） */
  failedEvent: string
  /** 进度事件名（如 job.progress，可选：用于更新等待进度条百分比） */
  progressEvent?: string
  /** 进度回调（携带匹配当前任务的载荷） */
  onProgress?: (payload: JobTaskRealtimePayload) => void
  /** 完成回调（携带匹配当前任务的载荷） */
  onDone?: (payload: JobTaskRealtimePayload) => void
  /** 失败回调（携带匹配当前任务的载荷） */
  onFailed?: (payload: JobTaskRealtimePayload) => void
}

/**
 * 异步导入作业实时等待
 * @example
 * const { waiting, progressValue, subscribe, unsubscribe } = useImportRealtime({
 *   doneEvent: 'job.completed',
 *   failedEvent: 'job.failed',
 *   progressEvent: 'job.progress',
 *   onDone: (payload) => renderResult(payload),
 *   onFailed: (payload) => showError(payload.message),
 * })
 */
export function useImportRealtime(options: UseImportRealtimeOptions) {
  const waiting = ref(false)
  const progressValue = ref(0)
  let currentJobId = ''

  /** 事件是否属于当前等待中的任务（按 jobId 精确匹配，避免误收其它任务的同名事件） */
  function isCurrentJob(payload: JobTaskRealtimePayload | null | undefined): boolean {
    return !!payload && currentJobId !== '' && String(payload.jobId) === currentJobId
  }

  function handleProgress(data: unknown) {
    const p = (data || {}) as JobTaskRealtimePayload
    if (!isCurrentJob(p))
      return
    progressValue.value = p.progress ?? 0
    options.onProgress?.(p)
  }

  function handleDone(data: unknown) {
    const p = (data || {}) as JobTaskRealtimePayload
    if (!isCurrentJob(p))
      return
    unsubscribe()
    options.onDone?.(p)
  }

  function handleFailed(data: unknown) {
    const p = (data || {}) as JobTaskRealtimePayload
    if (!isCurrentJob(p))
      return
    unsubscribe()
    options.onFailed?.(p)
  }

  function subscribe(jobId: string) {
    unsubscribe()
    currentJobId = jobId
    waiting.value = true
    progressValue.value = 0
    // 确保实时长连接已建立（connect 幂等：已连接则直接复用既有 EventSource）
    realtime.connect()
    realtime.on(options.doneEvent, handleDone)
    realtime.on(options.failedEvent, handleFailed)
    if (options.progressEvent)
      realtime.on(options.progressEvent, handleProgress)
  }

  function unsubscribe() {
    waiting.value = false
    if (currentJobId === '')
      return
    realtime.off(options.doneEvent, handleDone)
    realtime.off(options.failedEvent, handleFailed)
    if (options.progressEvent)
      realtime.off(options.progressEvent, handleProgress)
    currentJobId = ''
  }

  return { waiting, progressValue, subscribe, unsubscribe }
}
