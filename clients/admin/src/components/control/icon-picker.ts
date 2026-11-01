import type { Component } from 'vue'
/**
 * IconPicker 共享运行时辅助（独立 .ts 模块）
 *
 * 说明：Vue3 `<script setup>` 不允许值导出（export const），
 * 因此把图标元数据与校验函数放在独立模块，供组件与 TreeMenu 复用。
 */
import * as Icons from '@element-plus/icons-vue'

// ============ 图标全集 ============

/** 全量图标组件映射：{ 图标名 => 组件 } */
export const ICON_COMPONENTS: Record<string, Component> = Icons

/** 全部合法图标名（模块级常量，避免每次渲染重复计算） */
export const ALL_ICON_NAMES = Object.keys(Icons)

/**
 * 判断图标名是否为 element-plus 合法图标
 * @param name 图标名（如 User / Folder）
 * @returns true = 合法；false = 未知（视图层应回退默认图标）
 */
export function isKnownIcon(name: string): boolean {
  return !!name && Object.hasOwn(Icons, name)
}

// ============ 分类规则（按名称关键词匹配；未命中任何分类的归入「其他」） ============

export type IconCategoryKey = 'all' | 'direction' | 'edit' | 'media' | 'system' | 'other'

interface IconCategoryRule {
  key: Exclude<IconCategoryKey, 'all' | 'other'>
  keywords: string[]
}

/** 分类规则：关键词按名称子串匹配，先命中先归属；「其他」为兜底 */
const CATEGORY_RULES: IconCategoryRule[] = [
  { key: 'direction', keywords: ['Arrow', 'Caret', 'DArrow', 'Top', 'Bottom', 'Left', 'Right', 'Back', 'Position', 'Sort', 'Rank', 'Expand', 'Fold', 'Open'] },
  { key: 'edit', keywords: ['Edit', 'Delete', 'Minus', 'Plus', 'Close', 'Check', 'Refresh', 'Upload', 'Download', 'Copy', 'Scissor', 'Crop', 'Remove', 'Add', 'Zoom', 'View', 'Hide', 'Select', 'Switch', 'TurnOff'] },
  { key: 'media', keywords: ['Video', 'Camera', 'Picture', 'Film', 'Mic', 'Microphone', 'Headset', 'Mute', 'Bell', 'Chat', 'Message', 'Comment', 'Notification'] },
  { key: 'system', keywords: ['Setting', 'User', 'Lock', 'Unlock', 'Key', 'Home', 'Menu', 'Grid', 'Search', 'Data', 'Histogram', 'PieChart', 'Trend', 'Monitor', 'Cpu', 'Warn', 'Question', 'Help', 'Clock', 'Timer', 'Calendar', 'Location', 'Map', 'Info'] },
]

/** 分类中文文案（UI 展示用） */
export const CATEGORY_LABELS: Record<IconCategoryKey, string> = {
  all: '全部',
  direction: '方向',
  edit: '编辑',
  media: '媒体',
  system: '系统',
  other: '其他',
}

/** 图标名 → 分类 映射（模块构建一次） */
export const ICON_CATEGORY_MAP = new Map<string, IconCategoryKey>()

for (const name of ALL_ICON_NAMES) {
  const hit = CATEGORY_RULES.find(rule => rule.keywords.some(kw => name.includes(kw)))
  ICON_CATEGORY_MAP.set(name, hit ? hit.key : 'other')
}
