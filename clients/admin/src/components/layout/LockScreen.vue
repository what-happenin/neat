<script setup lang="ts">
import type { AxiosError } from 'axios'
import { useNow } from '@vueuse/core'
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import { useLayoutData } from '@/composables/useLayoutData'
import { extractErrorMessage } from '@/request/http'
import { useLockStore } from '@/stores/lock'
import { useUserStore } from '@/stores/user'

/**
 * 全屏锁屏态（上滑/点击解锁 → 输入登录密码解锁）。
 * ------------------------------------------------------------------
 * - 大时钟（时:分）+ 日期星期；底部「点击解锁」提示条，点击/上滑展开密码面板；
 * - 密码面板：输入登录密码 → POST /identity/account/verify-password 后端校验（只校验不改密），
 *   校验失败在面板内红字提示（全局 ElMessage 会被全屏遮罩挡住，故自行提取错误展示）；
 * - 密码框 autocomplete="new-password" 防浏览器自动填充已保存的登录密码（保护效果）；
 * - 锁屏是 BasicLayout 顶层覆盖层（非路由），锁定期间页面组件保持挂载，
 *   解锁后表单/滚动/弹窗状态原样恢复；
 * - 角落提供「退出登录」逃生通道（防误锁后无法恢复）。
 */
const { t, locale, te } = useI18n()
const lockStore = useLockStore()
const userStore = useUserStore()
const { datas } = useLayoutData()

const identityUserApi = createApi(IdentityUserApi)

// 实时时钟（复用 @vueuse useNow，组件卸载自动停止）
const now = useNow()

