import { expect, test } from '@playwright/test'

/**
 * 账号管理改密/锁定/强制改密 E2E
 * 对应需求：note/需求-13-账号管理改密锁定与强制改密方案.md
 * 对应测试用例：note/测试用例-账号管理改密锁定与强制改密.md（E2E-ACC-01/02/03/04/06/07/09）
 *
 * 登录态由 auth.setup.ts 的 storageState 提供（免重复登录）。
 * E2E 覆盖浏览器特有行为：表单字段、按钮/状态列、强制改密跳转与守卫防绕过、设置页渲染。
 */

// 用例默认跑在英文浏览器环境（Chrome lang=en），而断言依赖中文文案；
// 这里统一把界面语言锚定为 zh-CN（与 common.lang 存储键一致），保证文字定位稳定。
const LANG_KEY = 'app_lang'

// 测试环境默认密码（与开发库 SysUserSeeder/TestAuth 保持一致）
const DEFAULT_PASSWORD = 'Qwe!23'
// 后端直连地址：page.request 走 5173（vite）会把 /api 以外的深度路径 fallback 到 index.html，
// 读配置这类非页面请求必须直接打后端 5200 才拿到 JSON。
const API_BASE = 'http://localhost:5200'

function useChineseUi(page: import('@playwright/test').Page) {
  return page.addInitScript((key) => {
    localStorage.setItem(key, 'zh-CN')
  }, LANG_KEY)
}

/**
 * SPA 内 hash 路由跳转：直接改 location.hash 触发 Vue Router（hash 模式）导航。
 * 不要用 page.goto——首屏路由守卫异步 loadRoutes 期间，同会话内第二次 page.goto
 * 的纯 hash 导航会被吞掉（URL 不变化、页面停在原路由），已实测复现并规避。
 */
async function spaNavigate(page: import('@playwright/test').Page, route: string) {
  await page.evaluate((r) => { window.location.hash = r }, route)
  await page.waitForURL(new RegExp(route), { timeout: 15_000 })
}

test.beforeEach(async ({ page }) => {
  await useChineseUi(page)
})

/**
 * 通过 API 确保安全策略已配置默认密码（E2E-ACC-02 新增用户的前置）：
 * 开发库 SecurityPolicy 若为旧行，可能缺 DefaultPassword，新增会被后端拒（400）。
 * 幂等：读取现有配置，已有默认密码则跳过。
 */
async function ensureDefaultPassword(page: import('@playwright/test').Page) {
  await page.goto('/#/')
  const token = await page.evaluate(() => {
    const raw = localStorage.getItem('admin_token')
    if (!raw)
return null
    try { return JSON.parse(raw).accessToken ?? null }
 catch { return null }
  })
  const auth = { Authorization: `Bearer ${token}` }
  const current = await page.request.get(`${API_BASE}/api/admin/system/config/account`, { headers: auth })
  if (current.ok) {
    const body = await current.json()
    const sp = body?.securityPolicy ?? {}
    if (sp.defaultPassword)
return
  }
  const save = await page.request.post(`${API_BASE}/api/admin/system/config/account`, {
    headers: auth,
    data: {
      register: { regStatus: 0, regVerify: 1, regMsgStatus: 0 },
      securityPolicy: { defaultPassword: DEFAULT_PASSWORD, enableForcePasswordChange: true },
    },
  })
  if (!save.ok) {
    throw new Error(`配置默认密码失败: ${save.status()} ${await save.text()}`)
  }
}

