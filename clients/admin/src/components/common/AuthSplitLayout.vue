<script setup lang="ts">
import { computed } from 'vue'
import brandLogo from '@/assets/images/logo.png'
import Footer from '@/components/common/Footer.vue'
import LangSwitch from '@/components/common/LangSwitch.vue'
import { loadFile } from '@/utils/url/file-url'

/**
 * 账号页统一分栏布局（登录/注册/忘记密码/强制改密共用）：
 * 左侧为品牌展示区（配置背景图或默认渐变 + 装饰 + 标语），右侧为白底表单面板。
 * 各页面只需通过默认 slot 提供自己的表单内容，左侧视觉与整体氛围全量复用。
 */
const props = defineProps<{
  /** 右侧面板主标题 */
  title: string
  /** 左侧品牌标语（可选，缺省时左区不显示文案条） */
  brandSlogan?: string
  /** 左侧背景图（可选，缺省回退 CSS 渐变） */
  backgroundImage?: string | null
}>()

/** 左区背景图（配置优先，未配置回退 CSS 渐变） */
const brandBg = computed(() => loadFile(props.backgroundImage || ''))
</script>

<template>
  <div class="login-page">
    <!-- 左图右表单：桌面端左右分栏，窄屏上下堆叠 -->
    <div class="login-split">
      <!-- 左：品牌图区 -->
      <section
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
          <div class="brand-head">
            <div class="brand-logo">
              <img :src="brandLogo" alt="logo" class="brand-logo-img">
            </div>
          </div>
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

      <!-- 右：表单面板 -->
      <main class="login-panel">
        <div class="lang-switch-container">
          <LangSwitch color-class="login-lang-switch" />
        </div>

        <div class="login-card">
          <div class="title-block">
            <div class="title">
              {{ title }}
            </div>
          </div>

          <!-- 页面自定义的表单内容 -->
          <slot />
        </div>
      </main>
    </div>

    <!-- 页面底部备案信息（共享组件：公安部 logo + ICP 文字；锚定底部铺底） -->
    <div class="account-footer">
      <Footer />
    </div>
  </div>
</template>

<style lang="scss" scoped>
@use '@/assets/scss/utils/variables' as *;

