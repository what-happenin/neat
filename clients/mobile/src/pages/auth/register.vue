<script lang="ts" setup>
// 注册页 · 原型（模拟注册：表单可填不落库，数据写死见 data.ts）
import { LOGIN_PAGE } from '@/router/config'
import {

  validateRegister,
} from './data'
import type { IRegisterFormMock } from './data'

definePage({
  style: {
    navigationBarTitleText: '注册',
  },
})

const form = ref<IRegisterFormMock>({
  username: '',
  nickname: '',
  password: '',
  confirmPassword: '',
})
const loading = ref(false)

function goLogin() {
  uni.navigateBack()
}

function handleRegister() {
  const error = validateRegister(form.value)
  if (error) {
    uni.showToast({ title: error, icon: 'none' })
    return
  }

  loading.value = true
  setTimeout(() => {
    loading.value = false
    uni.showToast({ title: '注册成功', icon: 'success' })
    // 注册成功后返回登录页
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
  <view class="register-page">
    <view class="register-header">
      <view class="register-title">
        创建账号
      </view>
      <view class="register-desc">
        注册成为简序用户
      </view>
    </view>

    <view class="register-card">
      <view class="register-field">
        <view class="register-label">
          账号
        </view>
        <wd-input
          v-model="form.username"
          placeholder="请输入登录账号"
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-label">
          昵称
        </view>
        <wd-input
          v-model="form.nickname"
          placeholder="请输入昵称"
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-label">
          密码
        </view>
        <wd-input
          v-model="form.password"
          placeholder="请输入密码"
          show-password
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-label">
          确认密码
        </view>
        <wd-input
          v-model="form.confirmPassword"
          placeholder="请再次输入密码"
          show-password
          clearable
        />
      </view>

      <wd-button
        class="register-btn"

        round block
        type="primary"
        size="large"
        :loading="loading"
        @click="handleRegister"
      >
        注 册
      </wd-button>
    </view>

    <view class="register-footer">
      已有账号？
      <text class="register-footer-link" @click="goLogin">去登录</text>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.register-page {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  background-color: var(--t-bg-card, #fff);
}

.register-header {
  padding: 96rpx 64rpx 64rpx;

  .register-title {
    font-size: 48rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }

  .register-desc {
    margin-top: 16rpx;
    font-size: 26rpx;
    color: var(--t-text-aux, #999);
  }
}

.register-card {
  margin: 0 48rpx;
  border-radius: 32rpx;
  padding: 48rpx 40rpx 40rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-float, 0 16rpx 48rpx rgb(0 0 0 / 6%));
}

.register-field {
  margin-top: 32rpx;

  &:first-child {
    margin-top: 0;
  }

  .register-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
  }
}

.register-btn {
  margin-top: 48rpx;
}

.register-footer {
  margin-top: auto;
  padding: 40rpx 0 calc(40rpx + env(safe-area-inset-bottom));
  font-size: 26rpx;
  color: var(--t-text-aux, #999);
  text-align: center;

  .register-footer-link {
    color: var(--t-brand, #1c1c1c);
    font-weight: 500;
  }
}
</style>
