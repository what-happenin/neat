// 获取当前用户信息
export async function useUser(type) {
  // 当前用户信息
  const infoState = async () => {
    const state = useState('dtcms_web_user_info')
    if (!state.value) {
      try {
        const res = await fetchApi('/account/member/info')
        // 兼容处理：支持直接返回数据对象或包装对象
        state.value = res.data || res
      }
      catch (e) {
        // fetchApi 内部已处理 401 跳转，这里只需捕获防止报错中断
        state.value = null
      }
    }
    return state.value
  }

  // 清空用户信息
  const clearState = async () => {
    const state = useState('dtcms_web_user_info')
    state.value = null
  }

  switch (type) {
    case 'clear':
      return await clearState()
    default:
      return await infoState()
  }
}
