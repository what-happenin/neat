<script lang="ts" setup>
// 账号安全 · 独立功能分组：安全中心 / 账号绑定 / 登录密码 / 安全验证 / 登录设备
import type { IBindItem, ISecuritySwitch } from './data'
import { bindItems, devices, securityLevel, securitySwitches } from './data'

definePage({
  style: {
    navigationBarTitleText: '账号安全',
  },
})

const securityToggles = reactive<Record<string, boolean>>(
  Object.fromEntries(securitySwitches.map(s => [s.key, s.enabled])),
)

function onToggle(item: ISecuritySwitch, value: string | number | boolean) {
  uni.showToast({ title: `${item.title}已${value ? '开启' : '关闭'}`, icon: 'none' })
}

function goPassword() {
  uni.navigateTo({ url: '/pages/me/security/password/index' })
}

function onBindTap(_item: IBindItem) {
  uni.showToast({ title: '功能开发中', icon: 'none' })
}

function logoutOthers() {
  uni.showToast({ title: '已退出其他设备', icon: 'success' })
}
</script>

<template>
  <view class="security-page">
    <!-- 安全中心 -->
    <view class="sec-hero">
      <view class="sec-hero-head">
        <view class="sec-hero-title">
          账号安全中心
        </view>
        <view class="sec-hero-badge">
          {{ securityLevel.level }}等
        </view>
      </view>
      <view class="sec-hero-score">
        安 全 得 分
      </view>
      <view class="sec-hero-value">
        {{ securityLevel.score }}
      </view>
      <view class="sec-hero-bar">
        <view
          class="sec-hero-bar-inner"
          :style="{ width: `${securityLevel.score}%` }"
        />
      </view>
      <view class="sec-hero-tip">
        {{ securityLevel.suggestion }}
      </view>
    </view>

    <!-- 账号与绑定 -->
    <view class="sec-group">
      <view class="sec-group-title">
        账号与绑定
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

    <!-- 登录密码 -->
    <view class="sec-group">
      <view class="sec-cell" @click="goPassword">
        <view class="sec-cell-label">
          登录密码
        </view>
        <view class="sec-cell-sub">
          定期更换更安全
        </view>
        <text class="sec-arrow">›</text>
      </view>
    </view>

    <!-- 安全验证 -->
    <view class="sec-group">
      <view class="sec-group-title">
        安全验证
      </view>
      <view
        v-for="item in securitySwitches"
        :key="item.key"
        class="sec-cell"
      >
        <view class="sec-cell-main">
          <view class="sec-cell-title">
            {{ item.title }}
          </view>
          <view class="sec-cell-sub">
            {{ item.desc }}
          </view>
        </view>
        <wd-switch
          v-model="securityToggles[item.key]"
          size="22px"
          @change="(val: any) => onToggle(item, val)"
        />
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
          <view class="sec-cell-title">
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
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

/* 安全中心 */
.sec-hero {
  border-radius: 24rpx;
  padding: 36rpx 36rpx 40rpx;
  background: linear-gradient(150deg, #1c1c1c 0%, #343434 100%);
  color: #fff;

  .sec-hero-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .sec-hero-title {
    font-size: 32rpx;
    font-weight: 600;
  }

  .sec-hero-badge {
    padding: 6rpx 20rpx;
    border: 2rpx solid rgb(255 255 255 / 30%);
    border-radius: 999rpx;
    font-size: 22rpx;
    color: #ffd591;
  }

  .sec-hero-score {
    margin-top: 28rpx;
    font-size: 22rpx;
    letter-spacing: 6rpx;
    color: #ffffff99;
  }

  .sec-hero-value {
    margin-top: 8rpx;
    font-size: 64rpx;
    font-weight: 700;
    line-height: 1;
  }

  .sec-hero-bar {
    margin-top: 24rpx;
    height: 10rpx;
    border-radius: 999rpx;
    background-color: rgb(255 255 255 / 16%);
    overflow: hidden;

    .sec-hero-bar-inner {
      height: 100%;
      border-radius: 999rpx;
      background: linear-gradient(90deg, #e6a23c 0%, #f7d08a 100%);
    }
  }

  .sec-hero-tip {
    margin-top: 20rpx;
    font-size: 22rpx;
    color: #ffffffb3;
  }
}

.sec-group {
  margin-top: 24rpx;
  border-radius: 24rpx;
  padding: 8rpx 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .sec-group-title {
    padding: 28rpx 0 4rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }
}

.sec-cell {
  display: flex;
  align-items: center;
  padding: 28rpx 0;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-child {
    border-bottom: none;
  }

  .sec-cell-label {
    width: 180rpx;
    font-size: 28rpx;
    color: var(--t-text-main, #333);
    flex-shrink: 0;
  }

  .sec-cell-value {
    flex: 1;
    font-size: 26rpx;
    color: var(--t-text-main, #333);

    &.is-unbound {
      color: var(--t-text-light, #c0c4cc);
    }
  }

  .sec-cell-action {
    font-size: 24rpx;
    color: var(--t-brand, #1c1c1c);
  }

  .sec-cell-main {
    flex: 1;
    min-width: 0;
  }

  .sec-cell-title {
    display: flex;
    align-items: center;
    font-size: 28rpx;
    color: var(--t-text-main, #333);
  }

  .sec-cell-sub {
    margin-top: 6rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .sec-device-current {
    margin-left: 12rpx;
    padding: 2rpx 10rpx;
    border-radius: 6rpx;
    background-color: var(--t-bg-fill, #f0f9eb);
    font-size: 20rpx;
    color: var(--t-success, #67c23a);
  }

  .sec-arrow {
    font-size: 36rpx;
    color: var(--t-text-light, #c8c9cc);
  }
}

.sec-btn-row {
  padding: 24rpx 0 28rpx;
}
</style>
