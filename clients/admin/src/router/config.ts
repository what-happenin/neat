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
    /** 页面标题 i18n key（优先于 title，供 document.title 跟随语言；动态菜单路由已由 transformMenus 解析，无需设置） */
    titleKey?: string | null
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
      titleKey: 'common.title.login',
      requiresAuth: false,
    },
  },
  {
    path: '/account/register',
    name: 'AccountRegister',
    component: () => import('../pages/account/register.vue'),
    meta: {
      title: '管理员注册',
      titleKey: 'common.title.register',
      requiresAuth: false,
    },
  },
  {
    path: '/account/forgot-password',
    name: 'AccountForgotPassword',
    component: () => import('../pages/account/forgot-password.vue'),
    meta: {
      title: '找回密码',
      titleKey: 'common.title.forgotPassword',
      requiresAuth: false,
    },
  },
  {
    path: '/account/force-password',
    name: 'AccountForcePassword',
    component: () => import('../pages/account/force-password.vue'),
    meta: {
      title: '强制修改密码',
      titleKey: 'common.title.forcePassword',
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
      titleKey: 'common.title.notFound',
      requiresAuth: false,
    },
  },
  {
    path: '/403',
    name: '403',
    component: () => import('../pages/error/403.vue'),
    meta: {
      title: '页面禁止访问',
      titleKey: 'common.title.forbidden',
      requiresAuth: false,
    },
  },
  {
    path: '/500',
    name: '500',
    component: () => import('../pages/error/500.vue'),
    meta: {
      title: '服务器内部错误',
      titleKey: 'common.title.serverError',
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
        name: 'DashboardHome',
        props: true,
        component: () => import('../pages/home/dashboard.vue'),
        meta: {
          title: '首页',
          titleKey: 'menu.home',
          requiresAuth: true,
          icon: 'House',
          keepAlive: true,
        },
      },
      {
        path: 'identity/password',
        name: 'IdentityPassword',
        component: () => import('../pages/identity/password.vue'),
        meta: {
          title: '修改密码',
          titleKey: 'common.title.changePassword',
          requiresAuth: true,
        },
      },
      {
        path: 'account/profile',
        name: 'AccountProfile',
        component: () => import('../pages/account/profile.vue'),
        meta: {
          title: '个人资料',
          titleKey: 'common.title.profile',
          requiresAuth: true,
        },
      },
      {
        path: 'account/sessions',
        name: 'AccountSessions',
        component: () => import('../pages/account/sessions.vue'),
        meta: {
          title: '在线设备',
          titleKey: 'common.title.sessions',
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
