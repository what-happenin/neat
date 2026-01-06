
// 智能精炼 - 模板管理 API

// 获取模板分页列表
export const getTemplatePage = (params) => {
    return useHttp({
        method: 'get',
        url: '/api/data-org/refine/templates',
        params
    })
}

// 获取模板详情
export const getTemplate = (id) => {
    return useHttp({
        method: 'get',
        url: `/api/data-org/refine/templates/${id}`
    })
}

// 新建模板
export const createTemplate = (data) => {
    return useHttp({
        method: 'post',
        url: '/api/data-org/refine/templates',
        data
    })
}

// 更新模板
export const updateTemplate = (id, data) => {
    return useHttp({
        method: 'put',
        url: `/api/data-org/refine/templates/${id}`,
        data
    })
}

// 删除模板
export const deleteTemplate = (id) => {
    return useHttp({
        method: 'delete',
        url: `/api/data-org/refine/templates/${id}`
    })
}

// 根据分组获取模板列表
export const getTemplatesByGroup = (groupId) => {
    return useHttp({
        method: 'get',
        url: '/api/data-org/refine/templates/by-group',
        params: { groupId }
    })
}