/** 时:分（大数字），如 19:05 */
const timeText = computed(() => {
  const d = now.value
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${pad(d.getHours())}:${pad(d.getMinutes())}`
})

/** 日期（YYYY/M/D）与星期：i18n 键存在时用语言包文案拼装，否则用 Intl 本地化格式兜底 */
const dateLine = computed(() => {
  const d = now.value
  const dateKey = 'account.lock.dateFormat'
  if (te(dateKey)) {
    const date = `${d.getFullYear()}/${d.getMonth() + 1}/${d.getDate()}`
    const weekday = new Intl.DateTimeFormat(locale.value === 'zh-CN' ? 'zh-CN' : 'en-US', { weekday: 'long' }).format(d)
    return t(dateKey, { date, weekday })
  }
  return new Intl.DateTimeFormat(locale.value === 'zh-CN' ? 'zh-CN' : 'en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    weekday: 'long',
  }).format(d)
})

/** 运行期 adminInfo 形状（接口未导出 realName，此处仅按运行期实际字段收窄，不改运行期值） */
interface LockAdminInfo {
  avatar?: string
  userName?: string
  realName?: string
}

/** 展示名：realName 优先，缺省回退 userName，再回退占位文案 */
const displayName = computed(() => {
  const info = datas.adminInfo as LockAdminInfo
  return info.realName || info.userName || t('account.profile.unnamed')
})

// ==================== 点击解锁 + 后端密码校验 ====================
const showUnlock = ref(false)
const password = ref('')
const passwordInput = ref<HTMLInputElement | null>(null)
const errorText = ref('')
const shaking = ref(false)
/** 校验请求进行中（防重复提交，按钮 loading） */
const verifying = ref(false)
/**
 * 密码框编辑锁：初始 readonly（浏览器不自动填充、不弹出已保存密码建议），
 * 首次聚焦时解除——解决「浏览器自动填充已保存登录密码」导致的锁屏无保护效果。
 */
const editable = ref(false)

/** 点击解锁提示条 → 展开密码面板（清空密码/错误并锁定 readonly 防自动填充） */
function swipeUnlock() {
  showUnlock.value = true
  password.value = ''
  errorText.value = ''
  // 不主动聚焦：保持 readonly 锁定（浏览器不填充不弹建议），用户首次点击输入框才解锁可编辑
  editable.value = false
}

/** 校验失败通用处理：面板内红字提示 + 抖动 + 重新聚焦 */
function failWith(message: string) {
  errorText.value = message
  shaking.value = true
  setTimeout(() => { shaking.value = false }, 500)
  passwordInput.value?.focus()
}

/** 解锁：密码走后端校验（只校验不改密），成功才退出锁屏 */
async function confirmUnlock() {
  const pwd = password.value
  if (!pwd.trim()) {
    failWith(t('account.lock.passwordRequired'))
    return
  }
  if (verifying.value)
    return
  verifying.value = true
  try {
    await identityUserApi.apiAdminIdentityAccountVerifyPasswordPost({ password: pwd })
    unlock()
  }
  catch (err) {
    const e = err as AxiosError
    // 全局 ElMessage 提示可能被全屏遮罩遮挡，面板内自行提取后端错误文案展示
    failWith(extractErrorMessage(e.response?.data, e.response?.status, t('account.lock.verifyError')))
  }
  finally {
    verifying.value = false
  }
}

/** 真正解锁（成功后清理密码，避免再次锁屏时残留） */
function unlock() {
  password.value = ''
  errorText.value = ''
  editable.value = false
  lockStore.unlock()
}

/** 锁屏内退出登录逃生通道（先恢复滚动再退出） */
function handleLogout() {
  unlock()
  restoreScroll()
  userStore.logout()
}

// 锁屏期间保持下层页面不可交互：锁定 body 滚动
const bodyOverflow = ref('')
function lockScroll() {
  bodyOverflow.value = document.body.style.overflow
  document.body.style.overflow = 'hidden'
}
function restoreScroll() {
  document.body.style.overflow = bodyOverflow.value
}

function handleKeydown(e: KeyboardEvent) {
  // 已展开密码面板：Enter 提交 / Esc 收起
  if (e.key === 'Escape' && showUnlock.value) {
    showUnlock.value = false
    password.value = ''
    errorText.value = ''
    return
  }
  if (e.key === 'Enter' && showUnlock.value) {
    confirmUnlock()
    return
  }
  // 未展开时按任意键也可唤起解锁面板
  if (!showUnlock.value && e.key.length === 1)
    swipeUnlock()
}

onMounted(() => {
  lockScroll()
  window.addEventListener('keydown', handleKeydown)
})
onBeforeUnmount(() => {
  restoreScroll()
  window.removeEventListener('keydown', handleKeydown)
})
</script>

<template>
  <transition name="lock-fade">
    <div v-if="lockStore.locked" class="lock-screen" role="dialog" aria-label="Locked">
      <div class="lock-screen__bg" />
      <div class="lock-screen__glow lock-screen__glow--a" />
      <div class="lock-screen__glow lock-screen__glow--b" />
      <div class="lock-screen__glow lock-screen__glow--c" />

      <div class="lock-screen__inner">
        <div class="lock-screen__time">
          {{ timeText }}
        </div>
        <div class="lock-screen__date">
          {{ dateLine }}
        </div>

        <!-- 解锁区：固定高度容器（swipe/panel 内部切换，不影响时间日期，无抖动） -->
        <div class="lock-screen__unlock">
          <transition name="lock-panel">
            <div v-if="!showUnlock" class="lock-screen__swipe" @click="swipeUnlock">
              <div class="lock-screen__swipe-icon">
                <el-icon :size="20">
                  <Pointer />
                </el-icon>
              </div>
              <span>{{ $t('account.lock.unlockHint') }}</span>
            </div>

            <div v-else class="lock-screen__panel" :class="{ 'is-shaking': shaking }">
              <div class="lock-screen__user">
                <el-avatar :size="44" :src="datas.adminInfo.avatar ? $api.loadFile(datas.adminInfo.avatar) : undefined">
                  <el-icon :size="20">
                    <UserFilled />
                  </el-icon>
                </el-avatar>
                <div class="lock-screen__user-name">
                  {{ displayName }}
                </div>
              </div>
              <div class="lock-screen__pass">
                <el-input
                  ref="passwordInput"
                  v-model="password"
                  type="password"
                  size="large"
                  :placeholder="$t('account.lock.passwordPlaceholder')"
                  :readonly="!editable || verifying"
                  autocomplete="new-password"
                  name="lock-password"
                  show-password
                  clearable
                  @focus="editable = true"
                  @keyup.enter="confirmUnlock"
                />
              </div>
              <div v-if="errorText" class="lock-screen__error">
                {{ errorText }}
              </div>
              <div class="lock-screen__actions">
                <el-button size="large" class="lock-screen__back-btn" @click="showUnlock = false">
                  <el-icon><Top /></el-icon>
                  {{ $t('account.lock.backHint') }}
                </el-button>
                <el-button type="primary" size="large" class="lock-screen__unlock-btn" :loading="verifying" @click="confirmUnlock">
                  {{ $t('account.lock.unlockBtn') }}
                </el-button>
              </div>
            </div>
          </transition>
        </div>
      </div>

      <!-- 底部居中：退出登录逃生通道 -->
      <div class="lock-screen__logout" @click="handleLogout">
        {{ $t('account.lock.logout') }}
      </div>
    </div>
  </transition>
</template>

<style scoped lang="scss">
.lock-screen {
  position: fixed;
  inset: 0;
  z-index: 4000; // 高于所有 Element Plus 弹出层
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  color: #fff;
  user-select: none;

  // ---------- 背景层：黑色渐变 + 主题色光晕（不依赖外部图片） ----------
  &__bg {
    position: absolute;
    inset: 0;
    background:
      radial-gradient(1100px 760px at 18% -12%, rgba(255, 255, 255, 0.06), transparent 60%),
      radial-gradient(900px 640px at 86% 112%, rgba(255, 255, 255, 0.04), transparent 58%),
      linear-gradient(165deg, #0a0a0c 0%, #111114 48%, #050507 100%);
  }

  &__glow {
    position: absolute;
    border-radius: 50%;
    filter: blur(90px);
    opacity: 0.35;
    pointer-events: none;
    animation: lock-float 14s ease-in-out infinite alternate;

    &--a {
      width: 420px;
      height: 420px;
      left: -100px;
      top: -80px;
      background: radial-gradient(circle, color-mix(in srgb, var(--el-color-primary) 45%, transparent), transparent 70%);
    }

    &--b {
      width: 360px;
      height: 360px;
      right: -60px;
      bottom: 10%;
      background: radial-gradient(circle, color-mix(in srgb, var(--el-color-primary) 32%, transparent), transparent 70%);
      animation-delay: -5s;
    }

    &--c {
      width: 260px;
      height: 260px;
      left: 40%;
      bottom: -120px;
      background: radial-gradient(circle, color-mix(in srgb, var(--el-color-primary) 30%, transparent), transparent 70%);
      animation-delay: -9s;
    }
  }

  @keyframes lock-float {
    from { transform: translate3d(0, 0, 0) scale(1); }
    to { transform: translate3d(30px, -20px, 0) scale(1.12); }
  }

  &__inner {
    position: relative;
    z-index: 2;
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
  }

  // ---------- 时间/日期：层级分明的大字 ----------
  &__time {
    font-size: 132px;
    font-weight: 200;
    line-height: 1.05;
    letter-spacing: 4px;
    font-variant-numeric: tabular-nums;
    text-shadow: 0 8px 40px rgba(0, 0, 0, 0.6);
  }

  &__date {
    margin-top: 14px;
    font-size: 22px;
    font-weight: 300;
    letter-spacing: 1.5px;
    color: rgba(255, 255, 255, 0.68);
    text-shadow: 0 2px 16px rgba(0, 0, 0, 0.45);
  }

  // ---------- 解锁区：固定高度，swipe/panel 切换不引起时间日期位移 ----------
  &__unlock {
    position: relative;
    width: 100%;
    height: 300px;
    margin-top: 56px;
  }

  // ---------- 点击解锁提示条 ----------
  &__swipe {
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    margin: 0 auto;
    width: fit-content;
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 12px 28px;
    border-radius: 999px;
    border: 1px solid rgba(255, 255, 255, 0.22);
    background: rgba(255, 255, 255, 0.05);
    backdrop-filter: blur(8px);
    font-size: 16px;
    letter-spacing: 1px;
    color: rgba(255, 255, 255, 0.88);
    cursor: pointer;
    transition: background-color .25s ease, border-color .25s ease;

    &:hover {
      background: rgba(255, 255, 255, 0.1);
      border-color: rgba(255, 255, 255, 0.36);
    }

    &-icon {
      display: flex;
      align-items: center;
      color: var(--el-color-primary);
    }
  }

  // ---------- 解锁面板（伪玻璃拟态；用 margin 居中，shake 动画不再干扰定位） ----------
  &__panel {
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    margin: 0 auto;
    display: flex;
    flex-direction: column;
    width: 380px;
    max-width: calc(100vw - 48px);
    padding: 26px 28px 20px;
    border-radius: 20px;
    border: 1px solid rgba(255, 255, 255, 0.14);
    background: rgba(255, 255, 255, 0.06);
    backdrop-filter: blur(16px);
    box-shadow: 0 24px 60px rgba(0, 0, 0, 0.5);

    &.is-shaking {
      animation: lock-shake .45s ease;
    }
  }

  @keyframes lock-shake {
    0%, 100% { transform: translateX(0); }
    20% { transform: translateX(-8px); }
    40% { transform: translateX(8px); }
    60% { transform: translateX(-5px); }
    80% { transform: translateX(5px); }
  }

  &__user {
    display: flex;
    flex-direction: column;
    align-items: center;
    margin-bottom: 18px;

    &-name {
      margin-top: 10px;
      font-size: 15px;
      font-weight: 500;
      color: rgba(255, 255, 255, 0.95);
    }
  }

  &__pass {
    width: 100%;
  }

  &__error {
    width: 100%;
    margin-top: 10px;
    text-align: left;
    font-size: 13px;
    color: #fda4af;
  }

  // 底部按钮行：返回（次要）+ 解锁（主）
  &__actions {
    display: flex;
    gap: 12px;
    width: 100%;
    margin-top: 18px;
  }

  &__unlock-btn {
    flex: 1;
  }

  &__back-btn {
    flex: 1;
  }

  // ---------- 逃生通道（底部居中，弱化存在感） ----------
  &__logout {
    position: absolute;
    left: 50%;
    bottom: 36px;
    transform: translateX(-50%);
    display: inline-flex;
    align-items: center;
    gap: 6px;
    font-size: 13px;
    letter-spacing: 0.5px;
    color: rgba(255, 255, 255, 0.4);
    cursor: pointer;
    padding: 8px 14px;
    border-radius: 8px;
    transition: color .2s ease, background-color .2s ease;

    &:hover {
      color: rgba(255, 255, 255, 0.9);
      background: rgba(255, 255, 255, 0.08);
    }
  }
}

// 面板上滑展开动画（swipe ↔ panel 切换只做透明度/缩放，不位移以免与居中 transform 冲突）
.lock-panel-enter-active {
  transition: opacity .28s ease, scale .28s ease;
}
.lock-panel-leave-active {
  transition: opacity .18s ease, scale .18s ease;
}
.lock-panel-enter-from,
.lock-panel-leave-to {
  opacity: 0;
  scale: 0.96;
}

.lock-fade-enter-active,
.lock-fade-leave-active {
  transition: opacity .25s ease;
}
.lock-fade-enter-from,
.lock-fade-leave-to {
  opacity: 0;
}
</style>
