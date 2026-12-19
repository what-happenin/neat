<script lang="ts" setup>
// 账号安全 · 原型页：修改密码（可填不落库）+ 绑定占位 + 登录设备（写死）
import { bindItems, devices } from './data'

definePage({
  style: {
    navigationBarTitleText: '账号安全',
  },
})

// ---- 修改密码 ----
const pwdForm = ref({
  oldPassword: '',
  newPassword: '',
  confirmPassword: '',
})

function changePassword() {
  if (!pwdForm.value.oldPassword.trim()) {
    uni.showToast({ title: '请输入原密码', icon: 'none' })
    return
  }
  if (!pwdForm.value.newPassword.trim()) {
    uni.showToast({ title: '请输入新密码', icon: 'none' })
    return
  }
  if (pwdForm.value.newPassword.length < 6) {
    uni.showToast({ title: '新密码长度至少 6 位', icon: 'none' })
    return
  }
  if (pwdForm.value.newPassword !== pwdForm.value.confirmPassword) {
    uni.showToast({ title: '两次输入的新密码不一致', icon: 'none' })
    return
  }
  pwdForm.value = { oldPassword: '', newPassword: '', confirmPassword: '' }
  uni.showToast({ title: '密码已修改（原型演示）', icon: 'success' })
}

// ---- 绑定占位 ----
function onBindTap(_item: { key: string, label: string, value: string, bound: boolean }) {
  uni.showToast({ title: '绑定功能开发中', icon: 'none' })
}

// ---- 退出其他设备 ----
function logoutOthers() {
  uni.showToast({ title: '已退出其他设备（原型演示）', icon: 'success' })
}
</script>

<template>
  <view class="security-page">
    <!-- 修改密码 -->
    <view class="sec-group">
      <view class="sec-group-title">
        修改密码
      </view>
      <view class="sec-field">
        <view class="sec-label">
          原密码
        </view>
        <wd-input
          v-model="pwdForm.oldPassword"
          placeholder="请输入原密码"
          show-password
          clearable
        />
      </view>
      <view class="sec-field">
        <view class="sec-label">
          新密码
        </view>
        <wd-input
          v-model="pwdForm.newPassword"
          placeholder="至少 6 位"
          show-password
          clearable
        />
      </view>
      <view class="sec-field">
        <view class="sec-label">
          确认新密码
        </view>
        <wd-input
          v-model="pwdForm.confirmPassword"
          placeholder="请再次输入新密码"
          show-password
          clearable
        />
      </view>
      <wd-button
        class="sec-submit"
        round
        type="primary"
        @click="changePassword"
      >
        确认修改
      </wd-button>
    </view>

    <!-- 账号绑定 -->
    <view class="sec-group">
      <view class="sec-group-title">
        账号绑定
      </view>
      <view
        v-for="item in bindItems"
        :key="item.key"
        class="sec-cell"
        @click="onBindTap(item)"
      >
        <view class="sec-cell-label">
          {{ item.label }}
        </view>
        <view class="sec-cell-value" :class="{ 'is-unbound': !item.bound }">
          {{ item.value }}
        </view>
        <view class="sec-cell-action">
          {{ item.bound ? '更换' : '去绑定' }}
        </view>
      </view>
    </view>

    <!-- 登录设备 -->
    <view class="sec-group">
      <view class="sec-group-title">
        登录设备
      </view>
      <view
        v-for="device in devices"
        :key="device.id"
        class="sec-cell"
      >
        <view class="sec-cell-main">
          <view class="sec-device-name">
            {{ device.name }}
            <text v-if="device.current" class="sec-device-current">
              当前
            </text>
          </view>
          <view class="sec-cell-sub">
            {{ device.os }} · {{ device.lastTime }}
          </view>
        </view>
      </view>
      <view class="sec-btn-row">
        <wd-button

          round block
          variant="plain"
          type="danger"
          @click="logoutOthers"
        >
          退出其他设备
        </wd-button>
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.security-page {
  min-height: 100vh;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.sec-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: #fff;
  box-shadow: 0 4rpx 24rpx rgb(0 0 0 / 4%);

  .sec-group-title {
    margin-bottom: 20rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: #1c1c1c;
  }
}

.sec-field {
  margin-top: 24rpx;

  &:first-child {
    margin-top: 0;
  }

  .sec-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: #666;
  }
}

.sec-submit {
  margin-top: 40rpx;
}

.sec-cell {
  display: flex;
  align-items: center;
  padding: 24rpx 0;
  border-bottom: 1rpx solid #f2f3f5;

  &:last-of-type {
    border-bottom: none;
  }

  .sec-cell-label {
    width: 160rpx;
    font-size: 26rpx;
    color: #666;
  }

  .sec-cell-value {
    flex: 1;
    font-size: 26rpx;
    color: #333;

    &.is-unbound {
      color: #c0c4cc;
    }
  }

  .sec-cell-action {
    font-size: 24rpx;
    color: var(--wot-color-theme, #1c1c1c);
  }

  .sec-cell-main {
    flex: 1;
    min-width: 0;
  }

  .sec-device-name {
    display: flex;
    align-items: center;
    font-size: 28rpx;
    color: #333;
  }

  .sec-device-current {
    margin-left: 12rpx;
    padding: 2rpx 10rpx;
    border-radius: 6rpx;
    background-color: #f0f9eb;
    font-size: 20rpx;
    color: #67c23a;
  }

  .sec-cell-sub {
    margin-top: 6rpx;
    font-size: 22rpx;
    color: #999;
  }
}

.sec-btn-row {
  margin-top: 24rpx;
}
</style>
