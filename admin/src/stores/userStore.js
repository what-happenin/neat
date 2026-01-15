import { defineStore } from 'pinia'
import router from "../router"
import http from '../request'

export const useUserStore = defineStore('userStore', {
	state: () => {
		return {
			token: http.getToken(),
		}
	},
	getters: {
		//判断是否登录
		isLoggedIn: (state) => {
			return !!state.token.accessToken
		}
	},
	actions: {
		//this指向state属性，推荐只读，修改使用$patch
		login(token) {
			this.token = token;
            const extra = {};
            if (token.forceChangePassword) {
                extra.forceChangePassword = token.forceChangePassword;
            }
			http.setToken(token.accessToken, token.refreshToken, extra)
            
            if (token.forceChangePassword) {
                router.push({path: '/manager/password'})
            } else {
			    router.push({path: '/'})
            }
		},
		async logout() {
			//调用后端注销接口
			try {
				await http.request({
					url: '/auth/logout',
					method: 'post'
				});
			} catch (e) {
				console.error('Logout failed:', e);
			}
			this.token = {};
			http.removeToken()
			router.replace({path: '/login'})
		},
	},
})