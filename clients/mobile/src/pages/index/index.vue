<script lang="ts" setup>
// 首页 · 精简欢迎页：问候 + 公告头条，业务内容全部收敛到工作台（note/15 整合去重）
// 数据写死见 data.ts，不对接后端
import type { IUserInfoRes } from '@/api/types/login'
import dayjs from 'dayjs'
import { useUserStore } from '@/store/user'
import { noticeList } from './data'

defineOptions({
  name: 'Home',
})
definePage({
  type: 'home',
  style: {
    navigationStyle: 'custom',
    navigationBarTitleText: '首页',
    enablePullDownRefresh: true,
    backgroundTextStyle: 'dark',
  },
})

const userStore = useUserStore()

const greeting = computed(() => {
  // pinia 2.0.36 的 $state 在编辑器 tsserver 下会把 state ref 误判为嵌套 ref（vue-tsc 正常），
  // 显式断言为 IUserInfoRes 让两端类型一致；computed 内读取保持响应式
  const nickname = (userStore.$state.userInfo as unknown as IUserInfoRes)?.nickname
  return nickname ? `你好，${nickname}` : '你好，访客'
})

const today = ref(dayjs().format('MM 月 DD 日'))

function onPullDownRefresh() {
  setTimeout(() => {
    uni.stopPullDownRefresh()
    uni.showToast({ title: '已刷新', icon: 'none' })
  }, 400)
}

function goNotice() {
  // 头条默认进最新一条公告
  const first = noticeList[0]
  if (first) {
    uni.navigateTo({ url: `/pages/message/detail?id=${first.id}` })
  }
}

function goWorkbench() {
  uni.switchTab({ url: '/pages/dashboard/index' })
}
</script>

<template>
  <view class="home-page">
    <!-- 品牌/问候区（自定义导航下自带安全区） -->
    <view class="home-hero px-6 pb-10 pt-safe">
      <view class="pt-10">
        <view class="text-2xl text-white font-semibold">
          简序 <text class="text-[28rpx] text-white/70">Neat</text>
        </view>
        <view class="mt-3 text-[30rpx] text-white font-medium">
          {{ greeting }}
        </view>
        <view class="mt-2 text-xs text-white/70">
          {{ today }} · 高效 · 有序 · 简而不凡
        </view>
      </view>
    </view>

    <!-- 公告头条 -->
    <view class="home-notice">
      <wd-notice-bar
        :text="`公告：${noticeList[0]?.title ?? '暂无公告'}`"
        scrollable
        :speed="60"
        @click="goNotice"
      />
    </view>

    <!-- 进入工作台引导（业务入口统一在工作台） -->
    <view class="home-body px-4">
      <view class="home-card home-card-guide" @click="goWorkbench">
        <view class="home-guide-left">
          <view class="home-section-title">
            工作台
          </view>
          <view class="home-guide-desc">
            快捷入口 · 数据看板 · 待办动态 · 戒烟助手
          </view>
        </view>
        <view class="home-guide-right">
          进入 ›
        </view>
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.home-page {
  min-height: 100%;
  background-color: var(--t-bg-page, #f7f8fa);
}

.home-hero {
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));
}

.home-notice {
  margin-top: -24rpx;
}

.home-body {
  padding-top: 24rpx;
}

.home-card {
  margin-bottom: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
}

.home-section-title {
  font-size: 32rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

/* 进入工作台引导卡 */
.home-card-guide {
  display: flex;
  align-items: center;
  justify-content: space-between;

  &:active {
    opacity: 0.85;
  }

  .home-guide-left {
    flex: 1;
    min-width: 0;
  }

  .home-guide-desc {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .home-guide-right {
    flex-shrink: 0;
    margin-left: 24rpx;
    font-size: 26rpx;
    color: var(--t-brand, #1c1c1c);
  }
}
</style>
