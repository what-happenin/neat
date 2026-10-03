// 获取当前站点信息
export async function useSite(type) {
  // 当前站点信息
  const siteState = async () => {
    const state = useState('neat_web_site')
    if (!state.value) {
      let host = ''
      if (process.server) {
        const event = useRequestEvent()
        host = event.req.headers.host
      }
      else {
        host = window.location.host
      }

      const requestUrl = `/client/site/domain?host=${host}`

      const { data: res } = await useApi(requestUrl)
      
      if (res.value) {
        state.value = res.value
      }
    }
    return state.value
  }

  // 上传配置信息
  const uploadState = async () => {
    const state = useState('neat_web_upload')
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

  // 账户注册设置
  const accountRegisterState = async () => {
    const state = useState('neat_web_account_register')
    if (!state.value) {
      const { data: res } = await useAsyncData('accountRegister', () => useHttp({ url: `/client/setting/accountregister` }), { server: false })
      if (res.value) {
        state.value = res.value.data
      }
      else {
        throw createError({
          statusCode: 500,
          statusMessage: '无法找到账户注册设置，请联系管理员。',
        })
      }
    }
    return state.value
  }

  // 系统配置信息
  const configState = async () => {
    const state = useState('neat_web_config')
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
    case 'accountRegister':
      return await accountRegisterState()
    default:
      return await configState()
  }
}
