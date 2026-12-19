<script lang="ts" setup>
// 登录页 · 原型（模拟登录：任意非空账号可进入，数据写死见 data.ts，不对接后端）
import { HOME_PAGE } from '@/constants'
import { FORGET_PAGE, REGISTER_PAGE } from '@/router/config'
import { useTokenStore } from '@/store/token'
import { useUserStore } from '@/store/user'
import {
  demoAccounts,

  mockLogin,
  mockUserInfo,
  REMEMBER_KEY,
  validateLogin,
} from './data'
import type { ILoginFormMock } from './data'

definePage({
  style: {
    navigationBarTitleText: '登录',
  },
})

const tokenStore = useTokenStore()
const userStore = useUserStore()

const form = ref<ILoginFormMock>({
  username: '',
  password: '',
})
const remember = ref(false)
const loading = ref(false)

// 初始化记住的账号
onLoad(() => {
  const saved = uni.getStorageSync(REMEMBER_KEY)
  if (saved) {
    form.value.username = saved as string
    remember.value = true
  }
})

function goRegister() {
  uni.navigateTo({ url: REGISTER_PAGE })
}

function goForget() {
  uni.navigateTo({ url: FORGET_PAGE })
}

async function handleLogin() {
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
    // 模拟登录：写死 token + 用户信息（不调真实接口）
    tokenStore.setTokenInfo(mockLogin(form.value))
    userStore.setUserInfo(mockUserInfo(form.value))
    if (remember.value)
      uni.setStorageSync(REMEMBER_KEY, form.value.username)
    else
      uni.removeStorageSync(REMEMBER_KEY)

    uni.showToast({ title: '登录成功', icon: 'success' })
    setTimeout(() => {
      // 从「我的」等页面进入的返回上一页，冷启动进入的直接回首页
      if (getCurrentPages().length > 1) {
        uni.navigateBack()
      }
      else {
        uni.reLaunch({ url: HOME_PAGE })
      }
    }, 300)
  }
  finally {
    loading.value = false
  }
}
</script>

<template>
  <view class="login-page bg-white">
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
          checked-color="var(--wot-color-theme, #1c1c1c)"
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
        @click="handleLogin"
      >
        登 录
      </wd-button>

      <view class="login-demo">
        演示账号：{{ demoAccounts[0].username }} / {{ demoAccounts[0].password }}（任意非空也可登录）
      </view>

      <!-- 第三方登录（原型占位，不实现 OAuth） -->
      <view class="login-third">
        <view class="login-divider">
          <text>其他登录方式</text>
        </view>
        <view class="login-third-icons">
          <view class="login-third-item wechat" title="微信">
            微
          </view>
          <view class="login-third-item qq" title="QQ">
            Q
          </view>
          <view class="login-third-item apple" title="Apple">
            苹
          </view>
        </view>
      </view>
    </view>

    <view class="login-footer">
      没有账号？
      <text class="login-footer-link" @click="goRegister">立即注册</text>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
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
  background-color: #fff;
  box-shadow: 0 16rpx 48rpx rgb(0 0 0 / 6%);
}

.login-title {
  font-size: 40rpx;
  font-weight: 600;
  color: #1c1c1c;
}

.login-desc {
  margin-top: 12rpx;
  font-size: 26rpx;
  color: #999;
}

.login-field {
  margin-top: 36rpx;

  .login-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: #666;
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
  color: var(--wot-color-theme, #1c1c1c);
}

.login-btn {
  margin-top: 48rpx;
}

.login-demo {
  margin-top: 24rpx;
  font-size: 22rpx;
  color: #bbb;
  text-align: center;
}

/* 第三方登录 */
.login-third {
  margin-top: 48rpx;

  .login-divider {
    display: flex;
    align-items: center;
    font-size: 24rpx;
    color: #ccc;

    &::before,
    &::after {
      content: '';
      flex: 1;
      height: 1rpx;
      background-color: #eee;
    }

    text {
      margin: 0 24rpx;
    }
  }

  .login-third-icons {
    margin-top: 32rpx;
    display: flex;
    justify-content: center;
    gap: 56rpx;
  }

  .login-third-item {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 88rpx;
    height: 88rpx;
    border-radius: 50%;
    font-size: 34rpx;
    color: #fff;
  }

  .wechat {
    background-color: #09bb07;
  }

  .qq {
    background-color: #12b7f5;
  }

  .apple {
    background-color: #1c1c1c;
  }
}

.login-footer {
  margin-top: auto;
  padding: 40rpx 0 calc(40rpx + env(safe-area-inset-bottom));
  font-size: 26rpx;
  color: #999;
  text-align: center;

  .login-footer-link {
    color: var(--wot-color-theme, #1c1c1c);
    font-weight: 500;
  }
}
</style>
