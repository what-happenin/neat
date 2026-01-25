export default defineNuxtRouteMiddleware((to, from) => {
  // 检查URL是否有ref参数
  if (to.query.ref && Number.parseInt(to.query.ref)) {
    useState('dtcms_web_ref', () => to.query.ref)
  }
  // 检查是否需要登录
  if (to.meta.auth) {
    // 直接读取 Cookie 确保获取最新状态
    const tokenCookie = useCookie('dtcms_web_token')
    const tokens = tokenCookie.value
    
    // DEBUG: 打印中间件检查信息 (Client & Server)
    console.log(`[AuthMiddleware][${process.client ? 'Client' : 'Server'}] Checking route:`, to.fullPath)
    console.log(`[AuthMiddleware][${process.client ? 'Client' : 'Server'}] Token Cookie present?`, !!tokens)
    if (tokens) {
       console.log(`[AuthMiddleware][${process.client ? 'Client' : 'Server'}] AccessToken valid?`, !!tokens.accessToken)
    }

    if (!tokens || !tokens.accessToken) {
      console.log(`[AuthMiddleware][${process.client ? 'Client' : 'Server'}] Not logged in, redirecting...`)
      return navigateTo({
        path: '/account/login',
        query: {
          url: encodeURI(to.fullPath),
        },
      })
    }
  }
})
