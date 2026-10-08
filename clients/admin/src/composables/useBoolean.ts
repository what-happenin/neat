import { ref } from 'vue'

/**
 * 通用布尔开关（对应 vue-pure-admin 的 useBoolean，已按本项目 composables 目录收敛）。
 *
 * 用途：把"折叠/展开、loading、弹窗可见性"这类独立布尔态收敛成可复用方法，
 * 避免每个组件都手写 `const xx = ref(false)` + 一堆 set 函数。
 *
 * @param initValue 初始值，默认 false
 */
export function useBoolean(initValue = false) {
  const bool = ref(initValue)

  function setBool(value: boolean) {
    bool.value = value
  }
  function setTrue() {
    setBool(true)
  }
  function setFalse() {
    setBool(false)
  }
  function toggle() {
    setBool(!bool.value)
  }

  return {
    bool,
    setBool,
    setTrue,
    setFalse,
    toggle,
  }
}
