// 数字整理相关 API

// 创建精炼任务
export const createRefineTask = (meta) => {
    return useHttp({
        method: 'post',
        url: '/api/data-org/refine/tasks',
        data: meta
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
