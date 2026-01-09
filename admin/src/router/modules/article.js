/**
 * 文章模块路由
 */
const ArticleRoutes = [
    {
        path: '/article/list/:channelId(\\d+)',
        props: true,
        component: () => import('@/pages/article/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/edit/:channelId(\\d+)/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/article/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/category/list/:channelId(\\d+)',
        props: true,
        component: () => import('@/pages/article/category/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/category/edit/:channelId(\\d+)/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/article/category/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/label/list/:channelId(\\d+)',
        props: true,
        component: () => import('@/pages/article/label/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/label/edit/:channelId(\\d+)/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/article/label/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/contribute/list/:channelId(\\d+)',
        props: true,
        component: () => import('@/pages/article/contribute/list.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/contribute/edit/:channelId(\\d+)/:id(\\d+)?',
        props: true,
        component: () => import('@/pages/article/contribute/edit.vue'),
        meta: { requiresAuth: true }
    },
    {
        path: '/article/comment/list/:channelId(\\d+)',
        props: true,
        component: () => import('@/pages/article/comment/list.vue'),
        meta: { requiresAuth: true }
    }
]

export default ArticleRoutes
