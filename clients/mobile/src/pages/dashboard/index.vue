<script lang="ts" setup>
// 工作台数据看板 · 原型页：统计卡片 + 环形完成率 + 周趋势 + 快捷入口 + 二维码演示
// 数据写死见 data.ts，不对接后端
import { useUserStore } from '@/store/user'
import type { IDashEntry, IFeedItem } from './data'
import dayjs from 'dayjs'
import {
  completeRate,
  dashEntries,
  demoQrText,
  feedList,
  statCards,
  todoList,
  todoStatusLabel,
  weekTrend,
} from './data'

definePage({
  style: {
    navigationBarTitleText: '工作台',
  },
})

const userStore = useUserStore()

const greeting = computed(() => {
  // pinia 2.0.36 的 $state 在编辑器 tsserver 下会把 state ref 误判为嵌套 ref（vue-tsc 正常）
  const nickname = (userStore.$state.userInfo as unknown as { nickname?: string })?.nickname
  return nickname ? `你好，${nickname}` : '你好，访客'
})

const today = ref(dayjs().format('M 月 D 日'))
const feed = ref<IFeedItem[]>([...feedList])

// ---- 二维码弹窗 ----
const showQr = ref(false)

function goEntry(entry: IDashEntry) {
  if (entry.key === 'qrcode') {
    showQr.value = true
    return
  }
  if (entry.target) {
    if (entry.isTab)
      uni.switchTab({ url: entry.target })
    else
      uni.navigateTo({ url: entry.target })
  }
}

function goTodo() {
  uni.navigateTo({ url: '/pages/task/list' })
}

/** 最新动态：有关联公告进详情，否则提示 */
function goFeed(item: IFeedItem) {
  if (item.annId) {
    uni.navigateTo({ url: `/pages/message/detail?id=${item.annId}` })
  }
  else {
    uni.showToast({ title: '详情即将开放', icon: 'none' })
  }
}
</script>

