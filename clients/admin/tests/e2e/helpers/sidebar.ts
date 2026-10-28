import type { Locator, Page } from '@playwright/test'
import { expect } from '@playwright/test'

/**
 * 侧边栏折叠（mini）菜单交互公共操作
 *
 * 供各 e2e 用例复用，避免重复写"进入折叠态 / 选有子项的图标 / 打开浮层"。
 * 依赖：storageState 已提供登录态（无需登录）。
 */

/**
 * 进入折叠态：先导航到应用（使页面进入 http origin，storageState 下首访为 about:blank 时无 localStorage），
 * 再写入折叠偏好并 reload（SPA 须 reload 才重走 useLayoutData 初始化）
 */
export async function collapseSidebar(page: Page) {
  // storageState 恢复后页面可能在 about:blank；先导航到应用以进入安全上下文
  await page.goto('/#/')
  await page.evaluate('localStorage.setItem(\'sidebarCollapsed\',\'1\')')
  await page.reload({ waitUntil: 'networkidle' })
  await expect(page.locator('.mini .list-group h1').first()).toBeVisible({ timeout: 15_000 })
}

/**
 * 有子菜单的根菜单图标（mini 模式 h1 无内联文字，菜单名在 title 属性里）：
 * 匹配 AI 助手 / 系统管理 / 身份 等含子菜单的顶级项；首页无子项被排除。
 */
export const ROOT_WITH_CHILDREN
  = '.mini .list-group h1[title*="AI"], .mini .list-group h1[title*="系统"], .mini .list-group h1[title*="身份"]'

/** 选取一个"有子菜单"的根图标（默认第一个命中项） */
export function rootWithChildrenIcon(page: Page): Locator {
  return page.locator(ROOT_WITH_CHILDREN).first()
}

/** 已打开的浮层 */
export function openPopup(page: Page): Locator {
  return page.locator('.list-wrap.is-open').first()
}

/** 当前折叠态（mini）是否生效：侧栏窄到 46px 且有 mini 图标 */
export async function isMini(page: Page): Promise<boolean> {
  const width = (await page.locator('.main-left').boundingBox())?.width ?? 0
  return Math.round(width) <= 50
}
