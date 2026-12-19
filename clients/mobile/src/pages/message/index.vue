<script lang="ts" setup>
// 消息中心 · 原型页：公告 / 站内信双 tab + 未读治理（全部已读/仅未读/免打扰/长按操作）+ tabbar 角标
// 数据写死见 data.ts，不对接后端；未读状态为内存态，刷新还原
import type { IAnnouncement, IUserMessage } from './data'
import {
  announcements,
  messageTypeLabel,
  PAGE_SIZE,
  unreadMessageCount,
  userMessages,
} from './data'
import ListSkeleton from '@/components/ListSkeleton.vue'
import { tabbarList, tabbarStore } from '@/tabbar/store'

definePage({
  style: {
    navigationBarTitleText: '消息',
    enablePullDownRefresh: true,
    backgroundTextStyle: 'dark',
  },
})

const activeTab = ref<'announcement' | 'message'>('announcement')

// ---- T8 骨架屏：模拟首次加载，短暂展示后切入真实列表 ----
// 原型数据为本地写死，无需真实等待；350ms 足以演示加载态，避免"加载慢"错觉（原 1200ms）
const skeletonLoading = ref(true)

onLoad(() => {
  setTimeout(() => {
    skeletonLoading.value = false
    loadAnnouncements()
    loadMessages()
    syncBadge()
  }, 350)
})

// ---- 公告列表（分页切片演示） ----
const annList = ref<IAnnouncement[]>([])
const annPage = ref(1)
const annFinished = computed(() => annList.value.length >= announcements.length)

// ---- 站内信：工作副本（内存态：已读/删除/免打扰作用于此，刷新还原） ----
const msgSource = ref<IUserMessage[]>(userMessages.map(item => ({ ...item })))
const msgList = ref<IUserMessage[]>([])
const msgPage = ref(1)
const msgFinished = computed(() => msgList.value.length >= msgSource.value.length)
const unread = computed(() => unreadMessageCount(msgSource.value))

// ---- 未读治理状态 ----
const unreadOnly = ref(false)
const dndOn = ref(false)
const filteredMsgList = computed(() =>
  unreadOnly.value ? msgList.value.filter(item => !item.read) : msgList.value,
)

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
  // 切片与 msgSource 共享对象引用，已读/删除全局一致
  msgList.value = msgSource.value.slice(0, msgPage.value * PAGE_SIZE)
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

// ---- 未读治理操作 ----
function markAllRead() {
  msgSource.value.forEach((item) => {
    item.read = true
  })
  uni.showToast({ title: '已全部标为已读', icon: 'none' })
}

function deleteMessage(item: IUserMessage) {
  msgSource.value = msgSource.value.filter(m => m.id !== item.id)
  const maxPage = Math.max(1, Math.ceil(msgSource.value.length / PAGE_SIZE))
  if (msgPage.value > maxPage)
    msgPage.value = maxPage
  msgList.value = msgSource.value.slice(0, msgPage.value * PAGE_SIZE)
}

function onMsgLongPress(item: IUserMessage) {
  uni.showActionSheet({
    itemList: item.read ? ['删除'] : ['标记已读', '删除'],
    success: (res) => {
      if ((item.read && res.tapIndex === 0) || (!item.read && res.tapIndex === 1)) {
        deleteMessage(item)
        uni.showToast({ title: '已删除', icon: 'none' })
      }
      else if (!item.read && res.tapIndex === 0) {
        readMessage(item)
      }
    },
  })
}

// ---- tabbar 角标联动（未读数，免打扰时不展示） ----
function syncBadge() {
  const idx = tabbarList.value.findIndex(i => i.pagePath.startsWith('/pages/message/index'))
  if (idx === -1)
    return
  // 0 为假值，TabbarItem 不渲染角标
  tabbarStore.setTabbarItemBadge(idx, !dndOn.value && unread.value > 0 ? unread.value : 0)
}

