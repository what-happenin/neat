import { defineStore } from 'pinia'

/**
 * 锁屏状态（纯前端无密码轻锁）。
 * ------------------------------------------------------------------
 * 锁屏是 BasicLayout 顶层的全屏覆盖层，不是独立路由：锁定期间当前
 * 路由页与表单组件保持挂载不销毁，解锁后状态原样恢复。
 * 仅手动锁屏（不超时自动锁）；解锁不校验密码（需求决策：无密码轻锁）。
 */
export const useLockStore = defineStore('lock', {
  state: () => ({
    locked: false,
  }),
  actions: {
    /** 进入锁屏态 */
    lock() {
      this.locked = true
    },
    /** 退出锁屏态（点击解锁 / 任意键 / 锁屏内退出登录前） */
    unlock() {
      this.locked = false
    },
  },
})
