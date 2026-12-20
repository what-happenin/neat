<script lang="ts" setup>
// 注册页 · 原型（模拟注册：表单可填不落库，数据写死见 data.ts；T10 极简流式重构）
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
    <!-- 品牌区 -->
    <view class="register-header">
      <view class="register-brand">
        简序 <text class="register-brand-en">Neat</text>
      </view>
      <view class="register-title">
        创建账号
      </view>
      <view class="register-desc">
        注册成为简序用户
      </view>
    </view>

    <!-- 表单区：直铺页面，无卡片框 -->
    <view class="register-body">
      <view class="register-field">
        <view class="register-field-icon i-carbon-user" />
        <wd-input
          v-model="form.username"
          placeholder="账号"
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-field-icon i-carbon-user-avatar" />
        <wd-input
          v-model="form.nickname"
          placeholder="昵称"
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-field-icon i-carbon-locked" />
        <wd-input
          v-model="form.password"
          placeholder="密码（至少 6 位）"
          show-password
          clearable
        />
      </view>

      <view class="register-field">
        <view class="register-field-icon i-carbon-locked" />
        <wd-input
          v-model="form.confirmPassword"
          placeholder="确认密码"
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
        创建账号
      </wd-button>

      <view class="register-rule">
        注册即代表您同意《用户协议》和《隐私政策》
      </view>
    </view>

    <!-- 底部：登录入口吸底 -->
    <view class="register-footer">
      已有账号？<text class="register-footer-link" @click="goLogin">去登录</text>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.register-page {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  box-sizing: border-box;
  padding: 0 56rpx;
  /* auth 页独立白底（浅色 #fff / 深色 #1e1e1e），与输入浅灰填充块形成层次，贴近微信/美团登录页 */
  background-color: var(--t-bg-card, #fff);
}

/* 品牌区 */
.register-header {
  padding: 112rpx 0 64rpx;

  .register-brand {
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

  .register-title {
    font-size: 40rpx;
    font-weight: 700;
    color: var(--t-text-main, #1c1c1c);
  }

  .register-desc {
    margin-top: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-aux, #999);
  }
}

/* 输入项：浅底填充块直铺 */
.register-field {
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

  .register-field-icon {
    flex-shrink: 0;
    font-size: 40rpx;
    color: var(--t-text-aux, #999);
  }
}

.register-btn {
  margin-top: 56rpx;
}

.register-rule {
  margin-top: 28rpx;
  font-size: 22rpx;
  color: var(--t-text-light, #bbb);
  text-align: center;
}

/* 底部：返回登录，吸底 */
.register-footer {
  margin-top: auto;
  padding: 40rpx 0 calc(32rpx + env(safe-area-inset-bottom));
  font-size: 26rpx;
  color: var(--t-text-aux, #999);
  text-align: center;

  .register-footer-link {
    color: var(--t-brand, #1c1c1c);
    font-weight: 600;
  }
}
</style>
