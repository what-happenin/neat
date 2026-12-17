import type { DictOptionDto } from '@/api/generated/system'
import { defineStore } from 'pinia'
import { createApi } from '@/api/client-factory'
import { CommonApi } from '@/api/generated/system'

/**
 * 字典缓存 store（与 enumStore 的枚举缓存互为独立键空间）。
 *
 * 用法约定：
 * - 键：字典类型码（如 sys_user_sex），与 CommonController 的 dict/{typeCode} 公共接口对齐；
 * - label 来自数据库本身，切换语言无需清空缓存（与枚举 i18n 不同）；
 * - 组件：DictSelect（下拉）/ DictTag（标签）已在此 store 之上封装，业务页面直接按类型码引用即可。
 */

/** in-flight 去重表：表格多行同 typeCode 并发调用只发一次请求（模块级单例） */
const inflight = new Map<string, Promise<DictOptionDto[]>>()

export const useDictStore = defineStore('dict', {
  state: () => ({
    /** 缓存：{ sys_user_sex: [{label:'男', value:'0', ...}] }（null 表示「已请求但无数据」，防重复请求） */
    cache: {} as Record<string, DictOptionDto[] | null | undefined>,
  }),
  actions: {
    /** 清空字典缓存 */
    clear() {
      this.cache = {}
    },

    /**
     * 预取多个类型码（缺省/停用类型不会出现在结果 key 中，统一回退空数组）
     */
    async getDicts(typeCodes: string[]): Promise<void> {
      const missing = typeCodes.filter(c => !(c in this.cache))
      if (missing.length === 0)
        return
      const api = createApi(CommonApi)
      try {
        const res = await api.apiAdminSystemCommonDictBatchGet(missing.join(','))
        const map = (res.data ?? {}) as Record<string, DictOptionDto[]>
        for (const code of missing)
          this.cache[code] = map[code] ?? []
      }
      catch (e) {
        console.warn(`Failed to fetch dicts: ${missing.join(',')}`, e)
        for (const code of missing)
          this.cache[code] = []
      }
    },

    /**
     * 获取单个类型码的选项列表（缓存命中直接返回；in-flight 去重：并发调用只发一次请求）
     */
    async getDict(typeCode: string): Promise<DictOptionDto[]> {
      if (typeCode in this.cache)
        return this.cache[typeCode] ?? []
      const pending = inflight.get(typeCode)
      if (pending)
        return pending
      const api = createApi(CommonApi)
      const promise = api.apiAdminSystemCommonDictTypeCodeGet(typeCode)
        .then(res => (res.data ?? []) as DictOptionDto[])
        .catch((e) => {
          console.warn(`Failed to fetch dict: ${typeCode}`, e)
          return []
        })
        .then((list) => {
          this.cache[typeCode] = list
          return list
        })
        .finally(() => inflight.delete(typeCode))
      inflight.set(typeCode, promise)
      return promise
    },

    /** 取单个选项（未命中缓存先拉取；拉不到返回 undefined） */
    async getOption(typeCode: string, value: string): Promise<DictOptionDto | undefined> {
      const list = await this.getDict(typeCode)
      return list.find(o => String(o.value) === String(value))
    },

    /** 取值对应标签（供 DictTag 等轻量场景） */
    async getLabel(typeCode: string, value: string): Promise<string> {
      const opt = await this.getOption(typeCode, value)
      return opt?.label || value
    },
  },
})
