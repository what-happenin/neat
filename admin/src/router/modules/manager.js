/**
 * 管理员模块路由
 */
const ManagerRoutes = [
    {
        path: '/manager/password',
        component: () => import('@/pages/manager/password.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/list',
        component: () => import('@/pages/manager/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/manager/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/menu/list',
        component: () => import('@/pages/manager/menu/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/menu/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/manager/menu/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/role/list',
        component: () => import('@/pages/manager/role/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/role/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/manager/role/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/role/authorize/:id(\\d+)',
        props: true,
        component: () => import('@/pages/manager/role/authorize.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/org/list',
        component: () => import('@/pages/manager/org/index.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/manager/log/list',
        component: () => import('@/pages/manager/log/list.vue'),
        meta: { requiresAuth: true }
    }
]

export default ManagerRoutes
