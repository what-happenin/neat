// 从 Vite 环境变量读取配置（自动根据 mode 切换，见同目录 .env.development / .env.production）
//
// 【前缀契约】baseApi 会作为 axios 实例的 baseURL，而各调用点路径本身已自带 /api，
// 因此运行期实际请求会比后端期望的路径多一层 /api，必须由网关 nginx 的 `location ^~ /api/`
// 用带末尾 '/' 的 proxy_pass 剥掉一层（见 deploy/nginx/conf.d/admin.conf）。
// 若要把 baseApi 改成空串（同源、不额外加前缀），必须同步去掉 nginx 那层剥前缀，否则请求会全部 404。
//
// 【用 ?? 而非 ||】留空（''）表示"同源、不额外加前缀"，是合法取值，不能被 || 静默回退成 '/api'；
// 仅当变量未定义（null/undefined）时才回退默认值。
export default {
  baseApi: import.meta.env.VITE_BASE_API ?? '/api',
}
