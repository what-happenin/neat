export default defineNuxtRouteMiddleware((to, from) => {
  // 检查URL是否有ref参数
  if (to.query.ref && Number.parseInt(to.query.ref)) {
    useState('dtcms_web_ref', () => to.query.ref)
  }
  // 检查是否需要登录
  if (to.meta.auth) {
    // 直接读取 Cookie 确保获取最新状态 (useToken().token 返回的是快照，可能存在时序问题)
    const tokenCookie = useCookie('dtcms_web_token')
    const tokens = tokenCookie.value

    if (!tokens || !tokens.accessToken) {
      console.log('未登录，跳转到login页面', to.fullPath)
      return navigateTo({
        path: '/account/login',
        query: {
          url: encodeURI(to.fullPath),
        },
      })
    }
  }
})
