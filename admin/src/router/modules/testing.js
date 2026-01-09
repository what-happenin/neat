// 测评模块路由
export default [
    {
        path: '/testing/bank/list',
        component: () => import('@/pages/testing/bank/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/bank/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/bank/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/category/list',
        component: () => import('@/pages/testing/category/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/category/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/category/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/question/list',
        component: () => import('@/pages/testing/question/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/question/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/question/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/paper/list',
        component: () => import('@/pages/testing/paper/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/paper/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/paper/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/quiz/list',
        component: () => import('@/pages/testing/quiz/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/quiz/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/quiz/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/qo/list',
        component: () => import('@/pages/testing/qo/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/testing/tools/import/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/testing/qo/item.vue'),
        meta: { requiresAuth: true }
    }
]
