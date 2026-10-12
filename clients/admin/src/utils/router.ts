import type { LocationQueryRaw } from 'vue-router'
import router from '../router'

// 路由导航工具
// 收口 vue-router 的跳转/返回，供全局 $nav 使用
export default {
  // 跳转链接
  linkUrl(...args: [path: string, query?: LocationQueryRaw]) {
    if (args.length === 2)
      router.push({ path: args[0], query: args[1] })
    else
      router.push({ path: args[0] })
  },
  // 返回上一页
  back() {
    router.back()
  },
}
