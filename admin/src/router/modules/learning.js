// 学习模块路由
export default [
    {
        path: '/learning/category/list',
        component: () => import('@/pages/learning/category/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/category/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/learning/category/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/course/list',
        component: () => import('@/pages/learning/course/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/course/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/learning/course/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/chapter/list',
        component: () => import('@/pages/learning/chapter/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/chapter/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/learning/chapter/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/content/list',
        component: () => import('@/pages/learning/content/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/content/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/learning/content/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/resource/list',
        component: () => import('@/pages/learning/resource/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/learning/resource/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/learning/resource/edit.vue'),
        meta: { requiresAuth: true }
    }
]
