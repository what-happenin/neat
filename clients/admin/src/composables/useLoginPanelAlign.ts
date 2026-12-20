import { ref, watch } from 'vue'
import { getItem, setItem, STORAGE_KEYS } from '../utils/storage'

/** 登录区布局对齐方式 */
export type LoginPanelAlign = 'left' | 'center' | 'right'

const STORAGE_KEY = STORAGE_KEYS.loginPanelAlign
const VALID_ALIGNS: LoginPanelAlign[] = ['left', 'center', 'right']

/** 默认对齐：表单在右（插画在左），与 FastAPIAdmin 线上默认一致 */
const DEFAULT_ALIGN: LoginPanelAlign = 'right'

/** 读取本地保存的对齐，非法值回退默认 */
function readInitial(): LoginPanelAlign {
  const saved = getItem(STORAGE_KEY)
  return saved !== null && (VALID_ALIGNS as string[]).includes(saved) ? saved as LoginPanelAlign : DEFAULT_ALIGN
}

/**
 * 登录区布局对齐（本地持久化，登录/注册/忘记密码/强制改密共用 AuthSplitLayout 生效）：
 * - right：插画左、表单右（默认）
 * - left：插画右、表单左（左右对调）
 * - center：隐藏插画，表单全宽居中悬浮
 */
export function useLoginPanelAlign() {
  const panelAlign = ref<LoginPanelAlign>(readInitial())

  watch(panelAlign, (value) => {
    setItem(STORAGE_KEY, value)
  })

  return { panelAlign }
}

/** 供模板渲染的合法选项（顺序即展示顺序） */
export const LOGIN_PANEL_ALIGN_OPTIONS: LoginPanelAlign[] = VALID_ALIGNS
