import { onUnmounted, ref } from 'vue'
import { getRefineTaskResult } from '@/api'
import realtime from '../../utils/realtime'

/**
 * 智能精炼任务监控 Hook
 * 负责处理 Realtime (SignalR) 和 轮询 (Polling) 逻辑
 */
export function useRefineTaskMonitor() {
  const processingStatus = ref<string>('') // 'queueing', 'processing', 'completed', 'failed'
  const uploadProgress = ref<number>(0)
  const processingLogs = ref<Array<{ time: string, msg: string }>>([])
  const monitorErrorMsg = ref<string>('')

  let cleanupListeners: (() => void) | null = null
  let pollTimer: any = null
  let currentJid: string | null = null

  const stopMonitoring = () => {
    if (cleanupListeners) {
      cleanupListeners()
      cleanupListeners = null
    }
    if (pollTimer) {
      clearTimeout(pollTimer)
      pollTimer = null
    }
    realtime.close()
    currentJid = null
  }

  const handleCompletion = (status: string, onCompleted?: () => void) => {
    if (status === 'Succeeded' || status === 'PartiallySucceeded') {
      processingStatus.value = 'completed'
      uploadProgress.value = 100
      stopMonitoring() // Stop polling and realtime
      if (onCompleted)
        onCompleted()
    }
    else if (status === 'Failed') {
      processingStatus.value = 'failed'
      monitorErrorMsg.value = '任务执行失败'
      stopMonitoring()
    }
  }

  const pollProgress = async (jid: string, onCompleted?: () => void) => {
    if (currentJid !== jid)
      return

    try {
      // 仅查询极少量数据以获取状态
      const res = await getRefineTaskResult(jid, { pageIndex: 1, pageSize: 1 })
      const data = res.data || res

      if (data) {
        // 更新进度
        if (data.progress !== undefined) {
          uploadProgress.value = data.progress
        }

        // 更新状态
        if (data.status === 'Succeeded' || data.status === 'PartiallySucceeded' || data.status === 'Failed') {
          handleCompletion(data.status, onCompleted)
          return
        }
      }
    }
    catch (e) {
      // Ignore polling errors
    }

    // 继续轮询 (5秒间隔)
    if (processingStatus.value !== 'completed' && processingStatus.value !== 'failed' && currentJid === jid) {
      pollTimer = setTimeout(() => pollProgress(jid, onCompleted), 5000)
    }
  }

  const startMonitoring = (jid: string, onCompleted?: () => void) => {
    stopMonitoring()
    currentJid = jid
    monitorErrorMsg.value = ''

    // 1. Realtime setup
    realtime.connect()

    const onLog = (data: any) => {
      if (data.jobId == jid) {
        processingLogs.value.push({
          time: data.time,
          msg: data.msg,
        })
      }
    }

    const onProgress = (data: any) => {
      if (data.jobId == jid) {
        uploadProgress.value = data.progress
      }
    }

    const onRealtimeCompleted = (data: any) => {
      if (data.jobId == jid) {
        handleCompletion(data.status, onCompleted)
      }
    }

    realtime.on('job.log', onLog)
    realtime.on('job.progress', onProgress)
    realtime.on('job.completed', onRealtimeCompleted)

    cleanupListeners = () => {
      realtime.off('job.log', onLog)
      realtime.off('job.progress', onProgress)
      realtime.off('job.completed', onRealtimeCompleted)
    }

    // 2. Polling setup (fallback)
    pollProgress(jid, onCompleted)
  }

  const resetMonitor = () => {
    processingStatus.value = ''
    uploadProgress.value = 0
    processingLogs.value = []
    monitorErrorMsg.value = ''
    stopMonitoring()
  }

  onUnmounted(() => {
    stopMonitoring()
  })

  return {
    processingStatus,
    uploadProgress,
    processingLogs,
    monitorErrorMsg,
    startMonitoring,
    stopMonitoring,
    resetMonitor,
  }
}
