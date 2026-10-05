import { defineStore } from 'pinia'
import service from '../request/http'

export const useEnumStore = defineStore('enums', {
  state: () => ({
    // 缓存：{ QuestionType: [{label: '单选', value: 1}, ...] }
    dict: {},
  }),
  actions: {
    /**
     * 清空枚举缓存 (通常用于切换语言后)
     */
    clear() {
      this.dict = {}
    },

    /**
     * 获取单个枚举列表
     * @param {string} enumName 枚举名称
     * @returns {Promise<Array>}
     */
    async getEnum(enumName) {
      if (this.dict[enumName])
        return this.dict[enumName]

      try {
        // 路由归属 CommonController（api/admin/system/common），路径必须带 common 段，
        // 与生成客户端 common-api.ts 保持一致；漏写会 404 导致所有枚举下拉为空。
        const res = await service({
          url: `/api/admin/system/common/enums/${enumName}`,
          returnRaw: true,
        })
        const list = res.data || []
        this.dict[enumName] = list
        return list
      }
      catch (e) {
        console.warn(`Failed to fetch enum: ${enumName}`, e)
        return []
      }
    },

    /**
     * 批量获取枚举
     * @param {Array<string>} names 枚举名称列表
     */
    async getEnums(names) {
      if (!names || names.length === 0)
        return

      // 过滤掉已缓存的
      const missing = names.filter(n => !this.dict[n])
      if (missing.length === 0)
        return

      try {
        const res = await service({
          url: `/api/admin/system/common/enums/batch?names=${missing.join(',')}`,
          returnRaw: true,
        })
        const data = res.data || {}

        // 处理后端返回可能的大小写问题 (e.g. questionType vs QuestionType)
        const lowerKeys = Object.keys(data).reduce((acc, k) => {
          acc[k.toLowerCase()] = k
          return acc
        }, {})

        missing.forEach((name) => {
          if (data[name]) {
            this.dict[name] = data[name]
          }
          else {
            const key = lowerKeys[name.toLowerCase()]
            if (key && data[key])
              this.dict[name] = data[key]
          }
        })
      }
      catch (e) {
        console.warn(`Failed to batch fetch enums: ${missing.join(',')}`, e)
      }
    },
  },
})
