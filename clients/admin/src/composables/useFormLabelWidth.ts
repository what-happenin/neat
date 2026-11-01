import { computed } from 'vue'
import { useI18n } from 'vue-i18n'

/**
 * 表单 label 宽度统一口径（SSOT）。
 * ------------------------------------------------------------------
 * 背景：label-width 早期在各表单里硬编码为 180px，中文标签只有 4-7 字
 * （约 60-130px），右对齐后左侧留出大块空白；而个人中心又用 120px，
 * 跨页面输入框左边缘不统一。
 *
 * 约定：不追求「和最长标签一样紧」，而是按语言取一个固定值 —— 既不浪费
 * 横向空间，也保证所有页面输入框左边缘在同一位置上。中文标签短、英文
 * 同等语义通常长 1.5-2 倍，故按语言分档；超长标签由全局样式
 * `.el-form-item__label { white-space: normal }` 折行兜底。
 *
 * 取值依据（中文）：最长标签 7 字 ≈ 7×14 + 图标间距 6 + 图标 14 + 右内边距 12 ≈ 130px。
 * 新增语言时在此补一条，缺省按英文口径兜底。
 */
export const FORM_LABEL_WIDTH: Record<string, number> = {
  'zh-CN': 146,
  'en-US': 180,
}

/** 解析某语言下的 label 宽度；未登记的语言按英文口径兜底 */
export function resolveFormLabelWidth(locale: string): string {
  const width = FORM_LABEL_WIDTH[locale] ?? FORM_LABEL_WIDTH['en-US']
  return `${width}px`
}

/** 表单 label 宽度（随当前语言切换自动重算） */
export function useFormLabelWidth() {
  const { locale } = useI18n()

  const formLabelWidth = computed(() => resolveFormLabelWidth(locale.value))

  return { formLabelWidth }
}
