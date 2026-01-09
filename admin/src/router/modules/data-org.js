// 数字整理模块路由
export default [
    {
        path: '/data-org/workspace',
        component: () => import('@/pages/data-org/workspace.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/data-org/import/list',
        component: () => import('@/pages/data-org/import/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/data-org/import/history',
        component: () => import('@/pages/data-org/import/history.vue'),
        meta: { requiresAuth: true }
    }
]
