<script lang="ts" setup>
// 首页 · 原型页：问候 + 公告头条 + 快捷入口 + 最新动态，写死数据见 data.ts，不对接后端
import type { IUserInfoRes } from '@/api/types/login'
import dayjs from 'dayjs'
import { useUserStore } from '@/store/user'
import type { IQuickEntry } from './data'
import { demoEntries, feedList, noticeList, quickEntries } from './data'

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

const feed = ref([...feedList])

function onPullDownRefresh() {
  feed.value = [...feedList]
  setTimeout(() => {
    uni.stopPullDownRefresh()
    uni.showToast({ title: '已刷新', icon: 'none' })
  }, 400)
}

function goEntry(entry: IQuickEntry) {
  if (entry.isTab) {
    uni.switchTab({ url: entry.target })
  }
  else {
    uni.navigateTo({ url: entry.target })
  }
}

function goNotice() {
  // 头条默认进最新一条公告
  const first = noticeList[0]
  if (first) {
    uni.navigateTo({ url: `/pages/message/detail?id=${first.id}` })
  }
}

/** 示例能力入口（note/12：全部 navigateTo 普通页） */
function goDemo(entry: { target: string }) {
  uni.navigateTo({ url: entry.target })
}

function goFeed(item: { annId?: number }) {
  if (item.annId) {
    uni.navigateTo({ url: `/pages/message/detail?id=${item.annId}` })
  }
  else {
    uni.showToast({ title: '详情即将开放', icon: 'none' })
  }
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

    <!-- 快捷入口 -->
    <view class="home-body px-4">
      <view class="home-card">
        <view class="home-section-title">
          快捷入口
        </view>
        <view class="grid grid-cols-2 mt-5 gap-3">
          <view
            v-for="entry in quickEntries"
            :key="entry.key"
            class="home-entry"
            @click="goEntry(entry)"
          >
            <view class="home-entry-icon" :class="entry.icon" />
            <view class="home-entry-title">
              {{ entry.title }}
            </view>
            <view class="home-entry-desc">
              {{ entry.desc }}
            </view>
          </view>
        </view>
      </view>

      <!-- 示例能力（note/12：底座能力展示三件套，后续业务模块接入时替换 demoEntries 即可） -->
      <view class="home-card">
        <view class="home-section-title">
          示例能力
        </view>
        <view class="grid grid-cols-3 mt-5 gap-3">
          <view
            v-for="entry in demoEntries"
            :key="entry.key"
            class="home-entry home-entry-demo"
            @click="goDemo(entry)"
          >
            <view class="home-entry-icon" :class="entry.icon" />
            <view class="home-entry-title">
              {{ entry.title }}
            </view>
            <view class="home-entry-desc">
              {{ entry.desc }}
            </view>
          </view>
        </view>
      </view>

      <!-- 最新动态 -->
      <view class="home-card">
        <view class="home-section-title">
          最新动态
        </view>
        <view class="mt-2">
          <view
            v-for="item in feed"
            :key="item.id"
            class="home-feed-item"
            @click="goFeed(item)"
          >
            <view class="home-feed-title">
              {{ item.title }}
            </view>
            <view class="home-feed-meta">
              <text class="home-feed-source">{{ item.source }}</text>
              <text class="home-feed-time">{{ item.time }}</text>
            </view>
          </view>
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

.home-entry {
  border-radius: var(--t-radius-md, 16rpx);
  padding: 24rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .home-entry-icon {
    font-size: 40rpx;
    color: var(--t-brand, #1c1c1c);
  }

  .home-entry-title {
    margin-top: 12rpx;
    font-size: 28rpx;
    font-weight: 500;
    color: var(--t-text-main, #333);
  }

  .home-entry-desc {
    margin-top: 4rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }
}

.home-feed-item {
  padding: 24rpx 0;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-child {
    border-bottom: none;
  }

  .home-feed-title {
    font-size: 28rpx;
    line-height: 1.6;
    color: var(--t-text-main, #333);
  }

  .home-feed-meta {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .home-feed-time {
    margin-left: 24rpx;
  }
}
</style>
