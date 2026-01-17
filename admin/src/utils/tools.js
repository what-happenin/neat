import config from '/public/config.js'

/**
 * 转换成绝对地址（支持本地/OSS 单活）
 * @param {string} url 相对路径或绝对路径
 * @returns {string} 完整的 URL
 */
export function loadFile(url) {
    if (!url) return ''
    const u = String(url).trim()
    // 1) 绝对地址/浏览器源直通
    if (/^(https?:)?\/\//i.test(u) || /^blob:|^data:/i.test(u)) return u
    // 2) 根路径相对地址：拼接后端 baseApi（静态与API同源时可直接返回 u）
    if (u.startsWith('/')) {
        return config.baseApi + u
    }
    // 3) 其他相对地址：保持不变
    return u
}

/**
 * 将编辑器内容中的图片/视频路径转换为绝对地址（用于展示）
 * @param {string} val HTML 内容
 * @returns {string} 处理后的 HTML
 */
export function loadEditor(val) {
    if (!val) return ''
    let newVal = val.replace(/<img [^>]*src=['"]([^'"]+)[^>]*>/gi, (match, capture) => {
        if (!capture.toLowerCase().startsWith('http')) {
            return match.replace(capture, config.baseApi + capture)
        }
        return match
    })
    newVal = newVal.replace(/<source [^>]*src=['"]([^'"]+)[^>]*>/gi, (match, capture) => {
        if (!capture.toLowerCase().startsWith('http')) {
            return match.replace(capture, config.baseApi + capture)
        }
        return match
    })
    return newVal
}

/**
 * 将编辑器内容中的图片/视频路径转换为相对地址（用于保存）
 * @param {string} val HTML 内容
 * @returns {string} 处理后的 HTML
 */
export function replaceEditor(val) {
    if (!val) return ''
    let newVal = val.replace(/<img [^>]*src=['"]([^'"]+)[^>]*>/gi, (match, capture) => {
        if (capture.indexOf(config.baseApi) != -1) {
            return match.replace(config.baseApi, '')
        }
        return match
    })
    newVal = newVal.replace(/<source [^>]*src=['"]([^'"]+)[^>]*>/gi, (match, capture) => {
        if (capture.indexOf(config.baseApi) != -1) {
            return match.replace(config.baseApi, '')
        }
        return match
    })
    return newVal
}
