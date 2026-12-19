<script lang="ts" setup>
// 健康收益时间线（T2）：6 个恢复节点纵向时间轴，按累计戒烟时长点亮
// 数据写死见 data.ts；mock 天数 = 17 天 → 点亮前 3 个节点（20m/8h/2d）
import { healthNodes, quitSmokingData } from './data'

definePage({
  style: {
    navigationBarTitleText: '健康收益',
  },
})

/** 当前累计戒烟小时 = 天数 × 24（mock） */
const totalHours = quitSmokingData.smokeFreeDays * 24

/** 节点是否已达成 */
function isReached(hours: number) {
  return totalHours >= hours
}

/** 距当前最近的下一个节点（未达成中的第一个） */
const nextNode = healthNodes.find(n => !isReached(n.hours))
</script>

<template>
  <view class="qs-page">
    <view class="qs-hero">
      <view class="qs-hero-title">
        身体正在悄悄变好
      </view>
      <view class="qs-hero-sub">
        已坚持 {{ quitSmokingData.smokeFreeDays }} 天，{{ nextNode ? `下一个节点：${nextNode.after} ${nextNode.title}` : '全部恢复节点已达成 🎉' }}
      </view>
    </view>

    <!-- 时间轴 -->
    <view class="qs-group">
      <view
        v-for="(node, i) in healthNodes"
        :key="node.key"
        class="qs-node-row"
        :class="{ 'is-reached': isReached(node.hours) }"
      >
        <!-- 时间轴左列 -->
        <view class="qs-timeline">
          <view
            class="qs-dot"
            :class="{ 'is-reached': isReached(node.hours) }"
          />
          <view v-if="i !== healthNodes.length - 1" class="qs-line" />
        </view>
        <!-- 节点内容 -->
        <view class="qs-card" :class="{ 'is-reached': isReached(node.hours) }">
          <view class="qs-card-head">
            <text class="qs-card-time">{{ node.after }}</text>
            <text v-if="isReached(node.hours)" class="qs-card-badge">已达成</text>
            <text v-else class="qs-card-badge is-pending">待达成</text>
          </view>
          <view class="qs-card-title">
            {{ node.title }}
          </view>
          <view class="qs-card-desc">
            {{ node.desc }}
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.qs-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

.qs-hero {
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 44rpx 36rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));

  .qs-hero-title {
    font-size: 36rpx;
    font-weight: 600;
    color: #fff;
  }

  .qs-hero-sub {
    margin-top: 14rpx;
    font-size: 24rpx;
    line-height: 1.6;
    color: #ffffffb3;
  }
}

.qs-group {
  margin-top: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
}

/* 时间轴行 */
.qs-node-row {
  display: flex;

  &:last-child .qs-line {
    display: none;
  }

  .qs-timeline {
    flex-shrink: 0;
    display: flex;
    flex-direction: column;
    align-items: center;
    width: 48rpx;
  }

  .qs-dot {
    width: 28rpx;
    height: 28rpx;
    margin-top: 10rpx;
    border: 4rpx solid var(--t-border-strong, #dcdfe6);
    border-radius: 50%;
    background-color: var(--t-bg-card, #fff);

    &.is-reached {
      border-color: var(--t-success, #67c23a);
      background-color: var(--t-success, #67c23a);
    }
  }

  .qs-line {
    flex: 1;
    width: 4rpx;
    margin: 6rpx 0;
    background-color: var(--t-border, #f2f3f5);
  }

  .qs-card {
    flex: 1;
    min-width: 0;
    margin-left: 16rpx;
    margin-bottom: 24rpx;
    border-radius: 16rpx;
    padding: 24rpx;
    background-color: var(--t-bg-fill, #f7f8fa);

    &.is-reached {
      background-color: rgb(103 194 58 / 10%);
      border: 2rpx solid rgb(103 194 58 / 24%);
    }
  }

  .qs-card-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .qs-card-time {
    font-size: 22rpx;
    font-weight: 600;
    color: var(--t-brand, #1c1c1c);
  }

  .qs-card-badge {
    padding: 4rpx 14rpx;
    border-radius: 999rpx;
    font-size: 20rpx;
    color: #fff;
    background-color: var(--t-success, #67c23a);

    &.is-pending {
      color: var(--t-text-aux, #999);
      background-color: var(--t-bg-hover, #f2f3f5);
    }
  }

  .qs-card-title {
    margin-top: 12rpx;
    font-size: 28rpx;
    color: var(--t-text-main, #333);
  }

  .qs-card-desc {
    margin-top: 8rpx;
    font-size: 22rpx;
    line-height: 1.6;
    color: var(--t-text-aux, #999);
  }
}
</style>