<template>
  <view class="workbench-page">
    <!-- 问候头（自首页迁入整合） -->
    <view class="wb-hero">
      <view class="wb-hero-title">
        {{ greeting }}
      </view>
      <view class="wb-hero-sub">
        {{ today }} · 高效 · 有序 · 简而不凡
      </view>
    </view>

    <!-- 统计卡片 2×2 -->
    <view class="wb-group grid grid-cols-2 gap-3">
      <view
        v-for="card in statCards"
        :key="card.key"
        class="wb-stat"
      >
        <view class="wb-stat-value" :class="`is-${card.type}`">
          {{ card.value }}
        </view>
        <view class="wb-stat-label">
          {{ card.label }}
        </view>
      </view>
    </view>

    <!-- 今日完成率 + 本周趋势 -->
    <view class="wb-group">
      <view class="wb-row">
        <view class="wb-block">
          <view class="wb-section-title">
            今日任务完成率
          </view>
          <view class="mt-4 flex justify-center">
            <wd-circle
              :model-value="completeRate"
              :size="132"
              color="#1c1c1c"
              layer-color="#f2f3f5"
              :stroke-width="12"
            >
              <text class="wb-rate-text">{{ completeRate }}%</text>
            </wd-circle>
          </view>
        </view>

        <view class="wb-block wb-trend">
          <view class="wb-section-title">
            本周趋势
          </view>
          <view class="wb-trend-chart">
            <view
              v-for="(day, i) in weekTrend"
              :key="day.label"
              class="wb-trend-col"
            >
              <view class="wb-trend-bars">
                <view
                  class="wb-trend-bar is-success"
                  :style="{ height: `${day.success * 4 + 8}rpx` }"
                />
                <view
                  class="wb-trend-bar is-fail"
                  :style="{ height: `${day.fail * 10 + 4}rpx` }"
                />
              </view>
              <view class="wb-trend-label" :class="{ 'is-today': i === weekTrend.length - 1 }">
                {{ day.label }}
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="wb-footnote">
        今日 {{ today }}
      </view>
    </view>

    <!-- 快捷入口（note/12 T2：6 宫格，demo 项带示例角标） -->
    <view class="wb-group">
      <view class="wb-section-title">
        快捷入口
      </view>
      <view class="wb-entry-sub">
        示例业务 DEMO
      </view>
      <view class="wb-entries">
        <view
          v-for="entry in dashEntries"
          :key="entry.key"
          class="wb-entry"
          @click="goEntry(entry)"
        >
          <view class="wb-entry-icon" :class="entry.icon" />
          <view v-if="entry.demo" class="wb-entry-demo">
            DEMO
          </view>
          <view class="wb-entry-title">
            {{ entry.title }}
          </view>
          <view class="wb-entry-desc">
            {{ entry.desc }}
          </view>
        </view>
      </view>
    </view>

    <!-- 待办/最近更新 -->
    <view class="wb-group">
      <view class="wb-section-title">
        待办与最近更新
      </view>
      <view
        v-for="item in todoList"
        :key="item.id"
        class="wb-todo"
        @click="goTodo"
      >
        <view class="wb-todo-title">
          {{ item.title }}
        </view>
        <view class="wb-todo-meta">
          <text class="wb-todo-time">{{ item.time }}</text>
          <text class="wb-todo-status" :class="`is-${item.status}`">
            {{ todoStatusLabel[item.status] }}
          </text>
        </view>
      </view>
    </view>

    <!-- 平台最新动态（自首页迁入整合） -->
    <view class="wb-group">
      <view class="wb-section-title">
        最新动态
      </view>
      <view
        v-for="item in feed"
        :key="item.id"
        class="wb-feed"
        @click="goFeed(item)"
      >
        <view class="wb-feed-title">
          {{ item.title }}
        </view>
        <view class="wb-feed-meta">
          <text class="wb-feed-source">{{ item.source }}</text>
          <text class="wb-feed-time">{{ item.time }}</text>
        </view>
      </view>
    </view>

    <!-- 二维码演示 -->
    <wd-popup
      v-model="showQr"
      position="center"
      round
      custom-style="padding: 48rpx 64rpx;"
    >
      <view class="wb-qr-title">
        演示二维码
      </view>
      <view class="wb-qr-body">
        <wd-qr-code
          :text="demoQrText"
          :size="200"
          color-dark="#1c1c1c"
        />
      </view>
      <view class="wb-qr-desc">
        {{ demoQrText }}
      </view>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.workbench-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

/* 问候头（自首页迁入） */
.wb-hero {
  margin-bottom: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 40rpx 36rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));

  .wb-hero-title {
    font-size: 36rpx;
    font-weight: 600;
    color: #fff;
  }

  .wb-hero-sub {
    margin-top: 12rpx;
    font-size: 24rpx;
    color: #ffffffb3;
  }
}

.wb-group {
  margin-bottom: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
}

