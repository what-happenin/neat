import { expect, test } from '@playwright/test'
import { collapseSidebar, openPopup, rootWithChildrenIcon } from './helpers/sidebar'

/**
 * 侧边栏折叠（mini）菜单交互 E2E
 * 对应需求：note/需求-01-侧边栏折叠菜单交互修复与规范化.md
 * 对应测试用例：note/测试-01-侧边栏折叠菜单.md（TC-04/05/06/07/08/19）
 *
 * 登录态由 auth.setup.ts 的 storageState 提供（免重复登录）。
 */

test.describe('侧边栏折叠菜单交互', () => {
  // 每个用例以 已登录 + 展开态 初始（storageState 不携带折叠偏好 → 默认展开）

  test('TC-04 悬停弹出浮层且不被裁剪', async ({ page }) => {
    await collapseSidebar(page)
    const target = rootWithChildrenIcon(page)
    await target.hover()
    const popup = openPopup(page)
    await expect(popup).toBeVisible()
    const box = await popup.boundingBox()
    expect(box).not.toBeNull()
    expect(box!.width).toBeGreaterThan(100)
  })

  test('TC-05 hover 可保持 + 点击钉住', async ({ page }) => {
    await collapseSidebar(page)
    const target = rootWithChildrenIcon(page)
    // hover 弹开
    await target.hover()
    await expect(openPopup(page)).toBeVisible()
    // 鼠标移入浮层：应保持展开（不因离开图标而收起）
    await page.mouse.move(700, 300) // 移到浮层内（浮层位于图标右侧）
    await expect(openPopup(page)).toBeVisible()
    // 点击图标钉住（click 固定），再移出浮层仍保持
    await target.click()
    await page.mouse.move(1200, 500)
    await expect(openPopup(page)).toBeVisible()
  })

  test('TC-06 浮层子项点击跳转并收起', async ({ page }) => {
    await collapseSidebar(page)
    const target = rootWithChildrenIcon(page)
    await target.click()
    const sub = openPopup(page).locator('a').first()
    await sub.click()
    await expect(openPopup(page)).not.toBeVisible()
    expect(page.url()).not.toContain('/account/login')
  })

  test('TC-07/08 外部点击与切路由收起', async ({ page }) => {
    await collapseSidebar(page)
    const target = rootWithChildrenIcon(page)
    await target.click()
    await expect(openPopup(page)).toBeVisible()
    // 外部点击收起
    await page.mouse.click(1200, 600)
    await expect(openPopup(page)).not.toBeVisible()
    // 重新打开 → 切路由收起
    await target.click()
    await expect(openPopup(page)).toBeVisible()
    await page.evaluate('location.hash = \'#/identity/user/list\'')
    await expect(openPopup(page)).not.toBeVisible()
  })

  test('TC-19 折叠/展开状态持久化', async ({ page }) => {
    // 折叠后刷新
    await collapseSidebar(page)
    await expect(page.locator('.main-left')).toHaveCSS('width', '46px')
    await page.reload()
    await expect(page.locator('.main-left')).toHaveCSS('width', '46px')
    // 展开后刷新
    await page.locator('.head-nav-left a').click()
    await expect(page.locator('.main-left')).toHaveCSS('width', '226px')
    await page.reload()
    await expect(page.locator('.main-left')).toHaveCSS('width', '226px')
  })
})