.login-page {
  // 全屏铺满：账号页独占根容器（原复用 _account.scss 的 .account-body 基座，已并入本组件）
  position: relative; // 供 .account-footer 绝对定位锚定
  min-height: 100dvh;
  width: 100%;
  padding: 0;
  margin: 0;
  background: #fff;
  text-align: left;

  // 左图右表单分栏（无中间卡片框）
  align-items: stretch;
  justify-content: flex-start;
  // 内容超高时兜底可滚动（避免短视口下表单/文案被硬裁剪）
  overflow-y: auto;

  // ============ 全屏左右分栏（无中间卡片框） ============
  .login-split {
    position: relative;
    z-index: 1;
    display: flex;
    width: 100%;
    min-height: 100dvh;
    margin: 0;
    background: #fff;
  }

  // ---- 左：品牌图区 ----
  .login-brand {
    position: relative;
    flex: 1 1 auto;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    background:
      radial-gradient(circle at 78% 8%, rgba(255, 255, 255, 0.78) 0, rgba(255, 255, 255, 0.78) 34px, transparent 35px),
      radial-gradient(circle at 74% 8%, rgba(28, 28, 28, 0.05) 0, rgba(28, 28, 28, 0.05) 182px, transparent 183px),
      #f5f5f5;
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
      border: 1px solid rgba(28, 28, 28, 0.08);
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
      background: rgba(28, 28, 28, 0.08);
      border: 0;
    }

    .decor-square {
      background: rgba(28, 28, 28, 0.04);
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

    .brand-head {
      display: flex;
      align-items: center;
    }

    .brand-logo {
      display: flex;
      align-items: center;
      margin-bottom: 22px;
    }

    .brand-logo-img {
      height: 34px;
      object-fit: contain;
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
      border: 2px solid rgba(28, 28, 28, 0.1);
      border-radius: 22px 22px 28px 28px;
      background: rgba(255, 255, 255, 0.78);
      box-shadow: 0 24px 50px rgba(28, 28, 28, 0.06);
      transform: perspective(680px) rotateX(18deg) rotateY(-22deg);
    }

    .stage-window-frame {
      position: absolute;
      inset: 24px;
      border: 2px solid rgba(28, 28, 28, 0.09);
      border-radius: 14px;
    }

    .stage-window-bar {
      position: absolute;
      left: 28px;
      right: 28px;
      bottom: 28px;
      height: 14px;
      border-radius: 999px;
      background: rgba(28, 28, 28, 0.08);
    }

    .stage-window-block {
      position: absolute;
      left: 50%;
      top: 50%;
      width: 96px;
      height: 72px;
      border-radius: 18px;
      background: #1c1c1c;
      transform: translate(-50%, -50%);
      box-shadow: 0 16px 28px rgba(28, 28, 28, 0.12);
    }

    .stage-card {
      position: absolute;
      border: 1px solid rgba(28, 28, 28, 0.08);
      border-radius: 22px;
      background: rgba(255, 255, 255, 0.92);
      box-shadow: 0 18px 32px rgba(28, 28, 28, 0.06);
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
      border-bottom: 6px solid #1c1c1c;
      border-left: 6px solid #1c1c1c;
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
      background: #1c1c1c;
    }

    .brand-slogan {
      color: #1c1c1c;
      font-size: 34px;
      font-weight: 600;
      line-height: 1.35;
      letter-spacing: -0.02em;
    }
  }

  // ---- 右：表单面板 ----
  .login-panel {
    position: relative;
    flex: 0 0 clamp(570px, 50vw, 740px);
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 88px 52px 52px;
    background: #fff;
  }

  .lang-switch-container {
    position: absolute;
    top: 22px;
    right: 24px;
    z-index: 10;
    display: flex;
    align-items: center;
    min-height: 44px;
    padding: 0 14px;
    border: 1px solid rgba(28, 28, 28, 0.08);
    border-radius: 999px;
    background: rgba(255, 255, 255, 0.96);
    box-shadow: 0 8px 20px rgba(0, 0, 0, 0.04);
  }

  :deep(.login-lang-switch) {
    color: #1c1c1c;
    font-size: 14px;

    &:hover {
      color: var(--el-color-primary);
    }
  }

  .login-card {
    width: 100%;
    // 卡片随面板加宽：内容（表单/按钮）同步变宽
    max-width: 480px;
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
    position: absolute;
    left: 0;
    right: 0;
    bottom: 18px;
    display: flex;
    justify-content: center;
    padding: 0 16px;
    color: rgba(28, 28, 28, 0.5);
    pointer-events: none; // 备案信息不挡表单操作

    // 共享 Footer 组件：窄屏不挤压，链接弱化但不至不可见
    :deep(.beian-footer) {
      color: inherit;
    }
  }
}

// ============ 窄屏堆叠（<992px） ============
@media (max-width: 991px) {
  .login-page {
    align-items: stretch;
    overflow-y: auto;
    padding: 0;

    .login-split {
      flex-direction: column;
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

    .lang-switch-container {
      top: 12px;
      right: 16px;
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
    }

    .account-footer {
      position: static;
      margin-top: 16px;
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

  // 图形验证码（细边框让图片与浅底输入框区分开）
  .code {
    flex: none;
    width: 108px;
    height: 42px;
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

  // ---- 辅助链接（去注册/去登录等）：字号 14、颜色加深至 0.78，保证可躲性（对比度 ≥4.5:1）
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

@media (max-width: 640px) {
  .login-panel .login-card {
    .helper-links {
      flex-direction: column;
      align-items: flex-start;
    }
  }
}
</style>
