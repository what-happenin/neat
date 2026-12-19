<script lang="ts" setup>
// 消息中心 · 原型页：公告 / 站内信双 tab，写死数据见 data.ts，不对接后端
import type { IAnnouncement, IUserMessage } from './data'
import {
  announcements,
  messageTypeLabel,
  PAGE_SIZE,
  unreadMessageCount,
  userMessages,
} from './data'
import ListSkeleton from '@/components/ListSkeleton.vue'

definePage({
  style: {
    navigationBarTitleText: '消息',
    enablePullDownRefresh: true,
    backgroundTextStyle: 'dark',
  },
})

const activeTab = ref<'announcement' | 'message'>('announcement')

// ---- T8 骨架屏：模拟首次加载，短暂展示后切入真实列表 ----
const skeletonLoading = ref(true)

onLoad(() => {
  // 1200ms 足够演示骨架屏，又不明显拖慢真实加载观感
  setTimeout(() => {
    skeletonLoading.value = false
    loadAnnouncements()
    loadMessages()
  }, 1200)
})

// ---- 公告列表（分页切片演示） ----
const annList = ref<IAnnouncement[]>([])
const annPage = ref(1)
const annFinished = computed(() => annList.value.length >= announcements.length)

// ---- 站内信列表（分页切片 + 未读内存态） ----
const msgList = ref<IUserMessage[]>([])
const msgPage = ref(1)
const msgFinished = computed(() => msgList.value.length >= userMessages.length)
const unread = computed(() => unreadMessageCount(msgList.value))

function loadAnnouncements(reset = false) {
  if (reset) {
    annPage.value = 1
    annList.value = []
  }
  const next = announcements.slice(0, annPage.value * PAGE_SIZE)
  annList.value = next
  if (!annFinished.value)
    annPage.value += 1
}

function loadMessages(reset = false) {
  if (reset) {
    msgPage.value = 1
    msgList.value = []
  }
  const next = userMessages.map(item => ({ ...item })).slice(0, msgPage.value * PAGE_SIZE)
  msgList.value = next
  if (!msgFinished.value)
    msgPage.value += 1
}

function goDetail(item: IAnnouncement) {
  uni.navigateTo({
    url: `/pages/message/detail?id=${item.id}`,
  })
}

function readMessage(item: IUserMessage) {
  if (!item.read) {
    item.read = true
    uni.showToast({ title: '已读', icon: 'none' })
  }
}

function onReachBottom() {
  if (activeTab.value === 'announcement') {
    if (!annFinished.value)
      loadAnnouncements()
  }
  else if (!msgFinished.value) {
    loadMessages()
  }
}

function onPullDownRefresh() {
  loadAnnouncements(true)
  loadMessages(true)
  setTimeout(() => {
    uni.stopPullDownRefresh()
  }, 400)
}
</script>

