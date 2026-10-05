import AccountLogin from '../pages/account/login.vue'
import Home from '../pages/home/index.vue'
// import { appRoutes } from './modules'

// 账户相关路由
const accountRoutes = [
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
const redirectRoutes = [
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
const errorRoutes = [
  {
    path: '/404',
    name: '404',
    component: () => import('../pages/error/404.vue'),
    meta: {
      title: '404页面不存在',
      requiresAuth: false,
    },
  },
]

export default {
  routes: [
    {
      path: '/',
      name: 'Home',
      component: Home,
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
        // 聚合的所有业务模块路由
        // ...appRoutes
      ],
    },
    ...accountRoutes,
    ...redirectRoutes,
    ...errorRoutes,
  ],
}