.wb-section-title {
  font-size: 30rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

.wb-entry-sub {
  margin-top: 6rpx;
  font-size: 22rpx;
  color: var(--t-text-light, #bbb);
}

/* ---- 统计卡片 ---- */
.wb-stat {
  border-radius: 20rpx;
  padding: 32rpx 28rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .wb-stat-value {
    font-size: 52rpx;
    font-weight: 700;
    line-height: 1.2;

    &.is-success {
      color: var(--t-success, #67c23a);
    }

    &.is-warning {
      color: var(--t-warning, #e6a23c);
    }

    &.is-danger {
      color: var(--t-danger, #f56c6c);
    }

    &.is-info {
      color: var(--t-text-main, #1c1c1c);
    }
  }

  .wb-stat-label {
    margin-top: 8rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
  }
}

/* ---- 完成率 + 趋势 ---- */
.wb-row {
  display: flex;
  gap: 32rpx;
}

.wb-block {
  flex: 1;
  min-width: 0;
}

.wb-rate-text {
  font-size: 34rpx;
  font-weight: 700;
  color: var(--t-text-main, #1c1c1c);
}

.wb-trend-chart {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  height: 180rpx;
  margin-top: 16rpx;
}

.wb-trend-col {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: flex-end;
  flex: 1;
}

.wb-trend-bars {
  display: flex;
  align-items: flex-end;
  gap: 6rpx;
}

.wb-trend-bar {
  width: 12rpx;
  border-radius: 6rpx 6rpx 0 0;

  &.is-success {
    background-color: var(--t-success, #67c23a);
  }

  &.is-fail {
    background-color: var(--t-danger, #f56c6c);
  }
}

.wb-trend-label {
  margin-top: 10rpx;
  font-size: 20rpx;
  color: var(--t-text-aux, #999);

  &.is-today {
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }
}

.wb-footnote {
  margin-top: 20rpx;
  font-size: 22rpx;
  color: var(--t-text-light, #c0c4cc);
  text-align: center;
}

/* ---- 快捷入口 ---- */
.wb-entries {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20rpx;
  margin-top: 24rpx;
}

.wb-entry {
  position: relative;
  border-radius: 20rpx;
  padding: 28rpx 16rpx;
  background-color: var(--t-bg-fill, #f7f8fa);
  text-align: center;

  .wb-entry-icon {
    font-size: 44rpx;
    color: var(--t-brand, #1c1c1c);
  }

  .wb-entry-demo {
    position: absolute;
    top: 12rpx;
    right: 12rpx;
    padding: 2rpx 10rpx;
    border-radius: 8rpx;
    font-size: 18rpx;
    color: var(--t-text-sub, #1c1c1c);
    background-color: rgb(28 28 28 / 8%);
  }

  .wb-entry-title {
    margin-top: 12rpx;
    font-size: 28rpx;
    font-weight: 500;
    color: var(--t-text-main, #333);
  }

  .wb-entry-desc {
    margin-top: 4rpx;
    font-size: 20rpx;
    color: var(--t-text-aux, #999);
  }
}

/* ---- 待办 ---- */
.wb-todo {
  margin-top: 24rpx;
  padding-bottom: 24rpx;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-of-type {
    border-bottom: none;
  }

  .wb-todo-title {
    font-size: 28rpx;
    line-height: 1.6;
    color: var(--t-text-main, #333);
  }

  .wb-todo-meta {
    margin-top: 8rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .wb-todo-status {
    padding: 2rpx 12rpx;
    border-radius: 6rpx;

    &.is-pending {
      background-color: var(--t-bg-hover, #f4f4f5);
      color: var(--t-info, #909399);
    }

    &.is-running {
      background-color: var(--t-bg-fill, #fdf6ec);
      color: var(--t-warning, #e6a23c);
    }

    &.is-success {
      background-color: var(--t-bg-fill, #f0f9eb);
      color: var(--t-success, #67c23a);
    }

    &.is-failed {
      background-color: var(--t-bg-fill, #fef0f0);
      color: var(--t-danger, #f56c6c);
    }
  }
}

/* ---- 平台最新动态（自首页迁入） ---- */
.wb-feed {
  margin-top: 24rpx;
  padding-bottom: 24rpx;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-of-type {
    border-bottom: none;
  }

  .wb-feed-title {
    font-size: 28rpx;
    line-height: 1.6;
    color: var(--t-text-main, #333);
  }

  .wb-feed-meta {
    margin-top: 8rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .wb-feed-source {
    color: var(--t-brand, #1c1c1c);
  }
}

/* ---- 二维码 ---- */
.wb-qr-title {
  font-size: 32rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
  text-align: center;
}

.wb-qr-body {
  margin-top: 32rpx;
  display: flex;
  justify-content: center;
}

.wb-qr-desc {
  margin-top: 24rpx;
  max-width: 480rpx;
  font-size: 20rpx;
  color: var(--t-text-aux, #999);
  text-align: center;
  word-break: break-all;
}
</style>
