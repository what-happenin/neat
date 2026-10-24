// 异步导入作业轮询（ImportDialog 配 pollUrl 时使用）
// 说明：上传接口返回 { taskId } 后，每 2 秒查询 pollUrl?taskId=xxx 直到 done/failed；
// 轮询请求失败（网络抖动）仅跳过本轮，不中断；调用方关闭/卸载时必须 stop 清理定时器。

import { ref } from 'vue'
import service from '@/request/http'

/** 异步导入作业状态（与后端 import status 接口对齐，字段可选以兼容不同后端实现） */
export interface ImportPollStatus {
  /** 作业状态 */
  status?: 'running' | 'done' | 'failed'
  /** 提示信息 */
  message?: string
  /** 新增条数 */
  inserted?: number
  /** 更新条数 */
  updated?: number
}

/** useImportPoll 选项 */
export interface UseImportPollOptions {
  /** 状态查询地址 */
  pollUrl: string
  /** 作业完成（done）回调，携带最终状态 */
  onDone: (status: ImportPollStatus) => void
  /** 作业失败（failed）回调，携带错误提示 */
  onFailed: (message: string) => void
}

/**
 * 异步导入作业轮询
 * @example
 * const { polling, pollMessage, start, stop } = useImportPoll({
 *   pollUrl: '/api/admin/system/areas/import/status',
 *   onDone: (s) => finishImport(s),
 *   onFailed: (msg) => proxy.$message.error(msg),
 * })
 */
export function useImportPoll(options: UseImportPollOptions) {
  const polling = ref(false)
  const pollMessage = ref('')
  let pollTimer: number | null = null

  function start(taskId: string) {
    stop()
    polling.value = true
    pollMessage.value = '文件已上传，正在导入…'
    pollTimer = window.setInterval(async () => {
      try {
        const res = await service<unknown>({
          method: 'get',
          url: `${options.pollUrl}?taskId=${encodeURIComponent(taskId)}`,
          returnRaw: true,
        })
        const status = res.data as ImportPollStatus
        if (status.status === 'done') {
          stop()
          options.onDone(status)
        }
        else if (status.status === 'failed') {
          stop()
          options.onFailed(status.message || '导入失败')
        }
        // running 或未知状态：继续轮询
      }
      catch {
        // 轮询失败（网络抖动等）：继续下一轮，不中断导入流程
      }
    }, 2000)
  }

  function stop() {
    if (pollTimer) {
      window.clearInterval(pollTimer)
      pollTimer = null
    }
    polling.value = false
  }

  return { polling, pollMessage, start, stop }
}