watch(() => [unread.value, dndOn.value] as const, syncBadge)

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

    <!-- T8 列表骨架屏：模拟首次加载后切入真实列表 -->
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

    <!-- 站内信列表（未读治理） -->
    <view v-else class="message-list">
      <view class="msg-toolbar">
        <view class="msg-filter">
          <view
            class="msg-filter-item"
            :class="{ 'is-active': !unreadOnly }"
            @click="unreadOnly = false"
          >
            全部
          </view>
          <view
            class="msg-filter-item"
            :class="{ 'is-active': unreadOnly }"
            @click="unreadOnly = true"
          >
            仅未读
          </view>
        </view>
        <view class="msg-toolbar-right">
          <view class="msg-mark-all" @click="markAllRead">
            全部已读
          </view>
          <view class="msg-dnd">
            <text class="msg-dnd-text">免打扰</text>
            <wd-switch
              v-model="dndOn"
              size="18px"
            />
          </view>
        </view>
      </view>

      <view v-if="filteredMsgList.length === 0" class="msg-empty">
        该分类下暂无消息
      </view>
      <template v-else>
        <view
          v-for="item in filteredMsgList"
          :key="item.id"
          class="msg-cell"
          @click="readMessage(item)"
          @longpress="onMsgLongPress(item)"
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
      </template>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.message-page {
  /* T9：H5 高度链下用 100%（见 style/index.scss），避免内容不足时多余滚动条 */
  min-height: 100%;
  background-color: var(--t-bg-page, #f7f8fa);
}

/* 分段切换 */
.message-seg {
  position: sticky;
  top: 0;
  z-index: 10;
  display: flex;
  background-color: var(--t-bg-card, #fff);

  .message-seg-item {
    position: relative;
    flex: 1;
    padding: 28rpx 0;
    font-size: 30rpx;
    color: var(--t-text-sub, #666);
    text-align: center;
    transition: color 0.2s;

    &.is-active {
      font-weight: 600;
      color: var(--t-brand, #1c1c1c);

      &::after {
        content: '';
        position: absolute;
        bottom: 0;
        left: 50%;
        width: 56rpx;
        height: 6rpx;
        border-radius: 6rpx;
        background-color: var(--t-brand, #1c1c1c);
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
    background-color: var(--t-danger, #f56c6c);
    font-size: 20rpx;
    line-height: 32rpx;
    color: var(--t-text-invert, #fff);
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
    background-color: var(--t-bg-card, #fff);
    box-shadow: var(--t-shadow-card, 0 4rpx 16rpx rgb(0 0 0 / 4%));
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
    background-color: var(--t-danger, #f56c6c);
    font-size: 20rpx;
    color: var(--t-text-invert, #fff);
  }

  .ann-title-text {
    flex: 1;
    font-size: 30rpx;
    font-weight: 500;
    color: var(--t-text-main, #1c1c1c);
    display: -webkit-box;
    -webkit-box-orient: vertical;
    -webkit-line-clamp: 2;
    overflow: hidden;
  }

  .ann-meta {
    margin-top: 16rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .ann-time {
    margin-left: 24rpx;
  }

  /* 未读治理工具条 */
  .msg-toolbar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 20rpx;
    border-radius: 16rpx;
    padding: 14rpx 20rpx;
    background-color: var(--t-bg-card, #fff);
    box-shadow: var(--t-shadow-card, 0 4rpx 16rpx rgb(0 0 0 / 4%));
  }

  .msg-filter {
    display: flex;
    border-radius: 999rpx;
    padding: 4rpx;
    background-color: var(--t-bg-fill, #f7f8fa);
  }

  .msg-filter-item {
    padding: 8rpx 30rpx;
    border-radius: 999rpx;
    font-size: 24rpx;
    color: var(--t-text-sub, #666);
    transition: all 0.2s;

    &.is-active {
      background-color: var(--t-bg-card, #fff);
      box-shadow: var(--t-shadow-card, 0 2rpx 8rpx rgb(0 0 0 / 6%));
      font-weight: 500;
      color: var(--t-brand, #1c1c1c);
    }
  }

  .msg-toolbar-right {
    display: flex;
    align-items: center;
    gap: 28rpx;
  }

  .msg-mark-all {
    font-size: 24rpx;
    color: var(--t-brand, #1c1c1c);
  }

  .msg-dnd {
    display: flex;
    align-items: center;
    gap: 8rpx;
  }

  .msg-dnd-text {
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  /* 站内信 cell */
  .msg-cell {
    display: flex;
    align-items: center;
    margin-bottom: 16rpx;
    border-radius: 20rpx;
    padding: 28rpx;
    background-color: var(--t-bg-card, #fff);
    box-shadow: var(--t-shadow-card, 0 4rpx 16rpx rgb(0 0 0 / 4%));
  }

  .msg-dot {
    flex-shrink: 0;
    width: 16rpx;
    height: 16rpx;
    margin-right: 20rpx;
    border-radius: 50%;
    background-color: var(--t-danger, #f56c6c);

    &.is-read {
      background-color: var(--t-text-light, #dcdfe6);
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
      background-color: var(--t-bg-fill, #ecf5ff);
      color: var(--t-info, #409eff);
    }

    &.is-task {
      background-color: var(--t-bg-fill, #fdf6ec);
      color: var(--t-warning, #e6a23c);
    }

    &.is-approval {
      background-color: var(--t-bg-fill, #fef0f0);
      color: var(--t-danger, #f56c6c);
    }
  }

  .msg-title-text {
    font-size: 28rpx;
    color: var(--t-text-main, #333);
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }

  .msg-time {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .msg-arrow {
    flex-shrink: 0;
    margin-left: 16rpx;
    font-size: 36rpx;
    color: var(--t-text-light, #c8c9cc);
  }

  .msg-empty {
    padding: 120rpx 0;
    font-size: 26rpx;
    color: var(--t-text-light, #c0c4cc);
    text-align: center;
  }

  .message-more {
    padding: 24rpx 0 8rpx;
    font-size: 24rpx;
    color: var(--t-text-light, #c0c4cc);
    text-align: center;
  }
}
</style>
