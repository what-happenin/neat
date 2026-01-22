import { Configuration } from './generated/system';
import service from '@/request/http'; // 引入现有的 axios 实例

// 默认配置
const config = new Configuration({
    basePath: '', // 已经在 http.js 中配置了 baseURL，这里置空或保持一致
});

/**
 * 创建 API 实例的工厂函数
 * @param ApiClass 生成的 API 类 (如 SysAppApi)
 */
export function createApi<T>(ApiClass: new (configuration: Configuration, basePath?: string, axios?: any) => T): T {
    // 关键点：http.js 的拦截器会解包响应 (return response.data)，但这会导致生成的代码报错 (它期望 response.data)。
    // 解决方案：我们必须传入 returnRaw: true，让 http.js 返回原始响应，这样生成的代码才能正常工作。
    // 注意：这需要 http.js 支持 returnRaw 配置 (Neat 项目已支持)。
    
    // 创建一个代理，拦截 request 方法，强制注入 returnRaw: true
    const axiosProxy = new Proxy(service, {
        get(target, prop) {
            if (prop === 'request') {
                return (config: any) => {
                    // 强制注入 returnRaw: true
                    config.returnRaw = true;
                    return target.request(config);
                };
            }
            return (target as any)[prop];
        }
    });

    return new ApiClass(config, '', axiosProxy);
}
