<script setup lang="ts">
import type { BeianFootprint } from '@/components/common/Footer.vue'
import type { LoginPanelAlign } from '@/composables/useLoginPanelAlign'
import { Check } from '@element-plus/icons-vue'
import { computed, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import brandLogo from '@/assets/images/logo.png'
import Footer from '@/components/common/Footer.vue'
import LangSwitch from '@/components/common/LangSwitch.vue'
import { LOGIN_PANEL_ALIGN_OPTIONS, useLoginPanelAlign } from '@/composables/useLoginPanelAlign'
import httpClient from '@/request/http'
import { THEME_PRESETS, useThemeStore } from '@/stores/theme'
import { loadFile } from '@/utils/url/file-url'

/**
 * 账号页统一分栏布局（登录/注册/忘记密码/强制改密共用）：
 * 左侧为品牌展示区（配置背景图或默认渐变 + 装饰 + 标语），右侧为白底表单面板。
 * 各页面只需通过默认 slot 提供自己的表单内容，左侧视觉与整体氛围全量复用。
 *
 * 顶栏：左侧品牌区（logo + 系统配置主站名 + 版本号），右上悬浮胶囊（调色盘切主题色 + 布局对齐切换 + 语言）。
 * 布局对齐本地持久化，右=插画左表单右（默认）、左=对调、中=隐藏插画全宽居中悬浮。
 * 左品牌区配色全部取 --el-color-primary 系列（color-mix 混色），随主题切换联动变色。
 */
const props = defineProps<{
  /** 右侧面板主标题 */
  title: string
  /** 左侧品牌标语（可选，缺省时左区不显示文案条） */
  brandSlogan?: string
  /** 左侧背景图（可选，缺省回退 CSS 渐变） */
  backgroundImage?: string | null
}>()

const { t } = useI18n()
const themeStore = useThemeStore()
const { panelAlign } = useLoginPanelAlign()

/** 调色盘展开态：hover 之外提供 click 通道（键盘/纯触屏设备可点开） */
const paletteOpen = ref(false)

/** 左区背景图（配置优先，未配置回退 CSS 渐变） */
const brandBg = computed(() => loadFile(props.backgroundImage || ''))

/** 站点信息（匿名 footprint 接口：主站名/版本/备案；登录页未登录读取） */
const siteInfo = ref<BeianFootprint>({})

/** 顶栏主站名：系统配置优先，缺省回退内置品牌名 */
const siteName = computed(() => siteInfo.value.webName?.trim() || t('account.auth.loginBrandName'))

/** 加载站点信息（匿名接口，失败静默，不影响页面渲染） */
async function loadSiteInfo() {
  try {
    const res = await httpClient.get('/api/admin/system/config/footprint')
    siteInfo.value = Array.isArray(res) ? {} : ((res as BeianFootprint) ?? {})
  }
  catch {
    siteInfo.value = {}
  }
}

onMounted(loadSiteInfo)

/** 布局对齐选项（value 与持久化键一致，label 走 i18n） */
const alignOptions = LOGIN_PANEL_ALIGN_OPTIONS.map(value => ({
  value,
  labelKey: `account.auth.panelAlign${value.charAt(0).toUpperCase()}${value.slice(1)}` as const,
}))

/** 布局对齐图标（FastAPIAdmin 同款 Remix linear 图标，内联 SVG，填色跟随主题色） */
const ALIGN_ICONS: Record<LoginPanelAlign, string> = {
  left: '<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true"><path d="M21 3C21.5523 3 22 3.44772 22 4V20C22 20.5523 21.5523 21 21 21H3C2.44772 21 2 20.5523 2 20V4C2 3.44772 2.44772 3 3 3H21ZM20 5H4V19H20V5ZM8 7V17H6V7H8Z"/></svg>',
  center: '<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true"><path d="M11 5H5V19H11V5ZM13 5V19H19V5H13ZM4 3H20C20.5523 3 21 3.44772 21 4V20C21 20.5523 20.5523 21 20 21H4C3.44772 21 3 20.5523 3 20V4C3 3.44772 3.44772 3 4 3Z"/></svg>',
  right: '<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true"><path d="M21 3C21.5523 3 22 3.44772 22 4V20C22 20.5523 21.5523 21 21 21H3C2.44772 21 2 20.5523 2 20V4C2 3.44772 2.44772 3 3 3H21ZM20 5H4V19H20V5ZM18 7V17H16V7H18Z"/></svg>',
}

/** 调色盘图标（FastAPIAdmin 同款 Remix palette-line，内联 SVG） */
const PALETTE_ICON = '<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true"><path d="M12 2C17.5222 2 22 5.97778 22 10.8889C22 13.9556 19.5111 16.4444 16.4444 16.4444H14.4778C13.5556 16.4444 12.8111 17.1889 12.8111 18.1111C12.8111 18.5333 12.9778 18.9222 13.2333 19.2111C13.5 19.5111 13.6667 19.9 13.6667 20.3333C13.6667 21.2556 12.9 22 12 22C6.47778 22 2 17.5222 2 12C2 6.47778 6.47778 2 12 2ZM10.8111 18.1111C10.8111 16.0843 12.451 14.4444 14.4778 14.4444H16.4444C18.4065 14.4444 20 12.851 20 10.8889C20 7.1392 16.4677 4 12 4C7.58235 4 4 7.58235 4 12C4 16.19 7.2226 19.6285 11.324 19.9718C10.9948 19.4168 10.8111 18.7761 10.8111 18.1111ZM7.5 12C6.67157 12 6 11.3284 6 10.5C6 9.67157 6.67157 9 7.5 9C8.32843 9 9 9.67157 9 10.5C9 11.3284 8.32843 12 7.5 12ZM16.5 12C15.6716 12 15 11.3284 15 10.5C15 9.67157 15.6716 9 16.5 9C17.3284 9 18 9.67157 18 10.5C18 11.3284 17.3284 12 16.5 12ZM12 9C11.1716 9 10.5 8.32843 10.5 7.5C10.5 6.67157 11.1716 6 12 6C12.8284 6 13.5 6.67157 13.5 7.5C13.5 8.32843 12.8284 9 12 9Z"/></svg>'

function onPanelAlign(command: string | number | object) {
  if ((LOGIN_PANEL_ALIGN_OPTIONS as string[]).includes(command as string)) {
    panelAlign.value = command as LoginPanelAlign
  }
}

/** 下拉图标：选中态钩。用 v-html 渲染内联 SVG 字符串 */
function alignIcon(align: LoginPanelAlign): string {
  return ALIGN_ICONS[align]
}
</script>

<template>
  <div class="login-page" :class="`login-page--${panelAlign}`">
    <!-- 顶栏：左侧品牌区（主站名+版本号）+ 右上悬浮操作胶囊（主题配色 + 布局对齐 + 语言） -->
    <header class="auth-topbar">
      <div class="auth-topbar__brand">
        <img :src="brandLogo" alt="logo" class="auth-topbar__logo">
        <span class="auth-topbar__site-name">{{ siteName }}</span>
        <span v-if="siteInfo.webVersion" class="auth-topbar__version">{{ siteInfo.webVersion }}</span>
      </div>
      <div class="auth-topbar__actions">
        <!-- 主题配色：悬停或点击展开色点 -->
        <div class="color-picker-expandable">
          <div
            id="theme-color-dots"
            class="color-dots"
            :class="{ 'is-open': paletteOpen }"
            role="group"
            :aria-label="t('theme.label')"
          >
            <button
              v-for="preset in THEME_PRESETS"
              :key="preset.key"
              type="button"
              class="color-dot"
              :class="{ active: themeStore.current === preset.key }"
              :style="{ background: preset.color }"
              :aria-label="t(preset.i18nKey)"
              :aria-pressed="themeStore.current === preset.key"
              @click="themeStore.setTheme(preset.key)"
            >
              <el-icon v-if="themeStore.current === preset.key">
                <Check />
              </el-icon>
            </button>
          </div>
          <button
            class="auth-topbar__action palette-btn"
            type="button"
            :aria-label="t('theme.label')"
            :aria-expanded="paletteOpen"
            aria-controls="theme-color-dots"
            @click="paletteOpen = !paletteOpen"
          >
            <span class="palette-icon" v-html="PALETTE_ICON" />
          </button>
        </div>

        <!-- 布局对齐：左 / 中 / 右 -->
        <el-dropdown trigger="click" popper-class="auth-layout-dropdown" @command="onPanelAlign">
          <button class="auth-topbar__action layout-btn" type="button" :aria-label="t('account.auth.panelAlignLabel')">
            <span class="layout-icon" v-html="alignIcon(panelAlign)" />
          </button>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item
                v-for="opt in alignOptions"
                :key="opt.value"
                :command="opt.value"
                :class="{ 'is-active': panelAlign === opt.value }"
              >
                <span class="align-item__icon" v-html="alignIcon(opt.value)" />
                <span class="align-item__label">{{ t(opt.labelKey) }}</span>
                <el-icon v-if="panelAlign === opt.value" class="align-item__check">
                  <Check />
                </el-icon>
              </el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>

        <!-- 语言切换 -->
        <LangSwitch color-class="auth-topbar__lang" />
      </div>
    </header>

    <!-- 左图右表单：桌面端左右分栏，窄屏上下堆叠 -->
    <div class="login-split">
      <!-- 左：品牌图区（居中布局隐藏） -->
      <section
        v-if="panelAlign !== 'center'"
        class="login-brand"
        :class="{ 'is-image': !!brandBg }"
        :style="brandBg ? { backgroundImage: `url('${brandBg}')` } : {}"
      >
        <div class="brand-overlay" />
        <div class="brand-decor" aria-hidden="true">
          <span class="decor-circle decor-circle-lg" />
          <span class="decor-circle decor-circle-sm" />
          <span class="decor-square decor-square-left" />
          <span class="decor-square decor-square-right" />
        </div>
        <div class="brand-inner">
          <div class="brand-stage" aria-hidden="true">
            <div class="stage-window">
              <span class="stage-window-frame" />
              <span class="stage-window-bar" />
              <span class="stage-window-block" />
            </div>
            <div class="stage-card stage-card-main">
              <span class="stage-card-check" />
            </div>
            <div class="stage-card stage-card-side" />
          </div>
          <div v-if="brandSlogan" class="brand-copy">
            <span class="brand-copy-line" />
            <div class="brand-slogan">
              {{ brandSlogan }}
            </div>
          </div>
        </div>
      </section>

      <!-- 右：表单面板（卡片垂直居中，底部版权/备案贴表单下方） -->
      <main class="login-panel">
        <div class="login-card">
          <div class="title-block">
            <div class="title">
              {{ title }}
            </div>
          </div>

          <!-- 页面自定义的表单内容 -->
          <slot />
        </div>

        <!-- 底部备案信息（共享组件：公安部 logo + ICP 文字 + 版权）：位于表单下方，非背景图下 -->
        <div class="account-footer">
          <!-- 用 null（而非空串）传递：Footer 内部 ?? 回退链（prop → 自行拉取 footprint → 内置名）仍可生效 -->
          <Footer
            :web-name="siteInfo.webName ?? null"
            :icp-record="siteInfo.icpRecord ?? null"
            :gongan-record="siteInfo.gonganRecord ?? null"
          />
        </div>
      </main>
    </div>
  </div>
</template>

<style lang="scss" scoped>
@use '@/assets/scss/utils/variables' as *;

.login-page {
  // 全屏铺满：账号页独占根容器（flex column sticky-footer：分栏吃满剩余高度，底部备案/版权贴底可见）
  display: flex;
  flex-direction: column;
  min-height: 100dvh;
  width: 100%;
  padding: 0;
  margin: 0;
  background: #fff;
  text-align: left;
  overflow-y: auto;

  // ============ 顶栏：左侧品牌区 + 右上角悬浮操作胶囊 ============
  .auth-topbar {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    z-index: 100;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 14px 20px;
    pointer-events: none; // 不挡表单操作，仅品牌区/胶囊本体可点
  }

  // 左：品牌区（logo + 主站名 + 版本徽章）
  .auth-topbar__brand {
    pointer-events: auto;
    display: flex;
    align-items: center;
    gap: 10px;
    min-width: 0;
  }

  .auth-topbar__logo {
    height: 30px;
    object-fit: contain;
    flex: none;
  }

  .auth-topbar__site-name {
    min-width: 0;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    color: #1c1c1c;
    font-size: 15px;
    font-weight: 600;
    letter-spacing: -0.01em;
  }

  // 版本徽章（仿 FastAPIAdmin：主色文字 + 主色浅底 + 描边圆角胶囊）
  .auth-topbar__version {
    flex: none;
    padding: 2px 8px;
    font-size: 11px;
    font-weight: 700;
    font-variant-numeric: tabular-nums;
    line-height: 1.4;
    color: var(--el-color-primary);
    background: color-mix(in srgb, var(--el-color-primary) 9%, transparent);
    border: 1px solid color-mix(in srgb, var(--el-color-primary) 22%, transparent);
    border-radius: 999px;
  }

  .auth-topbar__actions {
    pointer-events: auto;
    flex: none;
    display: flex;
    align-items: center;
    gap: 4px;
    padding: 5px 8px;
    background: rgba(255, 255, 255, 0.92);
    border: 1px solid rgba(28, 28, 28, 0.08);
    border-radius: 999px;
    box-shadow: 0 2px 12px rgba(0, 0, 0, 0.06);
    backdrop-filter: blur(10px);
  }

  .auth-topbar__action {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 32px;
    height: 32px;
    border: none;
    border-radius: 999px;
    background: transparent;
    cursor: pointer;
    color: var(--el-color-primary);
    transition: background-color 0.2s, color 0.2s;

    &:hover {
      background: rgba(28, 28, 28, 0.06);
    }
  }

  .layout-icon {
    display: inline-flex;
    align-items: center;
    justify-content: center;
  }

  .palette-icon {
    display: inline-flex;
    align-items: center;
    justify-content: center;
  }

  :deep(.auth-topbar__lang) {
    color: var(--el-color-primary);
    padding: 0 6px;

    &:hover {
      color: var(--el-color-primary);
    }
  }

  // ---- 主题配色：悬停展开色点 ----
  .color-picker-expandable {
    position: relative;
    display: flex;
    align-items: center;
  }

  .color-dots {
    position: absolute;
    right: calc(100% + 8px);
    display: flex;
    align-items: center;
    gap: 6px;
    padding: 6px 10px;
    background: #fff;
    border-radius: 999px;
    box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
    opacity: 0;
    pointer-events: none;
    transform: translateX(8px);
    transition: opacity 0.2s, transform 0.2s;
  }

  // hover 桥：按钮与色点条之间隔着 8px 间隙，光标移到色点上时祖先不再匹配 :hover，
  // 需让 .color-dots 自身悬停也保持展开，避免「移过去即闪灭」
  .color-picker-expandable:hover .color-dots,
  .color-picker-expandable .color-dots:hover,
  .color-picker-expandable:focus-within .color-dots,
  .color-picker-expandable .color-dots.is-open {
    opacity: 1;
    pointer-events: auto;
    transform: translateX(0);
  }

  .color-dot {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 20px;
    height: 20px;
    padding: 0;
    border: 1px solid rgba(0, 0, 0, 0.08);
    border-radius: 50%;
    background: transparent;
    cursor: pointer;
    color: #fff;
    transition: transform 0.18s;

    &:hover {
      transform: scale(1.18);
    }

    &.active {
      border-color: rgba(0, 0, 0, 0.35);
      box-shadow: 0 0 0 2px rgba(0, 0, 0, 0.06);
    }

    :deep(.el-icon) {
      font-size: 12px;
      font-weight: 700;
    }
  }

  // ============ 全屏左右分栏（无中间卡片框） ============
  // flex: 1 撑满 .login-page 剩余高度（扣除顶栏滚动区与底部 footer），footer 贴底可见
  .login-split {
    position: relative;
    z-index: 1;
    display: flex;
    flex: 1 0 auto;
    width: 100%;
    min-height: 0;
    margin: 0;
    background: #fff;
  }

  // 布局对齐：左 = 插画右表单左（对调）
  &.login-page--left .login-split {
    flex-direction: row-reverse;
  }

  // 布局对齐：中 = 隐藏插画，全宽居中悬浮（背景渐变随主题联动）
  &.login-page--center {
    .login-split {
      background:
        radial-gradient(circle at 78% 8%, rgba(255, 255, 255, 0.7) 0, rgba(255, 255, 255, 0.7) 34px, transparent 35px),
        color-mix(in srgb, var(--el-color-primary-light-9) 100%, #fff);
    }

    .login-panel {
      flex: 1 1 auto;
      padding: 96px 24px 40px;
      background: transparent;
    }

    .login-card {
      max-width: 460px;
      padding: 40px 38px 26px;
      background: rgba(255, 255, 255, 0.94);
      border-radius: 22px;
      box-shadow: 0 18px 50px rgba(0, 0, 0, 0.08);
    }
  }

  // ---- 左：品牌图区 ----
  .login-brand {
    position: relative;
    flex: 1 1 auto;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    // 背景随主题色联动：基础色 = primary-light-9 混白，装饰环/方块取自 primary 透明混色
    background:
      radial-gradient(circle at 78% 8%, rgba(255, 255, 255, 0.78) 0, rgba(255, 255, 255, 0.78) 34px, transparent 35px),
      radial-gradient(circle at 74% 8%, color-mix(in srgb, var(--el-color-primary) 5%, transparent) 0, color-mix(in srgb, var(--el-color-primary) 5%, transparent) 182px, transparent 183px),
      color-mix(in srgb, var(--el-color-primary-light-9) 100%, #fff);
    background-size: cover;
    background-position: center;
    padding: 28px 36px 44px;

    &.is-image {
      background-position: center;

      .brand-overlay {
        content: '';
        position: absolute;
        inset: 0;
        background: rgba(255, 255, 255, 0.7);
      }
    }

    .brand-overlay {
      position: absolute;
      inset: 0;
      pointer-events: none;
    }

    .brand-decor {
      position: absolute;
      inset: 0;
      pointer-events: none;
    }

    .decor-circle,
    .decor-square {
      position: absolute;
      opacity: 0.72;
    }

    .decor-circle {
      border: 1px solid color-mix(in srgb, var(--el-color-primary) 9%, transparent);
      border-radius: 50%;
    }

    .decor-circle-lg {
      top: 74px;
      left: 120px;
      width: 46px;
      height: 46px;
    }

    .decor-circle-sm {
      top: 152px;
      left: 60px;
      width: 12px;
      height: 12px;
      background: color-mix(in srgb, var(--el-color-primary) 9%, transparent);
      border: 0;
    }

    .decor-square {
      background: color-mix(in srgb, var(--el-color-primary) 5%, transparent);
      transform: rotate(24deg);
    }

    .decor-square-left {
      bottom: 188px;
      left: 72px;
      width: 56px;
      height: 56px;
    }

    .decor-square-right {
      right: 132px;
      bottom: 120px;
      width: 72px;
      height: 72px;
      transform: rotate(45deg);
    }

    .brand-inner {
      position: relative;
      z-index: 1;
      display: flex;
      flex: 1;
      flex-direction: column;
      color: #1c1c1c;
    }

    .brand-stage {
      position: relative;
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 360px;
      padding: 48px 56px 32px;
    }

    .stage-window {
      position: relative;
      width: min(340px, 48%);
      aspect-ratio: 1.12;
      border: 2px solid color-mix(in srgb, var(--el-color-primary) 10%, transparent);
      border-radius: 22px 22px 28px 28px;
      background: rgba(255, 255, 255, 0.78);
      box-shadow: 0 24px 50px color-mix(in srgb, var(--el-color-primary) 8%, transparent);
      transform: perspective(680px) rotateX(18deg) rotateY(-22deg);
    }

    .stage-window-frame {
      position: absolute;
      inset: 24px;
      border: 2px solid color-mix(in srgb, var(--el-color-primary) 9%, transparent);
      border-radius: 14px;
    }

    .stage-window-bar {
      position: absolute;
      left: 28px;
      right: 28px;
      bottom: 28px;
      height: 14px;
      border-radius: 999px;
      background: color-mix(in srgb, var(--el-color-primary) 9%, transparent);
    }

    .stage-window-block {
      position: absolute;
      left: 50%;
      top: 50%;
      width: 96px;
      height: 72px;
      border-radius: 18px;
      background: var(--el-color-primary);
      transform: translate(-50%, -50%);
      box-shadow: 0 16px 28px color-mix(in srgb, var(--el-color-primary) 16%, transparent);
    }

    .stage-card {
      position: absolute;
      border: 1px solid color-mix(in srgb, var(--el-color-primary) 9%, transparent);
      border-radius: 22px;
      background: rgba(255, 255, 255, 0.92);
      box-shadow: 0 18px 32px color-mix(in srgb, var(--el-color-primary) 8%, transparent);
    }

    .stage-card-main {
      top: 88px;
      right: 24%;
      width: 148px;
      height: 118px;
    }

    .stage-card-side {
      left: 23%;
      top: 94px;
      width: 96px;
      height: 72px;
      transform: rotate(18deg);
    }

    .stage-card-check {
      position: absolute;
      left: 50%;
      top: 50%;
      width: 42px;
      height: 22px;
      border-bottom: 6px solid var(--el-color-primary);
      border-left: 6px solid var(--el-color-primary);
      transform: translate(-50%, -58%) rotate(-45deg);
    }

    .brand-copy {
      max-width: 460px;
      padding-left: 6px;
    }

    .brand-copy-line {
      display: block;
      width: 88px;
      height: 4px;
      margin-bottom: 20px;
      border-radius: 999px;
      background: var(--el-color-primary);
    }

    .brand-slogan {
      color: #1c1c1c;
      font-size: 34px;
      font-weight: 600;
      line-height: 1.35;
      letter-spacing: -0.02em;
    }
  }

  // ---- 右：表单面板（column：卡片 flex:1 垂直居中 + 底部版权/备案贴表单下方） ----
  .login-panel {
    position: relative;
    flex: 0 0 clamp(570px, 50vw, 740px);
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    padding: 88px 52px 40px;
    background: #fff;
  }

  .login-card {
    width: 100%;
    // 卡片随面板加宽：内容（表单/按钮）同步变宽；flex:1 吃掉剩余高度，foot 贴底
    max-width: 480px;
    flex: 1 0 auto;
    display: flex;
    flex-direction: column;
    justify-content: center;
    min-height: 0;
  }

  .title-block {
    margin-bottom: 24px;
  }

  .title {
    margin: 0 0 6px;
    height: auto;
    line-height: 1.3;
    color: #1c1c1c;
    font-size: 34px;
    font-weight: 700;
    letter-spacing: -0.03em;
    text-align: left;
    background: transparent;
    box-shadow: none;
    border: none;
  }

  .account-footer {
    // 文档流贴底（Flexbox sticky-footer 的固定尾部）：紧跟表单卡片之后，
    // 不受背景图（左）影响；不再 pointer-events:none，ICP/公安链接可点击跳转
    flex: 0 0 auto;
    width: 100%;
    display: flex;
    justify-content: center;
    padding: 14px 0 4px;
    color: rgba(28, 28, 28, 0.68);
  }
}

// ============ 窄屏堆叠（<992px） ============
@media (max-width: 991px) {
  .login-page {
    align-items: stretch;
    overflow-y: auto;
    padding: 0;

    .auth-topbar {
      padding: 10px 14px;
    }

    // 触屏无 hover，主题配色展开依赖悬停 → 隐藏（纯触屏设备：手机/平板，含 992px+ 横屏平板）
    @media (hover: none) {
      .color-picker-expandable {
        display: none;
      }
    }

    .login-split {
      flex-direction: column !important; // 覆盖左/右对调，窄屏统一上下
      width: 100%;
      min-height: 0;
    }

    .login-brand {
      flex: none;
      min-height: 260px;
      padding: 20px 22px 28px;

      .decor-square-right {
        right: 36px;
        bottom: 52px;
      }

      .brand-stage {
        min-height: 190px;
        padding: 24px 20px 18px;
      }

      .stage-window {
        width: 180px;
      }

      .stage-card-main {
        right: 18%;
        top: 44px;
        width: 110px;
        height: 88px;
      }

      .stage-card-side {
        left: 18%;
        top: 50px;
        width: 72px;
        height: 54px;
      }

      .brand-copy {
        max-width: 100%;
        padding-left: 0;
      }

      .brand-copy-line {
        width: 64px;
        margin-bottom: 14px;
      }

      .brand-slogan {
        font-size: 24px;
      }
    }

    .login-panel {
      flex-basis: auto;
      padding: 56px 24px 32px;
    }

    .title {
      font-size: 28px;
    }
  }
}

@media (max-width: 640px) {
  .login-page {
    flex-direction: column;
    justify-content: flex-start;

    .login-brand {
      min-height: auto;

      .decor-circle-lg,
      .decor-square-left,
      .decor-square-right {
        display: none;
      }

      .brand-stage {
        display: none;
      }
    }

    .login-panel {
      padding-inline: 18px;
    }

    .login-card {
      max-width: 100%;
      // 窄屏不强制弹性拉伸（表单内容自然高度），版权贴内容尾部即可
      flex: none;
    }
  }
}
</style>

<!--
  slot 内容属于父组件作用域，scoped 命中不到；这里用全局样式限定在 .login-panel .login-card
  容器内（全库唯一使用处），统一所有账号页（登录/注册/忘记密码/强制改密）的表单皮肤。
-->
<style lang="scss">
@use '@/assets/scss/utils/variables' as *;

.login-panel .login-card {
  // ---- 表单项与输入框 ----
  // 间距预留错误提示空间：el-form-item__error 绝对定位在字段下方，margin 不足时文字会被下一字段盖住
  .el-form-item {
    margin-bottom: 30px;
  }

  .el-input {
    height: 48px;
    font-size: 14px;
  }

  .el-input__wrapper {
    padding: 0 14px;
    border-radius: 14px;
    background: #f5f5f5;
    box-shadow: 0 0 0 1px transparent inset;
  }

  .el-input__wrapper.is-focus {
    background: #fff;
    box-shadow: 0 0 0 1px rgba(28, 28, 28, 0.2) inset;
  }

  .el-input__prefix-inner,
  .el-input__suffix-inner {
    color: rgba(28, 28, 28, 0.42);
  }

  // ---- 验证码行：输入框与右侧图形/发送按钮分开（不再连体） ----
  .code-row {
    display: flex;
    align-items: center;
    gap: 10px;
    width: 100%;

    .el-input {
      flex: 1 1 auto;
      min-width: 0;
    }
  }

  // 图形验证码（细边框让图片与浅底输入框区分开；120×44 与后端生成画布 1:1 贴合，显示更清晰）
  .code {
    flex: none;
    width: 112px;
    height: 44px;
    border: 1px solid rgba(28, 28, 28, 0.16);
    border-radius: 10px;
    box-sizing: border-box;
    vertical-align: middle;
    cursor: pointer;
  }

  // 短信发送按钮（独立块，与输入框留出间距）
  .sms-btn {
    flex: none;
    min-width: 116px;
    color: #1c1c1c;
  }

  .el-form-item__error {
    margin-top: 6px;
    line-height: 1.5;
  }

  // ---- 按钮 ----
  .el-button {
    height: 48px;
    font-size: 15px;
    border-radius: 14px;
  }

  // 主操作按钮：全页通栏主按钮（登录/注册/忘记密码/强制改密统一）
  .el-button.submit-btn {
    width: 100%;
    font-weight: 600;
    letter-spacing: 0.02em;
  }

  // ---- 辅助链接（去注册/去登录等）：字号 14、颜色加深至 0.78，保证可读性（对比度 ≥4.5:1）
  .helper-links {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 24px;
    font-size: 14px;
    gap: 12px;

    a,
    .el-button.is-link {
      color: rgba(28, 28, 28, 0.78);
      text-decoration: none;
      padding: 0 4px;
      transition: color 0.2s ease, text-decoration-color 0.2s ease;

      &:hover {
        color: #1c1c1c;
        text-decoration: underline;
        text-underline-offset: 2px;
      }
    }
  }
}

// 布局对齐下拉菜单（popper 挂在 body 下，需全局样式）
.auth-layout-dropdown {
  .el-dropdown-menu__item {
    display: flex;
    align-items: center;
    gap: 8px;

    &.is-active {
      color: var(--el-color-primary);
      font-weight: 600;
    }
  }

  .align-item__icon {
    display: inline-flex;
    align-items: center;
  }

  .align-item__label {
    flex: 1;
  }

  .align-item__check {
    font-size: 14px;
  }
}

@media (max-width: 640px) {
  .login-panel .login-card {
    .helper-links {
      flex-direction: column;
      align-items: flex-start;
    }
  }
}
</style>