<template>
  <view class="message-page">
    <!-- 分段切换 -->
    <view class="message-seg">
      <view
        class="message-seg-item"
        :class="{ 'is-active': activeTab === 'announcement' }"
        @click="activeTab = 'announcement'"
      >
        公告
      </view>
      <view
        class="message-seg-item"
        :class="{ 'is-active': activeTab === 'message' }"
        @click="activeTab = 'message'"
      >
        站内信
        <view v-if="unread > 0" class="message-seg-badge">
          {{ unread > 99 ? '99+' : unread }}
        </view>
      </view>
    </view>

    <!-- T8 列表骨架屏：模拟首次加载 500ms 后切入真实列表 -->
    <ListSkeleton v-if="skeletonLoading" :rows="5" avatar />

    <!-- 公告列表 -->
    <view v-else-if="activeTab === 'announcement'" class="message-list">
      <view
        v-for="item in annList"
        :key="item.id"
        class="ann-card"
        @click="goDetail(item)"
      >
        <view class="ann-title">
          <view v-if="item.isTop" class="ann-top">
            置顶
          </view>
          <text class="ann-title-text">{{ item.title }}</text>
        </view>
        <view class="ann-meta">
          <text>{{ item.source }}</text>
          <text class="ann-time">{{ item.publishTime }}</text>
        </view>
      </view>

      <view class="message-more">
        <text v-if="annFinished">— 没有更多公告 —</text>
        <text v-else>加载中…</text>
      </view>
    </view>

    <!-- 站内信列表 -->
    <view v-else class="message-list">
      <view
        v-for="item in msgList"
        :key="item.id"
        class="msg-cell"
        @click="readMessage(item)"
      >
        <view class="msg-dot" :class="{ 'is-read': item.read }" />
        <view class="msg-body">
          <view class="msg-title">
            <text class="msg-type" :class="`is-${item.type}`">
              {{ messageTypeLabel[item.type] }}
            </text>
            <text class="msg-title-text">{{ item.title }}</text>
          </view>
          <view class="msg-time">
            {{ item.sendTime }}
          </view>
        </view>
        <text class="msg-arrow">›</text>
      </view>

      <view class="message-more">
        <text v-if="msgFinished">— 没有更多消息 —</text>
        <text v-else>加载中…</text>
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.message-page {
  /* T9：H5 高度链下用 100%（见 style/index.scss），避免内容不足时多余滚动条 */
  min-height: 100%;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

/* 分段切换 */
.message-seg {
  position: sticky;
  top: 0;
  z-index: 10;
  display: flex;
  background-color: #fff;

  .message-seg-item {
    position: relative;
    flex: 1;
    padding: 28rpx 0;
    font-size: 30rpx;
    color: #666;
    text-align: center;
    transition: color 0.2s;

    &.is-active {
      font-weight: 600;
      color: var(--wot-color-theme, #1c1c1c);

      &::after {
        content: '';
        position: absolute;
        bottom: 0;
        left: 50%;
        width: 56rpx;
        height: 6rpx;
        border-radius: 6rpx;
        background-color: var(--wot-color-theme, #1c1c1c);
        transform: translateX(-50%);
      }
    }
  }

  .message-seg-badge {
    display: inline-block;
    min-width: 32rpx;
    margin-left: 8rpx;
    padding: 0 8rpx;
    border-radius: 16rpx;
    background-color: #f56c6c;
    font-size: 20rpx;
    line-height: 32rpx;
    color: #fff;
    vertical-align: 6rpx;
  }
}

/* 公告卡片 */
.message-list {
  padding: 24rpx;

  .ann-card {
    margin-bottom: 20rpx;
    border-radius: 20rpx;
    padding: 28rpx;
    background-color: #fff;
    box-shadow: 0 4rpx 16rpx rgb(0 0 0 / 4%);
  }

  .ann-title {
    display: flex;
    align-items: center;
  }

  .ann-top {
    flex-shrink: 0;
    margin-right: 12rpx;
    padding: 2rpx 12rpx;
    border-radius: 8rpx;
    background-color: #f56c6c;
    font-size: 20rpx;
    color: #fff;
  }

  .ann-title-text {
    flex: 1;
    font-size: 30rpx;
    font-weight: 500;
    color: #1c1c1c;
    display: -webkit-box;
    -webkit-box-orient: vertical;
    -webkit-line-clamp: 2;
    overflow: hidden;
  }

  .ann-meta {
    margin-top: 16rpx;
    font-size: 22rpx;
    color: #999;
  }

  .ann-time {
    margin-left: 24rpx;
  }

  /* 站内信 cell */
  .msg-cell {
    display: flex;
    align-items: center;
    margin-bottom: 16rpx;
    border-radius: 20rpx;
    padding: 28rpx;
    background-color: #fff;
  }

  .msg-dot {
    flex-shrink: 0;
    width: 16rpx;
    height: 16rpx;
    margin-right: 20rpx;
    border-radius: 50%;
    background-color: #f56c6c;

    &.is-read {
      background-color: #dcdfe6;
    }
  }

  .msg-body {
    flex: 1;
    min-width: 0;
  }

  .msg-title {
    display: flex;
    align-items: center;
  }

  .msg-type {
    flex-shrink: 0;
    margin-right: 12rpx;
    padding: 2rpx 10rpx;
    border-radius: 6rpx;
    font-size: 20rpx;

    &.is-system {
      background-color: #ecf5ff;
      color: #409eff;
    }

    &.is-task {
      background-color: #fdf6ec;
      color: #e6a23c;
    }

    &.is-approval {
      background-color: #fef0f0;
      color: #f56c6c;
    }
  }

  .msg-title-text {
    font-size: 28rpx;
    color: #333;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }

  .msg-time {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: #999;
  }

  .msg-arrow {
    flex-shrink: 0;
    margin-left: 16rpx;
    font-size: 36rpx;
    color: #c8c9cc;
  }

  .message-more {
    padding: 24rpx 0 8rpx;
    font-size: 24rpx;
    color: #c0c4cc;
    text-align: center;
  }
}
</style>
