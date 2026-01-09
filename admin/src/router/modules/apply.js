// 应用模块
const ApplyRoutes = [
    {
        path: '/apply/link/list',
        component: () => import('@/pages/apply/link/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/link/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/apply/link/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/feedback/list',
        component: () => import('@/pages/apply/feedback/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/feedback/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/apply/feedback/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/advert/list',
        component: () => import('@/pages/apply/advert/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/advert/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/apply/advert/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/advert/banner/list',
        component: () => import('@/pages/apply/advert/banner/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/apply/advert/banner/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/apply/advert/banner/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    }
]

export default ApplyRoutes