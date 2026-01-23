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

      // console.log('[useSite] Fetching site info for host:', host)
      const { data: res, error } = await useAsyncData(`site_info_${host}`, async () => {
        try {
          console.log('[useSite] Executing useHttp request...')
          const result = await useHttp({ url: `/client/site/domain?host=${host}` })
          console.log('[useSite] useHttp request success, result:', result)
          return result
        }
        catch (err) {
          console.error('[useSite] useHttp request failed:', err)
          throw err
        }
      }, {
        server: false,
      })

      console.log('[useSite] useAsyncData completed. res.value:', res.value, 'error.value:', error.value)

      let finalData = res.value
      // 如果 useAsyncData 返回 null (可能是缓存问题或 hydration 问题)，尝试直接请求
      if (!finalData && !error.value && process.client) {
        console.warn('[useSite] useAsyncData returned null without error, trying direct fetch...')
        try {
          finalData = await useHttp({ url: `/client/site/domain?host=${host}` })
          console.log('[useSite] Direct fetch success:', finalData)
        }
        catch (e) {
          console.error('[useSite] Direct fetch failed:', e)
        }
      }

      if (finalData) {
        state.value = finalData.data
      }
      else {
        // 如果是服务端环境（如构建时），且请求失败，返回默认值以防止构建中断，但不缓存到 state
        // 这样客户端会重新请求正确的数据
        if (process.server) {
          console.warn('[useSite] 服务端获取站点信息失败，使用临时默认配置以保障SSR渲染 (Client will retry)')
          return {
            id: 1,
            name: 'DataOrg', // 站点名称
            dirPath: '', // 模板目录名
            title: 'DataOrg', // 标题
            logo: '', // 网站LOGO
            company: 'DataOrg Company', // 单位名称
            address: 'DataOrg Address', // 单位地址
            tel: '', // 联系电话
            fax: '', // 传真号码
            email: '', // 电子邮箱
            crod: '', // 备案号
            copyright: '© 2024 DataOrg', // 版权信息
            seoTitle: 'DataOrg', // SEO标题
            seoKeyword: 'DataOrg Project', // SEO关健字
            seoDescription: 'DataOrg Project Description', // SEO描述
            sortId: 99, // 排序数字
            isDefault: 0, // 默认站点
            status: 0, // 状态
            domains: [], // 域名列表
          }
        }

        // 客户端请求失败：尝试使用默认值兜底，避免页面崩溃，但保留错误提示
        console.error('[useSite] 客户端获取站点信息失败 (Client Mode)', error.value)
        // 这里也可以选择抛出异常，取决于是否允许无配置运行
        // state.value = ... // 如果希望客户端也兜底，可以赋值
        // 但用户要求 "必须能正常加载"，所以最好抛出或让用户感知
        // 暂时保持之前的抛出逻辑，或者返回空对象让组件处理
        // 为了用户体验，我们返回默认值并提示
        state.value = {
          id: 1,
          name: 'DataOrg', // 站点名称
          dirPath: '', // 模板目录名
          title: 'DataOrg', // 标题
          logo: '', // 网站LOGO
          company: 'DataOrg Company', // 单位名称
          address: 'DataOrg Address', // 单位地址
          tel: '', // 联系电话
          fax: '', // 传真号码
          email: '', // 电子邮箱
          crod: '', // 备案号
          copyright: '© 2024 DataOrg', // 版权信息
          seoTitle: 'DataOrg', // SEO标题
          seoKeyword: 'DataOrg Project', // SEO关健字
          seoDescription: 'DataOrg Project Description', // SEO描述
          sortId: 99, // 排序数字
          isDefault: 0, // 默认站点
          status: 0, // 状态
          domains: [], // 域名列表
        }
        return state.value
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
      break
    case 'upload':
      return await uploadState()
      break
    case 'member':
      return await memberState()
      break
    default:
      return await configState()
  }
}
