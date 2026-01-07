// 数字整理相关 API
import { useHttp } from '@/composables/useHttp'

// 获取任务详情
export const getRefineTaskDetails = (id) => {
    return useHttp({
        method: 'get',
        url: `/api/data-org/refine/tasks/${id}`
    })
}

// 创建精炼任务
export const createRefineTask = (meta) => {
    return useHttp({
        method: 'post',
        url: '/api/data-org/refine/tasks',
        data: meta
    })
}

// 获取精炼任务列表
export const getRefineTaskList = (params) => {
    return useHttp({
        method: 'get',
        url: '/api/data-org/refine/tasks',
        params
    })
}

// 删除精炼任务
export const deleteRefineTask = (id) => {
    return useHttp({
        method: 'delete',
        url: `/api/data-org/refine/tasks/${id}`
    })
}

// 启动精炼任务
export const startRefineTask = (id) => {
    return useHttp({
        method: 'post',
        url: `/api/data-org/refine/tasks/${id}/start`
    })
}

export const getRefineTaskResult = (id, params) => {
    return useHttp({
        method: 'get',
        url: `/api/data-org/refine/tasks/${id}/result`,
        params
    })
}

export const downloadRefineTaskResult = (id) => {
    return useHttp({
        method: 'get',
        url: `/api/data-org/refine/tasks/${id}/download`,
        responseType: 'blob'
    })
}

// 分析模板
export const analyzeTemplate = (fileId) => {
    return useHttp({
        method: 'post',
        url: `/api/data-org/refine/template/analyze?fileId=${fileId}`
    })
}

// 获取任务统计数据
export const getRefineTaskStatistics = (id) => {
    return useHttp({
        method: 'get',
        url: `/api/data-org/refine/tasks/${id}/statistics`
    })
}

// 获取全局统计数据
export const getRefineGlobalStatistics = (params) => {
    return useHttp({
        method: 'get',
        url: '/api/data-org/refine/stats/summary',
        params
    })
}
