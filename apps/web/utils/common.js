import { appendParams, convertDateTime, formatString, stripHtml } from '@app/shared'

// 公共方法
export default {
  // 转换成绝对地址
  loadFile: (url) => {
    if (!url)
      return
    if (!url.startsWith('/'))
      return url
    const runConfig = useRuntimeConfig()
    return runConfig.public.baseURL + url
  },
  // 将图片视频转换成绝对地址
  replaceHtml: (val) => {
    if (!val)
      return
    const runConfig = useRuntimeConfig()
    let newVal = val.replace(/<img\s+[^>]*?src=['"]([^'"]+)[^>]*?>/gi, (match, capture) => {
      if (!capture.toLowerCase().startsWith('http')) {
        return match.replace(capture, runConfig.public.baseURL + capture)
      }
      return match
    })
    newVal = newVal.replace(/<source\s+[^>]*?src=['"]([^'"]+)[^>]*?>/gi, (match, capture) => {
      if (!capture.toLowerCase().startsWith('http')) {
        return match.replace(capture, runConfig.public.baseURL + capture)
      }
      return match
    })
    return newVal
  },
  // 将图片视频转换成相对地址
  replaceEditor: (val) => {
    if (!val)
      return
    const runConfig = useRuntimeConfig()
    let newVal = val.replace(/<img\s+[^>]*?src=['"]([^'"]+)[^>]*?>/gi, (match, capture) => {
      if (capture.includes(runConfig.public.baseURL)) {
        return match.replace(runConfig.public.baseURL, '')
      }
      return match
    })
    newVal = newVal.replace(/<source\s+[^>]*?src=['"]([^'"]+)[^>]*?>/gi, (match, capture) => {
      if (capture.includes(runConfig.public.baseURL)) {
        return match.replace(runConfig.public.baseURL, '')
      }
      return match
    })
    return newVal
  },
  // 格式化字符串
  formatString,
  // 将字符串转换成日期时间
  convertDateTime,
  // 检查拼接GET参数
  appendParams,
  // 删除HTML并返回指定长度
  clearHtml: stripHtml,
  // 跳转链接
  linkUrl: (...args) => {
    const router = useRouter()
    if (args.length === 2) {
      router.push({ path: args[0], query: args[1] })
    }
    else {
      router.push({ path: args[0] })
    }
  },
  // 返回上一页
  back: (num) => {
    const router = useRouter()
    router.go(num)
  },
}
