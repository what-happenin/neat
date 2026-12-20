<script lang="ts" setup>
// 忘记密码 · 原型（T5 改版 / T10 极简流式重构）：两步流程 — ①验证身份（账号+验证码）→ ②设置新密码
// 验证码模拟发送，重置成功不落库；数据写死见 data.ts，不对接后端
import { LOGIN_PAGE } from '@/router/config'
import { mockSendCode } from './data'

definePage({
  style: {
    navigationBarTitleText: '忘记密码',
  },
})

const step = ref<1 | 2>(1)

// ---- 第一步：验证身份 ----
const account = ref('')
const code = ref('')
const countdown = ref(0)
let timer: ReturnType<typeof setInterval> | undefined

onUnload(() => {
  if (timer)
    clearInterval(timer)
})

function startCountdown() {
  countdown.value = 60
  timer = setInterval(() => {
    countdown.value -= 1
    if (countdown.value <= 0 && timer) {
      clearInterval(timer)
      timer = undefined
    }
  }, 1000)
}

function handleSendCode() {
  if (!account.value.trim()) {
    uni.showToast({ title: '请先输入账号', icon: 'none' })
    return
  }
  if (countdown.value > 0)
    return
  mockSendCode(account.value)
  uni.showToast({ title: '验证码已发送', icon: 'success' })
  startCountdown()
}

function handleVerify() {
  if (!account.value.trim()) {
    uni.showToast({ title: '请输入账号', icon: 'none' })
    return
  }
  if (!code.value.trim()) {
    uni.showToast({ title: '请输入验证码', icon: 'none' })
    return
  }
  // 校验通过 → 进入第二步
  step.value = 2
}

// ---- 第二步：设置新密码 ----
const password = ref('')
const confirmPassword = ref('')
const loading = ref(false)

function handleReset() {
  if (!password.value.trim()) {
    uni.showToast({ title: '请输入新密码', icon: 'none' })
    return
  }
  if (password.value.length < 6) {
    uni.showToast({ title: '新密码长度至少 6 位', icon: 'none' })
    return
  }
  if (password.value !== confirmPassword.value) {
    uni.showToast({ title: '两次输入的新密码不一致', icon: 'none' })
    return
  }
  loading.value = true
  setTimeout(() => {
    loading.value = false
    uni.showToast({ title: '密码重置成功', icon: 'success' })
    setTimeout(() => {
      const pages = getCurrentPages()
      if (pages.length > 1)
        uni.navigateBack()
      else
        uni.reLaunch({ url: LOGIN_PAGE })
    }, 300)
  }, 400)
}
</script>

