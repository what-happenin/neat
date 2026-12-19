<script lang="ts" setup>
// 登录页 · 原型（T4 改版 / T10 极简流式重构）：默认手机号验证码登录；账号密码为折叠次入口；第三方登录品牌图标
// 数据写死见 data.ts，不对接后端
import { HOME_PAGE } from '@/constants'
import { FORGET_PAGE, REGISTER_PAGE } from '@/router/config'
import { useTokenStore } from '@/store/token'
import { useUserStore } from '@/store/user'
import {
  demoAccounts,
  mockLogin,
  mockSendCode,
  mockSmsLogin,
  mockSmsUserInfo,
  mockUserInfo,
  REMEMBER_KEY,
  validateLogin,
  validateSmsLogin,
} from './data'
import type { ILoginFormMock } from './data'

definePage({
  style: {
    navigationBarTitleText: '登录',
  },
})

const tokenStore = useTokenStore()
const userStore = useUserStore()

// ---- 双模式：手机验证码（默认）/ 账号密码（折叠） ----
const loginMode = ref<'sms' | 'password'>('sms')

// 短信登录表单
const smsForm = ref({
  phone: '',
  code: '',
})
const smsCodeCountdown = ref(0)
let smsTimer: ReturnType<typeof setInterval> | undefined

function sendSmsCode() {
  if (!/^1\d{10}$/.test(smsForm.value.phone.trim())) {
    uni.showToast({ title: '请输入正确的手机号', icon: 'none' })
    return
  }
  mockSendCode(smsForm.value.phone)
  uni.showToast({ title: '验证码已发送', icon: 'success' })
  smsCodeCountdown.value = 60
  if (smsTimer)
    clearInterval(smsTimer)
  smsTimer = setInterval(() => {
    smsCodeCountdown.value -= 1
    if (smsCodeCountdown.value <= 0 && smsTimer) {
      clearInterval(smsTimer)
      smsTimer = undefined
    }
  }, 1000)
}

onUnmounted(() => {
  if (smsTimer)
    clearInterval(smsTimer)
})

// 账号密码表单
const form = ref<ILoginFormMock>({
  username: '',
  password: '',
})
const remember = ref(false)
const loading = ref(false)

onLoad(() => {
  const saved = uni.getStorageSync(REMEMBER_KEY)
  if (saved) {
    form.value.username = saved as string
    remember.value = true
  }
})

// ---- 登录提交通用逻辑 ----
function afterLogin() {
  uni.showToast({ title: '登录成功', icon: 'success' })
  setTimeout(() => {
    if (getCurrentPages().length > 1)
      uni.navigateBack()
    else
      uni.reLaunch({ url: HOME_PAGE })
  }, 300)
}

async function handleSmsLogin() {
  if (tokenStore.hasLogin) {
    uni.navigateBack()
    return
  }
  const error = validateSmsLogin(smsForm.value)
  if (error) {
    uni.showToast({ title: error, icon: 'none' })
    return
  }
  loading.value = true
  try {
    tokenStore.setTokenInfo(mockSmsLogin(smsForm.value))
    userStore.setUserInfo(mockSmsUserInfo(smsForm.value))
    afterLogin()
  }
  finally {
    loading.value = false
  }
}

async function handlePwdLogin() {
  if (tokenStore.hasLogin) {
    uni.navigateBack()
    return
  }
  const error = validateLogin(form.value)
  if (error) {
    uni.showToast({ title: error, icon: 'none' })
    return
  }
  loading.value = true
  try {
    tokenStore.setTokenInfo(mockLogin(form.value))
    userStore.setUserInfo(mockUserInfo(form.value))
    if (remember.value)
      uni.setStorageSync(REMEMBER_KEY, form.value.username)
    else
      uni.removeStorageSync(REMEMBER_KEY)
    afterLogin()
  }
  finally {
    loading.value = false
  }
}

function goForget() {
  uni.navigateTo({ url: FORGET_PAGE })
}

function goRegister() {
  uni.navigateTo({ url: REGISTER_PAGE })
}

// 第三方登录（占位，品牌图标正确展示）
function thirdLogin(name: string) {
  uni.showToast({ title: `${name}登录开发中`, icon: 'none' })
}
</script>

