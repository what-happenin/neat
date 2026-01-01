import Home from '../pages/home/index.vue'
import AccountLogin from '../pages/account/login.vue'
import LearningRoutes from './modules/learning'
import TestingRoutes from './modules/testing'
import ManagerRoutes from './modules/manager'
import MemberRoutes from './modules/member'
import ArticleRoutes from './modules/article'
import ApplyRoutes from './modules/apply'
import DataOrgRoutes from './modules/data-org'
import SettingRoutes from './modules/setting'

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
				//设置模块
				...SettingRoutes,
				//管理员
				...ManagerRoutes,
				//会员
				...MemberRoutes,
				//文章
				...ArticleRoutes,
				
				//应用模块
				...ApplyRoutes,
                //数字整理
                ...DataOrgRoutes,
				
				// 教学模块
				...LearningRoutes,
				// 测评模块
				...TestingRoutes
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