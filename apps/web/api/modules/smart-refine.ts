// 数字整理相关 API
import { useHttp } from '@/composables/useHttp'

// 获取任务详情
export function getRefineTaskDetails(id: string) {
  return useHttp({
    method: 'get',
    url: `/api/data-org/refine/tasks/${id}`,
  })
}

// 创建精炼任务
export function createRefineTask(meta: any) {
  return useHttp({
    method: 'post',
    url: '/api/data-org/refine/tasks',
    data: meta,
  })
}

// 获取精炼任务列表
export function getRefineTaskList(params: any) {
  return useHttp({
    method: 'get',
    url: '/api/data-org/refine/tasks',
    params,
  })
}

// 删除精炼任务
export function deleteRefineTask(id: string) {
  return useHttp({
    method: 'delete',
    url: `/api/data-org/refine/tasks/${id}`,
  })
}

// 启动精炼任务
export function startRefineTask(id: string) {
  return useHttp({
    method: 'post',
    url: `/api/data-org/refine/tasks/${id}/start`,
  })
}

export function getRefineTaskResult(id: string, params: any) {
  return useHttp({
    method: 'get',
    url: `/api/data-org/refine/tasks/${id}/result`,
    params,
  })
}

export function downloadRefineTaskResult(id: string) {
  return useHttp({
    method: 'get',
    url: `/api/data-org/refine/tasks/${id}/download`,
    responseType: 'blob',
  })
}

// 分析模板
export function analyzeTemplate(fileId: string) {
  return useHttp({
    method: 'post',
    url: `/api/data-org/refine/template/analyze?fileId=${fileId}`,
  })
}

// 获取任务统计数据
export function getRefineTaskStatistics(id: string) {
  return useHttp({
    method: 'get',
    url: `/api/data-org/refine/tasks/${id}/statistics`,
  })
}

// 获取全局统计数据
export function getRefineGlobalStatistics(params: any) {
  return useHttp({
    method: 'get',
    url: '/api/data-org/refine/stats/summary',
    params,
  })
}
