/**
 * 会员模块路由
 */
const MemberRoutes = [
    {
        path: '/member/config',
        component: () => import('@/pages/member/config.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/audit',
        component: () => import('@/pages/member/audit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/list',
        component: () => import('@/pages/member/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/edit/:id?',
        props: true,
        component: () => import('@/pages/member/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/group/list',
        component: () => import('@/pages/member/group/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/group/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/group/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/template/list',
        component: () => import('@/pages/member/template/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/template/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/template/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/message/list',
        component: () => import('@/pages/member/message/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/message/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/message/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/recharge/list',
        component: () => import('@/pages/member/recharge/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/recharge/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/recharge/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/balance/list',
        component: () => import('@/pages/member/balance/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/balance/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/balance/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/point/list',
        component: () => import('@/pages/member/point/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/member/point/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/member/point/edit.vue'),
        meta: { requiresAuth: true }
    }
]

export default MemberRoutes
