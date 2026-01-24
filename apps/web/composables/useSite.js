// 获取当前站点信息
export async function useSite(type) {
  // 当前站点信息
  const siteState = async () => {
    const state = useState('dtcms_web_site')
    if (!state.value) {
      let host = ''
      if (process.server) {
        const event = useRequestEvent()
        host = event.req.headers.host
      }
      else {
        host = window.location.host
      }

      const { data: res } = await useApi(`/client/site/domain?host=${host}`)
      
      if (res.value?.code === 200) {
        state.value = res.value.data
      }
      else {
        // Fallback logic for SSR or failure
        if (process.server) {
          console.warn('[useSite] SSR fetch failed, using default')
          // 服务端获取失败时不直接返回对象给 state，而是让它保持 null 或 undefined，
          // 这样客户端 hydration 时可能会重试，或者我们可以临时返回一个默认值但不写入 state
          // 但这里的逻辑是 siteState 函数要返回 state.value。
          // 如果我们返回一个临时对象，它不会被写入 useState ('dtcms_web_site') 吗？
          // state 是 Ref。
          // 之前的逻辑是 return { ... }
          return {
            id: 1,
            name: 'DataOrg',
            title: 'DataOrg',
            seoTitle: 'DataOrg',
            seoKeyword: 'DataOrg Project',
            seoDescription: 'DataOrg Project Description',
            copyright: '© 2024 DataOrg',
            status: 0,
            domains: [],
          }
        }
      }
    }
    return state.value
  }

  // 上传配置信息
  const uploadState = async () => {
    const state = useState('dtcms_web_upload')
    if (!state.value) {
      const { data: res } = await useAsyncData('upload', () => useHttp({ url: `/client/setting/uploadconfig` }), { server: false })
      if (res.value) {
        state.value = res.value.data
      }
      else {
        throw createError({
          statusCode: 500,
          statusMessage: '无法找到上传配置信息，请联系管理员。',
        })
      }
    }
    return state.value
  }

  // 会员配置信息
  const memberState = async () => {
    const state = useState('dtcms_web_member')
    if (!state.value) {
      const { data: res } = await useAsyncData('member', () => useHttp({ url: `/client/setting/memberconfig` }), { server: false })
      if (res.value) {
        state.value = res.value.data
      }
      else {
        throw createError({
          statusCode: 500,
          statusMessage: '无法找到会员配置信息，请联系管理员。',
        })
      }
    }
    return state.value
  }

  // 系统配置信息
  const configState = async () => {
    const state = useState('dtcms_web_config')
    if (!state.value) {
      const { data: res } = await useAsyncData('config', () => useHttp({ url: `/client/setting/sysconfig` }), { server: false })
      if (res.value) {
        state.value = res.value.data
      }
      else {
        throw createError({
          statusCode: 500,
          statusMessage: '无法找到系统配置信息，请联系管理员。',
        })
      }
    }
    return state.value
  }

  switch (type) {
    case 'site':
      return await siteState()
    case 'upload':
      return await uploadState()
    case 'member':
      return await memberState()
    default:
      return await configState()
  }
}
