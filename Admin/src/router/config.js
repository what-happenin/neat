import Home from '../pages/home/index.vue'
import AccountLogin from '../pages/account/login.vue'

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
				{
					path: '/setting/config',
					component: () => import('../pages/setting/config.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/site/list',
					component: () => import('../pages/setting/site/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/site/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/site/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/menu/list',
					component: () => import('../pages/setting/menu/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/menu/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/menu/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/channel/list',
					component: () => import('../pages/setting/channel/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/channel/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/channel/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/area/list',
					component: () => import('../pages/setting/area/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/area/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/area/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/oauth/list',
					component: () => import('../pages/setting/oauth/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/oauth/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/oauth/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/oauth/login',
					component: () => import('../pages/setting/oauth/login.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/payment/list',
					component: () => import('../pages/setting/payment/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/payment/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/payment/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/payee/list',
					component: () => import('../pages/setting/payee/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/setting/payee/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/setting/payee/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				//管理员
				{
					path: '/manager/password',
					component: () => import('../pages/manager/password.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/list',
					component: () => import('../pages/manager/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/manager/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/menu/list',
					component: () => import('../pages/manager/menu/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/menu/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/manager/menu/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/role/list',
					component: () => import('../pages/manager/role/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/role/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/manager/role/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/manager/log/list',
					component: () => import('../pages/manager/log/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				//会员
				{
					path: '/member/config',
					component: () => import('../pages/member/config.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/audit',
					component: () => import('../pages/member/audit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/list',
					component: () => import('../pages/member/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/edit/:id?',
					props: true,
					component: () => import('../pages/member/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/group/list',
					component: () => import('../pages/member/group/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/group/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/group/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/template/list',
					component: () => import('../pages/member/template/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/template/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/template/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/message/list',
					component: () => import('../pages/member/message/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/message/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/message/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/recharge/list',
					component: () => import('../pages/member/recharge/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/recharge/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/recharge/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/balance/list',
					component: () => import('../pages/member/balance/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/balance/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/balance/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/point/list',
					component: () => import('../pages/member/point/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/member/point/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/member/point/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				//文章
				{
					path: '/article/list/:channelId(\\d+)',
					props: true,
					component: () => import('../pages/article/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/edit/:channelId(\\d+)/:id(\\d+)?',
					props: true,
					component: () => import('../pages/article/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/category/list/:channelId(\\d+)',
					props: true,
					component: () => import('../pages/article/category/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/category/edit/:channelId(\\d+)/:id(\\d+)?',
					props: true,
					component: () => import('../pages/article/category/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/label/list/:channelId(\\d+)',
					props: true,
					component: () => import('../pages/article/label/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/label/edit/:channelId(\\d+)/:id(\\d+)?',
					props: true,
					component: () => import('../pages/article/label/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/contribute/list/:channelId(\\d+)',
					props: true,
					component: () => import('../pages/article/contribute/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/contribute/edit/:channelId(\\d+)/:id(\\d+)?',
					props: true,
					component: () => import('../pages/article/contribute/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/article/comment/list/:channelId(\\d+)',
					props: true,
					component: () => import('../pages/article/comment/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				// 开发工具
				{
					path: '/devtool/components',
					component: () => import('../pages/devtool/components.vue'),
					meta: { requiresAuth: true }
				},
				{
					path: '/devtool/swagger',
					component: () => import('../pages/devtool/swagger.vue'),
					meta: { requiresAuth: true }
				},
				{
					path: '/devtool/hangfire',
					component: () => import('../pages/devtool/hangfire.vue'),
					meta: { requiresAuth: true }
				},
				//应用
				{
					path: '/apply/link/list',
					component: () => import('../pages/apply/link/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/link/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/apply/link/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/feedback/list',
					component: () => import('../pages/apply/feedback/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/feedback/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/apply/feedback/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/advert/list',
					component: () => import('../pages/apply/advert/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/advert/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/apply/advert/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/advert/banner/list',
					component: () => import('../pages/apply/advert/banner/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/apply/advert/banner/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/apply/advert/banner/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				// 教学模块
				{
					path: '/learning/category/list',
					component: () => import('../pages/learning/category/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/category/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/learning/category/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/course/list',
					component: () => import('../pages/learning/course/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/course/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/learning/course/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/chapter/list',
					component: () => import('../pages/learning/chapter/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/chapter/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/learning/chapter/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/content/list',
					component: () => import('../pages/learning/content/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/content/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/learning/content/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/resource/list',
					component: () => import('../pages/learning/resource/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/learning/resource/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/learning/resource/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				// 测评模块
				{
					path: '/testing/bank/list',
					component: () => import('../pages/testing/bank/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/bank/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/bank/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/category/list',
					component: () => import('../pages/testing/category/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/category/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/category/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/question/list',
					component: () => import('../pages/testing/question/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/question/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/question/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/paper/list',
					component: () => import('../pages/testing/paper/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/paper/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/paper/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/quiz/list',
					component: () => import('../pages/testing/quiz/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/quiz/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/quiz/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/tools/import',
					component: () => import('../pages/testing/qo/list.vue'),
					meta: {
						requiresAuth: true,
					}
				},
				{
					path: '/testing/tools/import/edit/:id(\\d+)?',
					props: true,
					component: () => import('../pages/testing/qo/edit.vue'),
					meta: {
						requiresAuth: true,
					}
				}
				// {
				// 	path: '/testing/grade/list',
				// 	component: () => import('../pages/testing/grade/list.vue'),
				// 	meta: {
				// 		requiresAuth: true,
				// 	}
				// },
				// {
				// 	path: '/testing/grade/edit/:id(\\d+)?',
				// 	props: true,
				// 	component: () => import('../pages/testing/grade/edit.vue'),
				// 	meta: {
				// 		requiresAuth: true,
				// 	}
				// }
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