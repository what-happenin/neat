<script setup lang="ts">
import { useNow } from '@vueuse/core'
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useLockStore } from '@/stores/lock'
import { useUserStore } from '@/stores/user'

/**
 * 全屏锁屏态（无密码轻锁，前端拦屏不调后端）。
 * ------------------------------------------------------------------
 * - 大时钟（时:分，每秒刷新）+ 日期星期，点击任意位置或按任意键解锁；
 * - 锁屏是 BasicLayout 顶层覆盖层（非路由），锁定期间页面组件保持挂载，
 *   解锁后表单/滚动/弹窗状态原样恢复；
 * - 角落提供「退出登录」逃生通道（防误锁后无法恢复）。
 */
const { t, locale, te } = useI18n()
const lockStore = useLockStore()
const userStore = useUserStore()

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

/** 锁屏期间保持下层页面不可交互：锁定 body 滚动 */
const bodyOverflow = ref('')
function lockScroll() {
  bodyOverflow.value = document.body.style.overflow
  document.body.style.overflow = 'hidden'
}
function restoreScroll() {
  document.body.style.overflow = bodyOverflow.value
}

/** 解锁：点击或任意键 */
function unlock() {
  lockStore.unlock()
}

/** 锁屏内退出登录逃生通道（先恢复滚动再退出） */
function handleLogout() {
  unlock()
  restoreScroll()
  userStore.logout()
}

// 挂载时锁住滚动；卸载恢复
onMounted(() => {
  lockScroll()
  window.addEventListener('keydown', handleKeydown)
})
onBeforeUnmount(() => {
  restoreScroll()
  window.removeEventListener('keydown', handleKeydown)
})

function handleKeydown() {
  unlock()
}
</script>

<template>
  <transition name="lock-fade">
    <div v-if="lockStore.locked" class="lock-screen" role="dialog" aria-label="Locked" @click="unlock">
      <div class="lock-screen__inner">
        <div class="lock-screen__time">
          {{ timeText }}
        </div>
        <div class="lock-screen__date">
          {{ dateLine }}
        </div>
        <div class="lock-screen__hint">
          <el-icon class="lock-screen__hint-icon">
            <Lock />
          </el-icon>
          <span>{{ $t('account.lock.unlockHint') }}</span>
        </div>
        <div class="lock-screen__logout" @click.stop="handleLogout">
          {{ $t('account.lock.logout') }}
        </div>
      </div>
    </div>
  </transition>
</template>

<style scoped lang="scss">
.lock-screen {
  position: fixed;
  inset: 0;
  z-index: 4000; // 高于所有 Element Plus 弹出层（popper ~2000 / dialog ~3000）
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(160deg, #101728 0%, #1b2440 55%, #141c33 100%);
  color: #fff;
  cursor: pointer;
  user-select: none;

  &__inner {
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
  }

  &__time {
    font-size: 96px;
    font-weight: 200;
    line-height: 1.1;
    letter-spacing: 2px;
    font-variant-numeric: tabular-nums;
  }

  &__date {
    margin-top: 12px;
    font-size: 20px;
    font-weight: 300;
    color: rgba(255, 255, 255, 0.75);
  }

  &__hint {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 48px;
    padding: 8px 20px;
    border-radius: 999px;
    border: 1px solid rgba(255, 255, 255, 0.25);
    font-size: 14px;
    color: rgba(255, 255, 255, 0.85);
    transition: background-color .2s ease, border-color .2s ease;
  }

  &__hint-icon {
    font-size: 16px;
  }

  &__logout {
    position: absolute;
    right: 24px;
    bottom: 20px;
    font-size: 13px;
    color: rgba(255, 255, 255, 0.55);
    cursor: pointer;
    padding: 6px 10px;
    border-radius: 6px;

    &:hover {
      color: #fff;
      background: rgba(255, 255, 255, 0.12);
    }
  }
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
