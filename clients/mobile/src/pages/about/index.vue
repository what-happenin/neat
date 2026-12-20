<script lang="ts" setup>
// 关于 · 原型页：品牌 + 版本信息，写死数据见 pages/me/data.ts
import { appInfo } from '@/pages/me/data'

definePage({
  style: {
    navigationBarTitleText: '关于',
  },
})

const techStack = appInfo.techStack

function goDoc() {
  // 原型占位：正式文档地址后续补充
  uni.showToast({ title: '文档地址后续补充', icon: 'none' })
}

function goPolicy(_kind: 'user' | 'privacy') {
  uni.showToast({ title: '功能开发中', icon: 'none' })
}
</script>

<template>
  <view class="about-page">
    <view class="about-brand">
      <view class="about-logo">
        {{ appInfo.name.slice(0, 2) }}
      </view>
      <view class="about-name">
        {{ appInfo.name }}
      </view>
      <view class="about-version">
        {{ appInfo.version }}
      </view>
    </view>

    <view class="about-desc">
      {{ appInfo.description }}
    </view>

    <view class="about-group">
      <view
        v-for="(item, i) in techStack"
        :key="i"
        class="about-cell"
      >
        {{ item }}
      </view>
    </view>

    <view class="about-group">
      <view class="about-cell" @click="goPolicy('user')">
        用户协议 ›
      </view>
      <view class="about-cell" @click="goPolicy('privacy')">
        隐私政策 ›
      </view>
    </view>

    <view class="about-link" @click="goDoc">
      文档与使用说明 ›
    </view>
  </view>
</template>

<style lang="scss" scoped>
.about-page {
  display: flex;
  flex-direction: column;
  align-items: center;
  min-height: 100%;
  padding-top: 120rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.about-brand {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.about-logo {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 140rpx;
  height: 140rpx;
  border-radius: 32rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));
  font-size: 52rpx;
  font-weight: 700;
  color: var(--t-text-invert, #fff);
}

.about-name {
  margin-top: 24rpx;
  font-size: 36rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

.about-version {
  margin-top: 8rpx;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
}

.about-desc {
  margin: 32rpx 48rpx 0;
  font-size: 26rpx;
  line-height: 1.8;
  color: var(--t-text-sub, #666);
  text-align: center;
}

.about-group {
  width: 100%;
  margin-top: 48rpx;
  padding: 24rpx;
  box-sizing: border-box;
}

.about-cell {
  padding: 24rpx 32rpx;
  border-radius: 16rpx;
  background-color: var(--t-bg-card, #fff);
  font-size: 26rpx;
  color: var(--t-text-main, #333);

  & + .about-cell {
    margin-top: 16rpx;
  }
}

.about-link {
  margin-top: 48rpx;
  padding: 24rpx;
  font-size: 28rpx;
  color: var(--t-brand, #1c1c1c);
}
</style>
