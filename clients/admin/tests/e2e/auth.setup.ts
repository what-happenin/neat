import { fileURLToPath } from 'node:url'
import { expect, test as setup } from '@playwright/test'

/**
 * 登录态预置（Playwright setup project）
 *
 * 作用：真实浏览器登录一次 → 保存 localStorage/cookie 到 storageState 文件
 *       （tests/e2e/.auth/user.json）→ 所有用例共享，免重复登录。
 * 说明：neat 用 JWT（localStorage.admin_token），storageState 能完整保存；
 *       后端验证码测试环境已放宽（固定 4 位可通过）。
 */
const userFile = fileURLToPath(new URL('./.auth/user.json', import.meta.url))
// 登录按钮文案（"登 录"/"登录"间可能有空格），正则放模块级避免每次调用重复编译
const LOGIN_BUTTON = /登\s*录/

setup('登录并存 storageState', async ({ page }) => {
  await page.goto('/#/account/login')
  await page.getByPlaceholder('请输入账户名').fill(process.env.E2E_USER ?? 'superadmin')
  await page.getByPlaceholder('请输入密码').fill(process.env.E2E_PASSWORD ?? 'Qwe!23')
  await page.getByPlaceholder('请输入验证码').fill('8888')
  await page.getByRole('button', { name: LOGIN_BUTTON }).click()
  // 登录成功标志：侧栏出现（主布局可见）
  await expect(page.locator('.main-left')).toBeVisible({ timeout: 15_000 })
  // 保存登录态
  await page.context().storageState({ path: userFile })
})
