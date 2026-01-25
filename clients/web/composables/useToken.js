// 获取或写入Token
export function useToken() {
  const tokenKey = 'dtcms_web_token'
  const tokenObj = useCookie(tokenKey, { maxAge: 60 * 60 * 24 * 30 })

  // 获取Token
  const token = tokenObj.value
  // 写入Token
  const set = (accessToken, refreshToken) => {
    console.log('[useToken] Setting token:', { accessToken: accessToken ? 'YES' : 'NO', refreshToken: refreshToken ? 'YES' : 'NO' })
    tokenObj.value = { accessToken, refreshToken }
  }
  // 删除Token
  const remove = () => {
    tokenObj.value = null
  }

  return {
    token,
    set,
    remove,
  }
}
