<script lang="ts" setup>
// 忘记密码 · 原型（验证码模拟发送，重置成功不落库，数据写死见 data.ts）
import { LOGIN_PAGE } from '@/router/config'
import {

  mockSendCode,
  validateForget,
} from './data'
import type { IForgetFormMock } from './data'

definePage({
  style: {
    navigationBarTitleText: '忘记密码',
  },
})

const form = ref<IForgetFormMock>({
  username: '',
  code: '',
  password: '',
  confirmPassword: '',
})
const loading = ref(false)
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
  if (!form.value.username?.trim()) {
    uni.showToast({ title: '请先输入账号', icon: 'none' })
    return
  }
  if (countdown.value > 0)
    return

  mockSendCode(form.value.username)
  uni.showToast({ title: '验证码已发送（原型演示）', icon: 'success' })
  startCountdown()
}

function handleReset() {
  const error = validateForget(form.value)
  if (error) {
    uni.showToast({ title: error, icon: 'none' })
    return
  }

  loading.value = true
  setTimeout(() => {
    loading.value = false
    uni.showToast({ title: '密码重置成功', icon: 'success' })
    setTimeout(() => {
      const pages = getCurrentPages()
      if (pages.length > 1) {
        uni.navigateBack()
      }
      else {
        uni.reLaunch({ url: LOGIN_PAGE })
      }
    }, 300)
  }, 400)
}
</script>

<template>
  <view class="forget-page bg-white">
    <view class="forget-header">
      <view class="forget-title">
        重置密码
      </view>
      <view class="forget-desc">
        通过账号验证后设置新密码
      </view>
    </view>

    <view class="forget-card">
      <view class="forget-field">
        <view class="forget-label">
          账号
        </view>
        <wd-input
          v-model="form.username"
          placeholder="请输入登录账号"
          clearable
        />
      </view>

      <view class="forget-field">
        <view class="forget-label">
          验证码
        </view>
        <view class="forget-code-row">
          <wd-input
            v-model="form.code"
            class="forget-code-input"
            placeholder="请输入验证码"
            clearable
          />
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
      </view>

      <view class="forget-field">
        <view class="forget-label">
          新密码
        </view>
        <wd-input
          v-model="form.password"
          placeholder="请输入新密码"
          show-password
          clearable
        />
      </view>

      <view class="forget-field">
        <view class="forget-label">
          确认新密码
        </view>
        <wd-input
          v-model="form.confirmPassword"
          placeholder="请再次输入新密码"
          show-password
          clearable
        />
      </view>

      <wd-button
        class="forget-btn"

        round block
        type="primary"
        size="large"
        :loading="loading"
        @click="handleReset"
      >
        重置密码
      </wd-button>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.forget-page {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.forget-header {
  padding: 96rpx 64rpx 64rpx;

  .forget-title {
    font-size: 48rpx;
    font-weight: 600;
    color: #1c1c1c;
  }

  .forget-desc {
    margin-top: 16rpx;
    font-size: 26rpx;
    color: #999;
  }
}

.forget-card {
  margin: 0 48rpx;
  border-radius: 32rpx;
  padding: 48rpx 40rpx 40rpx;
  background-color: #fff;
  box-shadow: 0 16rpx 48rpx rgb(0 0 0 / 6%);
}

.forget-field {
  margin-top: 32rpx;

  &:first-child {
    margin-top: 0;
  }

  .forget-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: #666;
  }

  .forget-code-row {
    display: flex;
    align-items: center;
    gap: 16rpx;

    .forget-code-input {
      flex: 1;
    }

    .forget-code-btn {
      flex-shrink: 0;
    }
  }
}

.forget-btn {
  margin-top: 48rpx;
}
</style>
