import Home from '../pages/home/index.vue'
import AccountLogin from '../pages/account/login.vue'
import { appRoutes } from './modules'

export default {
	routes: [
		{
			path:'/',
			component: Home,
			children: [
				{
					path: '/',
					props: true,
					component: () => import('../pages/home/center.vue'),
					meta: { 
						title:'管理中心',
						requiresAuth: true,
					}
				},
				// 聚合的所有业务模块路由
				...appRoutes
			]
		},
		{
			path:'/account/login',
			name: 'AccountLogin',
			component: AccountLogin,
			meta: {
				title:'管理员登录',
				requiresAuth: false,
			}
		},
		{
			path:'/account/register',
			name:'AccountRegister',
			component: () => import('../pages/account/register.vue'),
			meta:{
				title:'管理员注册',
				requiresAuth:false,
			}
		},
		{
			path:'/account/forgot-password',
			name:'AccountForgotPassword',
			component: () => import('../pages/account/forgot-password.vue'),
			meta:{
				title:'找回密码',
				requiresAuth:false,
			}
		},
		{
			path:'/login',
			redirect:'/account/login'
		},
		{
			path:'/register',
			redirect:'/account/register'
		},
		{
			path:'/forgot-password',
			redirect:'/account/forgot-password'
		},
		{
			path: '/:catchAll(.*)',
			name: '404',
			component: () => import('../pages/error/404.vue'),
			meta: {
				title:'404页面不存在',
				requiresAuth: false,
			}
		},
	]
}