const SettingRoutes = [
    // 控制面板
    {
        path: '/setting/config',
        component: () => import('@/pages/setting/config.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/site/list',
        component: () => import('@/pages/setting/site/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/site/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/site/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/menu/list',
        component: () => import('@/pages/setting/menu/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/menu/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/menu/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/channel/list',
        component: () => import('@/pages/setting/channel/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/channel/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/channel/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/area/list',
        component: () => import('@/pages/setting/area/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/area/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/area/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    // 任务中心
    {
        path: '/setting/jobs/list',
        component: () => import('@/pages/setting/jobs/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/jobs/item/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/jobs/item.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/oauth/list',
        component: () => import('@/pages/setting/oauth/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/oauth/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/oauth/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/oauth/login',
        component: () => import('@/pages/setting/oauth/login.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/payment/list',
        component: () => import('@/pages/setting/payment/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/payment/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/payment/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/payee/list',
        component: () => import('@/pages/setting/payee/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/payee/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/payee/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/app/list',
        component: () => import('@/pages/setting/app/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/app/edit/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/app/edit.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/file/list',
        component: () => import('@/pages/setting/file/list.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    {
        path: '/setting/file/detail/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/setting/file/detail.vue'),
        meta: {
            requiresAuth: true,
        }
    },
    // 开发工具
    {
        path: '/devtool/components',
        component: () => import('@/pages/devtool/components.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/devtool/swagger',
        component: () => import('@/pages/devtool/swagger.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/devtool/hangfire',
        component: () => import('@/pages/devtool/hangfire.vue'),
        meta: { requiresAuth: true }
    }
]

export default SettingRoutes