<template>
  <view class="login-page">
    <!-- 品牌区：大标题 + slogan，极简流式，贴近微信/美团授权页 -->
    <view class="login-header">
      <view class="login-brand">
        简序 <text class="login-brand-en">Neat</text>
      </view>
      <view class="login-slogan">
        高效 · 有序 · 简而不凡
      </view>
    </view>

    <!-- 表单区：直铺页面，无卡片框 -->
    <view class="login-body">
      <view class="login-title">
        欢迎回来
      </view>
      <view class="login-subtitle">
        登录后继续您的有序工作流
      </view>

      <!-- 模式切换（分段胶囊） -->
      <view class="login-mode">
        <view
          class="login-mode-item"
          :class="{ 'is-active': loginMode === 'sms' }"
          @click="loginMode = 'sms'"
        >
          手机验证码
        </view>
        <view
          class="login-mode-item"
          :class="{ 'is-active': loginMode === 'password' }"
          @click="loginMode = 'password'"
        >
          账号密码
        </view>
      </view>

      <!-- 短信登录 -->
      <template v-if="loginMode === 'sms'">
        <view class="login-field">
          <view class="login-field-icon i-carbon-mobile" />
          <wd-input
            v-model="smsForm.phone"
            type="number"
            maxlength="11"
            placeholder="请输入手机号"
            clearable
          />
        </view>

        <view class="login-code-row">
          <view class="login-field login-code-input">
            <view class="login-field-icon i-carbon-password" />
            <wd-input
              v-model="smsForm.code"
              type="number"
              maxlength="6"
              placeholder="验证码"
              clearable
            />
          </view>
          <view
            class="login-sms-btn"
            :class="{ 'is-disabled': smsCodeCountdown > 0 }"
            @click="sendSmsCode"
          >
            {{ smsCodeCountdown > 0 ? `${smsCodeCountdown}s` : '获取验证码' }}
          </view>
        </view>

        <wd-button
          class="login-btn"
          round block
          type="primary"
          size="large"
          :loading="loading"
          @click="handleSmsLogin"
        >
          登 录
        </wd-button>
      </template>

      <!-- 账号密码登录（折叠次入口） -->
      <template v-else>
        <view class="login-field">
          <view class="login-field-icon i-carbon-user" />
          <wd-input
            v-model="form.username"
            placeholder="账号"
            clearable
          />
        </view>

        <view class="login-field">
          <view class="login-field-icon i-carbon-locked" />
          <wd-input
            v-model="form.password"
            placeholder="密码"
            show-password
            clearable
          />
        </view>

        <view class="login-options">
          <wd-checkbox
            v-model="remember"
            checked-color="var(--t-brand, #1c1c1c)"
          >
            记住密码
          </wd-checkbox>
          <view class="login-forget" @click="goForget">
            忘记密码？
          </view>
        </view>

        <wd-button
          class="login-btn"
          round block
          type="primary"
          size="large"
          :loading="loading"
          @click="handlePwdLogin"
        >
          登 录
        </wd-button>
      </template>

      <view class="login-register">
        没有账号？<text class="login-register-link" @click="goRegister">立即注册</text>
      </view>
    </view>

    <!-- 底部：第三方登录 + 协议 -->
    <view class="login-footer">
      <view class="login-divider">
        <text>其他登录方式</text>
      </view>
      <view class="login-third-icons">
        <view class="login-third-item is-wechat" @click="thirdLogin('微信')">
          <view class="i-simple-icons-wechat" />
        </view>
        <view class="login-third-item is-qq" @click="thirdLogin('QQ')">
          <view class="i-simple-icons-qq" />
        </view>
        <view class="login-third-item is-apple" @click="thirdLogin('Apple')">
          <view class="i-simple-icons-apple" />
        </view>
      </view>
      <view class="login-agreement">
        登录即代表您同意《用户协议》和《隐私政策》
      </view>
      <view class="login-demo">
        演示账号：{{ demoAccounts[0].username }} / {{ demoAccounts[0].password }}
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.login-page {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  box-sizing: border-box;
  padding: 0 56rpx;
  /* auth 页独立白底（浅色 #fff / 深色 #1e1e1e），与输入浅灰填充块形成层次，贴近微信/美团登录页 */
  background-color: var(--t-bg-card, #fff);
}

/* 品牌区：白底留白，大标题直接放页面上 */
.login-header {
  padding: 112rpx 0 72rpx;

  .login-brand {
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

  .login-slogan {
    margin-top: 16rpx;
    font-size: 26rpx;
    letter-spacing: 2rpx;
    color: var(--t-text-aux, #999);
  }
}

/* 表单区：内容直铺，无卡片框 */
.login-body {
  flex: none;

  .login-title {
    font-size: 44rpx;
    font-weight: 700;
    color: var(--t-text-main, #1c1c1c);
  }

  .login-subtitle {
    margin-top: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-aux, #999);
  }
}

/* 模式切换：分段胶囊 */
.login-mode {
  margin-top: 40rpx;
  display: flex;
  padding: 8rpx;
  border-radius: 999rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .login-mode-item {
    flex: 1;
    padding: 18rpx 0;
    border-radius: 999rpx;
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
    text-align: center;
    transition: all 0.2s;

    &.is-active {
      font-weight: 600;
      color: var(--t-bg-card, #fff);
      background-color: var(--t-brand, #1c1c1c);
    }
  }
}

/* 输入项：浅底填充块直铺页面 */
.login-field {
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

  .login-field-icon {
    flex-shrink: 0;
    font-size: 40rpx;
    color: var(--t-text-aux, #999);
  }
}

/* 验证码行 */
.login-code-row {
  display: flex;
  align-items: center;
  gap: 20rpx;

  .login-code-input {
    flex: 1;
    margin-top: 28rpx;
  }

  .login-sms-btn {
    align-self: stretch;
    margin-top: 28rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 0 28rpx;
    border: 2rpx solid var(--t-border-strong, #dcdfe6);
    border-radius: 24rpx;
    font-size: 24rpx;
    color: var(--t-brand, #1c1c1c);
    white-space: nowrap;

    &.is-disabled {
      border-color: var(--t-border, #f2f3f5);
      color: var(--t-text-aux, #999);
    }
  }
}

.login-options {
  margin-top: 24rpx;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.login-forget {
  font-size: 26rpx;
  color: var(--t-brand, #1c1c1c);
}

.login-btn {
  margin-top: 48rpx;
}

.login-register {
  margin-top: 36rpx;
  font-size: 26rpx;
  color: var(--t-text-aux, #999);
  text-align: center;

  .login-register-link {
    color: var(--t-brand, #1c1c1c);
    font-weight: 600;
  }
}

/* 底部：第三方登录 + 协议，吸底 */
.login-footer {
  margin-top: auto;
  padding: 48rpx 0 calc(32rpx + env(safe-area-inset-bottom));

  .login-divider {
    display: flex;
    align-items: center;
    font-size: 24rpx;
    color: var(--t-text-light, #ccc);

    &::before,
    &::after {
      content: '';
      flex: 1;
      height: 1rpx;
      background-color: var(--t-border, #f2f3f5);
    }

    text {
      margin: 0 24rpx;
    }
  }

  .login-third-icons {
    margin-top: 36rpx;
    display: flex;
    justify-content: center;
    gap: 72rpx;
  }

  .login-third-item {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 88rpx;
    height: 88rpx;
    border: 2rpx solid var(--t-border, #f2f3f5);
    border-radius: 50%;
    object-fit: cover;
    background-color: var(--t-bg-card, #fff);
    font-size: 44rpx;
    color: #fff;

    .i-simple-icons-wechat,
    .i-simple-icons-qq,
    .i-simple-icons-apple {
      font-size: 44rpx;
    }

    &.is-wechat {
      color: #09bb07;
    }

    &.is-qq {
      color: #12b7f5;
    }

    &.is-apple {
      color: var(--t-text-main, #1c1c1c);
    }
  }

  .login-agreement {
    margin-top: 36rpx;
    font-size: 22rpx;
    color: var(--t-text-light, #bbb);
    text-align: center;
  }

  .login-demo {
    margin-top: 16rpx;
    font-size: 22rpx;
    color: var(--t-text-light, #bbb);
    text-align: center;
  }
}
</style>
