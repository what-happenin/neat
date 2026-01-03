// 从 Vite 环境变量读取配置（自动根据 dev/build 切换）
export default {
	baseApi: import.meta.env.VITE_BASE_API || '/api'
}