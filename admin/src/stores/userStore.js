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
        /**
         * 更新 Token (仅更新状态，不跳转)
         * 用于 Token 自动刷新场景
         */
        updateToken(token) {
            this.token = token
            // localStorage 已在 http.js 中更新，此处主要同步 Store 状态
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