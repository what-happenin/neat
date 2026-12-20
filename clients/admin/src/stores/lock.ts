import { defineStore } from 'pinia'
import { getSessionItem, setSessionItem, STORAGE_KEYS } from '@/utils/storage'

/**
 * 锁屏状态（BasicLayout 顶层覆盖层，非独立路由）。
 * ------------------------------------------------------------------
 * - 锁定期间当前路由页与表单组件保持挂载不销毁，解锁后状态原样恢复；
 * - 仅手动锁屏（不超时自动锁）；
 * - locked 持久化到 sessionStorage：刷新页面保持锁屏（防绕过），关闭标签页失效；
 * - 解锁需校验登录密码（POST /identity/account/verify-password，只校验不改密）。
 */
export const useLockStore = defineStore('lock', {
  state: () => ({
    /** 会话级持久化：刷新后保持锁屏态 */
    locked: getSessionItem(STORAGE_KEYS.lock) === '1',
  }),
  actions: {
    /** 进入锁屏态 */
    lock() {
      this.locked = true
      setSessionItem(STORAGE_KEYS.lock, '1')
    },
    /** 退出锁屏态（密码校验通过与锁屏内退出登录前） */
    unlock() {
      this.locked = false
      setSessionItem(STORAGE_KEYS.lock, '0')
    },
  },
})