<template>
  <view class="forget-page">
    <!-- 品牌区 -->
    <view class="forget-header">
      <view class="forget-brand">
        简序 <text class="forget-brand-en">Neat</text>
      </view>
      <view class="forget-title">
        重置密码
      </view>
      <view class="forget-desc">
        {{ step === 1 ? '验证身份后设置新密码' : '验证通过，请设置新密码' }}
      </view>
      <!-- 步骤指示 -->
      <view class="forget-steps">
        <view class="forget-step" :class="{ 'is-active': step === 1 }">
          1 验证身份
        </view>
        <view class="forget-step-line" />
        <view class="forget-step" :class="{ 'is-active': step === 2 }">
          2 设置新密码
        </view>
      </view>
    </view>

    <!-- 表单区：直铺页面，无卡片框 -->
    <view class="forget-body">
      <!-- 第一步：验证身份 -->
      <template v-if="step === 1">
        <view class="forget-field">
          <view class="forget-field-icon i-carbon-user" />
          <wd-input
            v-model="account"
            placeholder="账号 / 手机号"
            clearable
          />
        </view>

        <view class="forget-code-row">
          <view class="forget-field forget-code-input">
            <view class="forget-field-icon i-carbon-password" />
            <wd-input
              v-model="code"
              placeholder="验证码"
              clearable
            />
          </view>
          <wd-button
            class="forget-code-btn"
            size="small"
            variant="plain"
            :disabled="countdown > 0"
            @click="handleSendCode"
          >
            {{ countdown > 0 ? `${countdown}s 后重发` : '获取验证码' }}
          </wd-button>
        </view>

        <wd-button
          round block
          type="primary"
          size="large"
          @click="handleVerify"
        >
          下一步
        </wd-button>
      </template>

      <!-- 第二步：设置新密码 -->
      <template v-else>
        <view class="forget-account-tip">
          账号：{{ account }}
        </view>

        <view class="forget-field">
          <view class="forget-field-icon i-carbon-locked" />
          <wd-input
            v-model="password"
            placeholder="新密码（至少 6 位）"
            show-password
            clearable
          />
        </view>

        <view class="forget-field">
          <view class="forget-field-icon i-carbon-locked" />
          <wd-input
            v-model="confirmPassword"
            placeholder="确认新密码"
            show-password
            clearable
          />
        </view>

        <wd-button
          round block
          type="primary"
          size="large"
          :loading="loading"
          @click="handleReset"
        >
          完成重置
        </wd-button>

        <view class="forget-back" @click="step = 1">
          ‹ 返回上一步
        </view>
      </template>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.forget-page {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  box-sizing: border-box;
  padding: 0 56rpx;
  /* auth 页独立白底（浅色 #fff / 深色 #1e1e1e），与输入浅灰填充块形成层次，贴近微信/美团登录页 */
  background-color: var(--t-bg-card, #fff);
}

/* 品牌区 */
.forget-header {
  padding: 112rpx 0 56rpx;

  .forget-brand {
    margin-bottom: 48rpx;
    font-size: 56rpx;
    font-weight: 700;
    color: var(--t-text-main, #1c1c1c);

    &-en {
      margin-left: 12rpx;
      font-size: 36rpx;
      font-weight: 500;
      letter-spacing: 4rpx;
      color: var(--t-text-sub, #666);
    }
  }

  .forget-title {
    font-size: 40rpx;
    font-weight: 700;
    color: var(--t-text-main, #1c1c1c);
  }

  .forget-desc {
    margin-top: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-aux, #999);
  }

  .forget-steps {
    margin-top: 32rpx;
    display: flex;
    align-items: center;

    .forget-step {
      display: flex;
      align-items: center;
      font-size: 24rpx;
      color: var(--t-text-aux, #999);

      &.is-active {
        font-weight: 600;
        color: var(--t-brand, #1c1c1c);
      }
    }

    .forget-step-line {
      flex: 1;
      height: 2rpx;
      margin: 0 20rpx;
      background-color: var(--t-border-strong, #dcdfe6);
    }
  }
}

/* 输入项：浅底填充块直铺 */
.forget-field {
  position: relative;
  margin-top: 28rpx;
  display: flex;
  align-items: center;
  border-radius: 24rpx;
  padding: 0 32rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  :deep(.wd-input) {
    --wot-input-bg: transparent;
    --wot-input-padding: 32rpx 0 32rpx 24rpx;
    flex: 1;
  }

  .forget-field-icon {
    flex-shrink: 0;
    font-size: 40rpx;
    color: var(--t-text-aux, #999);
  }
}

.forget-code-row {
  display: flex;
  align-items: center;
  gap: 20rpx;

  .forget-code-input {
    flex: 1;
  }

  .forget-code-btn {
    flex-shrink: 0;
    margin-top: 2rpx;
  }
}

.forget-account-tip {
  margin-top: 28rpx;
  padding: 20rpx 24rpx;
  border-radius: 12rpx;
  background-color: var(--t-bg-fill, #f7f8fa);
  font-size: 24rpx;
  color: var(--t-text-sub, #666);
}

.forget-back {
  margin-top: 32rpx;
  font-size: 26rpx;
  color: var(--t-brand, #1c1c1c);
  text-align: center;
}
</style>
