/**
 * 检查拼接GET参数
 * @example appendParams("http://api.com", "id=1") => "http://api.com?id=1"
 */
export function appendParams(baseUrl: string, param: string): string {
  if (!baseUrl)
    return baseUrl
  if (typeof param !== 'string' || param.trim() === '')
    return baseUrl
  if (!baseUrl.includes('?'))
    return `${baseUrl}?${param}`
  else
    return `${baseUrl}&${param}`
}
