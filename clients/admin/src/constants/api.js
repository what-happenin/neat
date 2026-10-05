/**
 * 接口路径常量
 *
 * 目的：避免在拦截器等底层代码里硬编码接口地址
 * （见《需求-前端底座架构技术债治理》第 5 节）。
 * 说明：认证端点由生成客户端（api/generated/auth）承担实际调用，
 *       这里只提供「按路径识别请求」所需的字符串常量。
 */
export const AUTH_API_PATHS = {
  /** 刷新令牌 */
  retoken: '/api/auth/v1/auth/retoken',
  /** 登出 */
  logout: '/api/auth/v1/auth/logout',
}
