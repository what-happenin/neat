<script lang="ts" setup>
// 成就里程碑（T4）：6 枚成就徽章墙，达成彩点亮，未达成置灰 + 剩余天数
// 数据写死见 data.ts；mock 天数 17 天 → 点亮 1天/2天/1周
import { milestones, quitSmokingData } from './data'

definePage({
  style: {
    navigationBarTitleText: '成就里程碑',
  },
})

const currentDays = quitSmokingData.smokeFreeDays

function isUnlocked(days: number) {
  return currentDays >= days
}

function remaining(days: number) {
  return Math.max(0, days - currentDays)
}
</script>

<template>
  <view class="qs-page">
    <view class="qs-hero">
      <view class="qs-hero-title">
        坚持，就是最好的勋章
      </view>
      <view class="qs-hero-sub">
        已坚持 {{ currentDays }} 天 · 达成 {{ milestones.filter(m => isUnlocked(m.days)).length }}/{{ milestones.length }}
      </view>
    </view>

    <!-- 徽章墙 2 列 -->
    <view class="grid grid-cols-2 mt-1 gap-3">
      <view
        v-for="m in milestones"
        :key="m.key"
        class="qs-badge"
        :class="{ 'is-locked': !isUnlocked(m.days) }"
      >
        <view class="qs-badge-emblem" :class="{ 'is-unlocked': isUnlocked(m.days) }">
          {{ m.emoji }}
        </view>
        <view class="qs-badge-title">
          {{ m.title }}
        </view>
        <view v-if="isUnlocked(m.days)" class="qs-badge-status is-done">
          已达成 ✓
        </view>
        <view v-else class="qs-badge-status">
          还需 {{ remaining(m.days) }} 天
        </view>
        <view class="qs-badge-desc">
          {{ m.desc }}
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

.qs-badge {
  margin-top: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx 24rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
  text-align: center;

  &.is-locked {
    opacity: 0.62;
  }

  .qs-badge-emblem {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 112rpx;
    height: 112rpx;
    margin: 0 auto;
    border-radius: 50%;
    font-size: 56rpx;
    background-color: var(--t-bg-fill, #f7f8fa);
    border: 4rpx solid var(--t-border, #f2f3f5);

    &.is-unlocked {
      background: radial-gradient(circle at 30% 30%, #fff8e1, #ffe6a8);
      border-color: #ffd04b;
      box-shadow: 0 4rpx 16rpx rgb(255 208 75 / 40%);
    }
  }

  .qs-badge-title {
    margin-top: 20rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }

  .qs-badge-status {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);

    &.is-done {
      font-weight: 600;
      color: var(--t-success, #67c23a);
    }
  }

  .qs-badge-desc {
    margin-top: 12rpx;
    font-size: 20rpx;
    line-height: 1.6;
    color: var(--t-text-aux, #999);
  }
}
</style>