test.describe('账号管理改密锁定与强制改密', () => {
  test('E2E-ACC-01 账号新增/编辑弹框无密码字段', async ({ page }) => {
    await page.goto('/#/identity/user/edit')
    // 首导航必须先等页面真实渲染（正断言），否则后面的 hash 跳转可能被首屏守卫吞掉
    await expect(page.locator('form')).toBeVisible({ timeout: 15_000 })
    // 新增页：不应有登录密码输入框
    await expect(page.getByLabel('登录密码', { exact: false })).toHaveCount(0)
    await expect(page.getByPlaceholder('请输入登录密码')).toHaveCount(0)
    // 编辑页同样无密码字段（导航到列表点第一个编辑）
    await spaNavigate(page, '/identity/user/list')
    await expect(page.locator('.el-table__row').first()).toBeVisible({ timeout: 15_000 })
    const editBtn = page.locator('.el-table__row').first().locator('button:has(.el-icon-edit)')
    if (await editBtn.count() > 0) {
      await editBtn.first().click()
      await expect(page.locator('form')).toBeVisible({ timeout: 15_000 })
      await expect(page.getByLabel('登录密码', { exact: false })).toHaveCount(0)
    }
  })

  test('E2E-ACC-02 新建用户成功提示默认密码创建', async ({ page }) => {
    // 前置：确保安全策略已配置默认密码（新增用户依赖，未配置会被后端拒）
    await ensureDefaultPassword(page)
    // ensureDefaultPassword 里 goto('/#/') 后可能还没等 SPA 首屏就绪就返回，此时 hash 跳转仍可能被吞；
    // 先断言仪表盘渲染，确保路由守卫（异步 loadRoutes）已安定再导航
    await expect(page.getByText('今日活跃')).toBeVisible({ timeout: 15_000 })
    await spaNavigate(page, '/identity/user/edit')
    await expect(page.locator('form')).toBeVisible({ timeout: 15_000 })
    const userName = `e2e_acc_${Date.now().toString(36)}`
    // 填写必填字段（角色选择第一个、用户名——placeholder 来自 i18n「唯一名称，不可重复」）
    await page.locator('.el-select').first().click()
    await page.locator('.el-select-dropdown__item').first().click()
    await page.getByPlaceholder('唯一名称，不可重复').fill(userName)
    await page.getByRole('button', { name: /保存|确\s*认/ }).first().click()
    // 新增成功 → 提示"默认密码"或跳回列表
    await expect(page).toHaveURL(/#\/identity\/user\/list/, { timeout: 15_000 })
    // 新增成功的成功提示应含"默认密码"字样
    await expect(page.locator('.el-message', { hasText: '默认密码' }).first()).toBeVisible({ timeout: 10_000 })
  })

  test('E2E-ACC-03 重置密码二次确认且不显示明文', async ({ page }) => {
    await page.goto('/#/identity/user/list')
    await expect(page.locator('.el-table__row').first()).toBeVisible({ timeout: 15_000 })
    // 操作列按钮为「图标 + title(tooltip)」形态，按 title 定位"重置密码"
    const resetBtn = page.locator('.el-table__row').first().locator('button[title="重置密码"]')
    if (await resetBtn.count() === 0) {
      test.skip(true, '当前行无重置密码操作（受权限/数据影响），跳过')
    }
    await resetBtn.first().click()
    // 二次确认弹窗
    await expect(page.locator('.el-message-box')).toBeVisible()
    await page.locator('.el-message-box__btns button:has-text("确定")').click()
    // 成功后提示不显示明文密码（toast 文本不得含密码字面量）
    await expect(page.locator('.el-message')).toBeVisible({ timeout: 10_000 })
    const text = await page.locator('.el-message').last().textContent()
    expect(text ?? '').not.toContain('Qwe!23')
  })

  test('E2E-ACC-04 锁定/解锁状态列切换', async ({ page }) => {
    await page.goto('/#/identity/user/list')
    await expect(page.locator('.el-table__row').first()).toBeVisible({ timeout: 15_000 })
    // 未锁定行显示"锁定"按钮（title 定位）；已锁定行显示"解锁"
    const lockBtn = page.locator('.el-table__row').first().locator('button[title="锁定"]')
    if (await lockBtn.count() === 0) {
      const unlockBtn = page.locator('.el-table__row').first().locator('button[title="解锁"]')
      if (await unlockBtn.count() === 0) {
        test.skip(true, '当前行无锁定/解锁操作，跳过')
      }
      await unlockBtn.first().click()
    }
    else {
      await lockBtn.first().click()
    }
    await page.locator('.el-message-box__btns button:has-text("确定")').click()
    await expect(page.locator('.el-message')).toBeVisible({ timeout: 10_000 })
  })

  test('E2E-ACC-06 强制改密登录跳转', async ({ page }) => {
    // 强制改密需被重置用户 + 开关开的完整闭环，E2E 复用接口已铺数据时验证跳转；
    // 无数据时通过 store 直接模拟 token 强制标记（前端路由守卫行为）
    // 先导航进应用（storageState 恢复后首访为 about:blank，直接 evaluate localStorage 会 SecurityError）
    await page.goto('/#/')
    // 读取当前登录态 localStorage 的 token 后改写 forceChangePassword，验证守卫跳转
    await page.evaluate(() => {
      const raw = localStorage.getItem('admin_token')
      if (raw) {
        const token = JSON.parse(raw)
        token.forceChangePassword = true
        localStorage.setItem('admin_token', JSON.stringify(token))
      }
    })
    await page.reload()
    // 守卫应跳转强制改密页（含 /account/force-password 前缀）
    await expect(page).toHaveURL(/#\/account\/force-password/, { timeout: 15_000 })
    await expect(page.getByText('强制修改密码')).toBeVisible()
  })

  test('E2E-ACC-07 改密前直输受保护路由被拦回', async ({ page }) => {
    // 先导航进应用（storageState 恢复后首访为 about:blank，直接 evaluate localStorage 会 SecurityError）
    await page.goto('/#/')
    await page.evaluate(() => {
      const raw = localStorage.getItem('admin_token')
      if (raw) {
        const token = JSON.parse(raw)
        token.forceChangePassword = true
        localStorage.setItem('admin_token', JSON.stringify(token))
      }
    })
    // reload 让 Pinia store 重读 localStorage（SPA 内直接 goto 不会重建 store）
    await page.reload()
    // 强制改密标记下访问任意受保护路由都应被守卫拦回改密页
    await expect(page).toHaveURL(/#\/account\/force-password/, { timeout: 15_000 })
  })

  test('E2E-ACC-09 设置页账号配置字段渲染', async ({ page }) => {
    await page.goto('/#/system/config')
    // 默认在"基本信息" Tab（SiteBaseForm），需切到"账号设置" Tab
    const accountTab = page.locator('.el-tabs__item:has-text("账号设置")')
    await expect(accountTab).toBeVisible({ timeout: 15_000 })
    await accountTab.click()
    // 切到账号设置后，安全策略卡片应可见（用 :visible 过滤其它 Tab 隐藏的同名卡片）
    const accountCard = page.locator('.setting-card:visible').first()
    await expect(accountCard).toBeVisible()
    await expect(page.getByText('默认密码', { exact: false }).first()).toBeVisible()
    await expect(page.getByText('强制首次改密', { exact: false }).first()).toBeVisible()
  })
})
