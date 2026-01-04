import { ref, onUnmounted } from 'vue'
import realtime from '../../utils/realtime'
import { getRefineTaskResult } from '../../api/smart-refine'

/**
 * 智能精炼任务监控 Hook
 * 负责处理 Realtime (SignalR) 和 轮询 (Polling) 逻辑
 */
export const useRefineTaskMonitor = () => {
    const processingStatus = ref('') // 'queueing', 'processing', 'completed', 'failed'
    const uploadProgress = ref(0)
    const processingLogs = ref([])
    const monitorErrorMsg = ref('')
    
    let cleanupListeners = null
    let pollTimer = null
    let currentJid = null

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

    const handleCompletion = (status, onCompleted) => {
        if (status === 'Succeeded' || status === 'PartiallySucceeded') {
            processingStatus.value = 'completed'
            uploadProgress.value = 100
            stopMonitoring() // Stop polling and realtime
            if (onCompleted) onCompleted()
        } else if (status === 'Failed') {
            processingStatus.value = 'failed'
            monitorErrorMsg.value = '任务执行失败'
            stopMonitoring()
        }
    }

    const pollProgress = async (jid, onCompleted) => {
        if (currentJid !== jid) return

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
        } catch (e) {
            // Ignore polling errors
        }

        // 继续轮询 (5秒间隔)
        if (processingStatus.value !== 'completed' && processingStatus.value !== 'failed' && currentJid === jid) {
            pollTimer = setTimeout(() => pollProgress(jid, onCompleted), 5000)
        }
    }

    const startMonitoring = (jid, onCompleted) => {
        stopMonitoring()
        currentJid = jid
        monitorErrorMsg.value = ''
        
        // 1. Realtime setup
        realtime.connect()
        
        const onLog = (data) => {
            if (data.jobId == jid) {
                processingLogs.value.push({
                    time: data.time,
                    msg: data.msg
                })
            }
        }

        const onProgress = (data) => {
            if (data.jobId == jid) {
                uploadProgress.value = data.progress
            }
        }

        const onRealtimeCompleted = (data) => {
            if (data.jobId == jid) {
                handleCompletion(data.status === 'Succeeded' ? 'Succeeded' : 'Failed', onCompleted)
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
        resetMonitor
    }
}
