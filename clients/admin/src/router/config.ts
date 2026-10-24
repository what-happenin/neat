import type { RouteRecordRaw } from 'vue-router'
import BasicLayout from '../layouts/BasicLayout.vue'
import AccountLogin from '../pages/account/login.vue'

/**
 * 路由 meta 自定义字段声明（仅声明代码中实际写入/读取的字段）
 */
declare module 'vue-router' {
  interface RouteMeta {
    /** 页面标题 */
    title?: string | null
    /** 是否要求登录 */
    requiresAuth?: boolean
    /** 菜单图标名 */
    icon?: string | null
    /** 权限标识 */
    permission?: string | null
    /** 是否缓存组件 */
    keepAlive?: boolean
  }
}

// 账户相关路由
const accountRoutes: RouteRecordRaw[] = [
  {
    path: '/account/login',
    name: 'AccountLogin',
    component: AccountLogin,
    meta: {
      title: '管理员登录',
      requiresAuth: false,
    },
  },
  {
    path: '/account/register',
    name: 'AccountRegister',
    component: () => import('../pages/account/register.vue'),
    meta: {
      title: '管理员注册',
      requiresAuth: false,
    },
  },
  {
    path: '/account/forgot-password',
    name: 'AccountForgotPassword',
    component: () => import('../pages/account/forgot-password.vue'),
    meta: {
      title: '找回密码',
      requiresAuth: false,
    },
  },
  {
    path: '/account/force-password',
    name: 'AccountForcePassword',
    component: () => import('../pages/account/force-password.vue'),
    meta: {
      title: '强制修改密码',
      requiresAuth: true,
    },
  },
]

// 重定向路由
const redirectRoutes: RouteRecordRaw[] = [
  {
    path: '/login',
    redirect: '/account/login',
  },
  {
    path: '/register',
    redirect: '/account/register',
  },
  {
    path: '/forgot-password',
    redirect: '/account/forgot-password',
  },
]

// 错误页面路由
const errorRoutes: RouteRecordRaw[] = [
  {
    path: '/404',
    name: '404',
    component: () => import('../pages/error/404.vue'),
    meta: {
      title: '404页面不存在',
      requiresAuth: false,
    },
  },
  {
    path: '/403',
    name: '403',
    component: () => import('../pages/error/403.vue'),
    meta: {
      title: '页面禁止访问',
      requiresAuth: false,
    },
  },
  {
    path: '/500',
    name: '500',
    component: () => import('../pages/error/500.vue'),
    meta: {
      title: '服务器内部错误',
      requiresAuth: false,
    },
  },
]

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'Home',
    component: BasicLayout,
    children: [
      {
        path: '/',
        props: true,
        component: () => import('../pages/home/dashboard.vue'),
        meta: {
          title: '管理中心',
          requiresAuth: true,
        },
      },
      {
        path: 'identity/password',
        name: 'IdentityPassword',
        component: () => import('../pages/identity/password.vue'),
        meta: {
          title: '修改密码',
          requiresAuth: true,
        },
      },
      {
        path: 'account/profile',
        name: 'AccountProfile',
        component: () => import('../pages/account/profile.vue'),
        meta: {
          title: '个人资料',
          requiresAuth: true,
        },
      },
      {
        path: 'account/sessions',
        name: 'AccountSessions',
        component: () => import('../pages/account/sessions.vue'),
        meta: {
          title: '在线设备',
          requiresAuth: true,
        },
      },
    ],
  },
  ...accountRoutes,
  ...redirectRoutes,
  ...errorRoutes,
]

export default {
  routes,
}
