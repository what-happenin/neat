import { ref } from 'vue'

/**
 * 阿里云 OSS 直传 Hook
 */
export const useOssUpload = () => {
    
    // 获取直传 Policy
    const getPolicy = async (fileName, dirType = 'smart-refine') => {
        return await useHttp({
            method: 'get',
            url: '/api/system/uploads/oss/policy',
            params: { fileName, dirType }
        })
    }

    // 执行直传
    const doUpload = (host, formData) => {
        return new Promise((resolve, reject) => {
            const xhr = new XMLHttpRequest()
            xhr.open('POST', host, true)
            
            xhr.onload = () => {
                if (xhr.status === 200 || xhr.status === 204) {
                    resolve(xhr.response)
                } else {
                    // 尝试解析 OSS 返回的 XML 错误信息
                    console.error('OSS Error Response:', xhr.response)
                    let errorMsg = `OSS Upload Failed: ${xhr.status} ${xhr.statusText}`
                    
                    if (xhr.response && xhr.response.includes('<Error>')) {
                        try {
                            const parser = new DOMParser()
                            const xmlDoc = parser.parseFromString(xhr.response, "text/xml")
                            const code = xmlDoc.getElementsByTagName("Code")[0]?.childNodes[0]?.nodeValue
                            const message = xmlDoc.getElementsByTagName("Message")[0]?.childNodes[0]?.nodeValue
                            if (code && message) {
                                errorMsg += ` [${code}: ${message}]`
                            }
                        } catch (e) {
                            console.warn('Failed to parse OSS error XML', e)
                        }
                    }
                    reject(new Error(errorMsg))
                }
            }
            
            xhr.onerror = () => reject(new Error('OSS Network Error'))
            
            // 调试日志：打印 FormData 内容
            console.log('--- OSS Upload Debug Info ---')
            console.log('Host:', host)
            for (var pair of formData.entries()) {
                console.log(pair[0] + ': ' + (pair[0] === 'file' ? `File(${pair[1].name}, ${pair[1].size})` : pair[1])); 
            }
            console.log('-----------------------------')

            xhr.send(formData)
        })
    }

    // 上传完成回调
    const callback = async (params) => {
        return await useHttp({
            method: 'post',
            url: '/api/system/uploads/oss/callback',
            data: params
        })
    }

    /**
     * 上传文件主流程
     * @param {File} file - 原始文件对象
     * @param {string} dirType - 目录类型
     */
    const uploadToOss = async (file, dirType = 'smart-refine') => {
        try {
            // 1. 获取签名
            const policyRes = await getPolicy(file.name, dirType)
            console.log('GetPolicy Response:', policyRes) // Debug Log
            const { accessid, host, policy, signature, dir, objectKey, success_action_status } = policyRes.data || policyRes

            // 2. 构造 FormData
            const formData = new FormData()
            // 注意：OSS 要求 key 必须在 file 之前
            formData.append('key', objectKey)
            formData.append('policy', policy)
            formData.append('OSSAccessKeyId', accessid)
            formData.append('success_action_status', '204') // 强制返回 204
            formData.append('signature', signature)
            // formData.append('dir', dir) // dir 不需要单独传，已包含在 key 中
            formData.append('file', file)

            // 3. 直传 OSS
            await doUpload(host, formData)

            // 4. 回调后端登记
            const callbackRes = await callback({
                objectKey,
                originalName: file.name,
                fileSize: file.size,
                contentType: file.type || 'application/octet-stream',
                // sha256: '' // 前端计算 SHA256 耗时，暂留空
            })

            // 返回标准 FileDto
            return callbackRes.data || callbackRes

        } catch (error) {
            // 如果是 policy 接口返回不支持 (500/400 ResponseException)，则尝试降级到普通上传？
            // 目前后端 policy 接口若不支持会抛出异常。
            // 可以在这里做自动降级逻辑，但为了保持逻辑简单，先抛出错误。
            console.error('OSS Upload Error:', error)
            throw error
        }
    }

    return {
        uploadToOss
    }
}
