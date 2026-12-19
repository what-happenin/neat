<script lang="ts" setup>
// 登录页 · 原型（T4 改版）：默认手机号验证码登录；账号密码为折叠次入口；第三方登录品牌图标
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
    <!-- 品牌区 -->
    <view class="login-hero">
      <view class="login-brand">
        简序 <text class="login-brand-en">Neat</text>
      </view>
      <view class="login-slogan">
        高效 · 有序 · 简而不凡
      </view>
    </view>

    <!-- 表单卡片 -->
    <view class="login-card">
      <view class="login-title">
        欢迎回来
      </view>
      <view class="login-desc">
        登录您的账号继续使用
      </view>

      <!-- 模式切换 -->
      <view class="login-mode">
        <view
          class="login-mode-item"
          :class="{ 'is-active': loginMode === 'sms' }"
          @click="loginMode = 'sms'"
        >
          手机验证码登录
        </view>
        <view
          class="login-mode-item"
          :class="{ 'is-active': loginMode === 'password' }"
          @click="loginMode = 'password'"
        >
          账号密码登录
        </view>
      </view>

      <!-- 短信登录 -->
      <template v-if="loginMode === 'sms'">
        <view class="login-field">
          <view class="login-label">
            手机号
          </view>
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
            <view class="login-label">
              验证码
            </view>
            <wd-input
              v-model="smsForm.code"
              type="number"
              maxlength="6"
              placeholder="请输入验证码"
              clearable
            />
          </view>
          <view
            class="login-sms-btn"
            :class="{ 'is-disabled': smsCodeCountdown > 0 }"
            @click="sendSmsCode"
          >
            {{ smsCodeCountdown > 0 ? `${smsCodeCountdown}s 后重发` : '获取验证码' }}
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
          <view class="login-label">
            账号
          </view>
          <wd-input
            v-model="form.username"
            placeholder="请输入账号"
            clearable
          />
        </view>

        <view class="login-field">
          <view class="login-label">
            密码
          </view>
          <wd-input
            v-model="form.password"
            placeholder="请输入密码"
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

        <view class="login-demo">
          体验账号：{{ demoAccounts[0].username }} / {{ demoAccounts[0].password }}
        </view>
      </template>

      <!-- 注册入口 -->
      <view class="login-register">
        没有账号？
        <text class="login-register-link" @click="goRegister">立即注册</text>
      </view>

      <!-- 第三方登录 -->
      <view class="login-third">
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
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.login-page {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  background-color: var(--t-bg-card, #fff);
}

/* 品牌区：投影深底 + 白色品牌字（对齐 admin 经典黑主色） */
.login-hero {
  padding: 120rpx 64rpx 160rpx;
  background: linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%);
}

.login-brand {
  font-size: 56rpx;
  font-weight: 700;
  color: #fff;

  &-en {
    margin-left: 8rpx;
    font-size: 40rpx;
    font-weight: 500;
    letter-spacing: 4rpx;
    color: #ffffffcc;
  }
}

.login-slogan {
  margin-top: 16rpx;
  font-size: 26rpx;
  letter-spacing: 2rpx;
  color: #ffffffa6;
}

/* 表单卡片：上弹覆盖品牌区底部 */
.login-card {
  flex: 1;
  margin: -80rpx 48rpx 0;
  border-radius: 32rpx;
  padding: 48rpx 40rpx 40rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-float, 0 16rpx 48rpx rgb(0 0 0 / 6%));
}

.login-title {
  font-size: 40rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

.login-desc {
  margin-top: 12rpx;
  font-size: 26rpx;
  color: var(--t-text-aux, #999);
}

/* 模式切换（Tab 线式） */
.login-mode {
  margin-top: 36rpx;
  display: flex;

  .login-mode-item {
    position: relative;
    flex: 1;
    padding: 20rpx 0 16rpx;
    font-size: 28rpx;
    color: var(--t-text-sub, #666);
    text-align: center;

    &.is-active {
      font-weight: 600;
      color: var(--t-brand, #1c1c1c);

      &::after {
        content: '';
        position: absolute;
        bottom: 0;
        left: 50%;
        width: 48rpx;
        height: 6rpx;
        border-radius: 6rpx;
        background-color: var(--t-brand, #1c1c1c);
        transform: translateX(-50%);
      }
    }
  }
}

.login-field {
  margin-top: 32rpx;

  .login-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
  }
}

/* 验证码行 */
.login-code-row {
  display: flex;
  align-items: flex-end;
  gap: 20rpx;

  .login-code-input {
    flex: 1;
    margin-top: 0;
  }

  .login-sms-btn {
    flex-shrink: 0;
    margin-bottom: 4rpx;
    padding: 16rpx 28rpx;
    border: 2rpx solid var(--t-brand, #1c1c1c);
    border-radius: 16rpx;
    font-size: 24rpx;
    color: var(--t-brand, #1c1c1c);
    text-align: center;

    &.is-disabled {
      border-color: var(--t-border-strong, #dcdfe6);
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
  margin-top: 44rpx;
}

.login-demo {
  margin-top: 24rpx;
  font-size: 22rpx;
  color: var(--t-text-light, #bbb);
  text-align: center;
}

.login-register {
  margin-top: 28rpx;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
  text-align: center;

  .login-register-link {
    color: var(--t-brand, #1c1c1c);
  }
}

/* 第三方登录 */
.login-third {
  margin-top: 40rpx;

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
      background-color: var(--t-border, #eee);
    }

    text {
      margin: 0 24rpx;
    }
  }

  .login-third-icons {
    margin-top: 32rpx;
    display: flex;
    justify-content: center;
    gap: 64rpx;
  }

  .login-third-item {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 88rpx;
    height: 88rpx;
    border-radius: 50%;
    font-size: 44rpx;
    color: #fff;

    &.is-wechat {
      background-color: #09bb07;
    }

    &.is-qq {
      background-color: #12b7f5;
    }

    &.is-apple {
      background-color: #1c1c1c;
    }
  }
}
</style>
