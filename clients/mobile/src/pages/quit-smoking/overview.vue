<script lang="ts" setup>
// 戒烟总览页（T1）：大数字已戒天数 + 节省金额/少吸支数 + 健康收益缩略 + 今日目标 + 复吸重置
// 数据写死见 data.ts，不对接后端；戒烟模块可分离（删目录 + 清清单）
import { computed, ref } from 'vue'
import { quitSmokingEntrances } from '@/quit-smoking'
import {
  quitSmokingData,
  resetSmokeFreeDays,
} from './data'

definePage({
  style: {
    navigationBarTitleText: '戒烟 · 总览',
  },
})

// 本地演示态：天数可重置（复吸），重启恢复初始 mock
const smokeFreeDays = ref(quitSmokingData.smokeFreeDays)

const savedCigs = computed(() => smokeFreeDays.value * quitSmokingData.beforeDailyCount)
const money = computed(() => Math.round(
  (smokeFreeDays.value * quitSmokingData.beforeDailyCount / quitSmokingData.packCount)
  * quitSmokingData.pricePerPack * 10,
) / 10)

/** 模块内其余入口（健康收益/冲动加油站/成就里程碑，总览之外的子页） */
const subEntrances = quitSmokingEntrances.filter(e => e.key !== 'qs-overview')

function goPage(target: string) {
  uni.navigateTo({ url: target })
}

function onRelapse() {
  uni.showModal({
    title: '复吸确认',
    content: '如果不小心吸了一口，别自责，重新开始就好。确定重置进度吗？',
    confirmColor: '#f56c6c',
    success: (res) => {
      if (!res.confirm)
        return
      smokeFreeDays.value = resetSmokeFreeDays
      uni.showToast({ title: '已重置，重新出发', icon: 'none' })
    },
  })
}
</script>

<template>
  <view class="qs-page">
    <!-- 品牌渐变头 + 大数字 -->
    <view class="qs-hero">
      <view class="qs-hero-label">
        你已经坚持
      </view>
      <view class="qs-hero-number">
        {{ smokeFreeDays }}<text class="qs-hero-unit">天</text>
      </view>
      <view class="qs-hero-tip">
        {{ smokeFreeDays === 0 ? '从今天重新开始，每一步都算数' : '远离香烟的每一天都很了不起' }}
      </view>
    </view>

    <!-- 数据卡 2×2 -->
    <view class="qs-group">
      <view class="grid grid-cols-2 gap-3">
        <view class="qs-stat">
          <view class="qs-stat-value is-success">
            {{ savedCigs.toLocaleString() }}
          </view>
          <view class="qs-stat-label">
            已少吸（支）
          </view>
        </view>
        <view class="qs-stat">
          <view class="qs-stat-value is-warning">
            ￥{{ money }}
          </view>
          <view class="qs-stat-label">
            已节省
          </view>
        </view>
      </view>
    </view>

    <!-- 今日小目标 -->
    <view class="qs-group">
      <view class="qs-section-title">
        今日小目标
      </view>
      <view class="qs-goal">
        <view class="qs-goal-emoji">
          🎯
        </view>
        <view class="qs-goal-text">
          {{ quitSmokingData.todayGoal }}
        </view>
      </view>
    </view>

    <!-- 模块导览（总览之外的子页入口） -->
    <view class="qs-group">
      <view class="qs-section-title">
        戒烟助手
      </view>
      <view class="qs-nav">
        <view
          v-for="entry in subEntrances"
          :key="entry.key"
          class="qs-nav-item"
          @click="goPage(entry.target)"
        >
          <view class="qs-nav-icon" :class="entry.icon" />
          <view class="qs-nav-title">
            {{ entry.title }}
          </view>
          <view class="qs-nav-desc">
            {{ entry.desc }}
          </view>
        </view>
      </view>
    </view>

    <!-- 复吸重置 -->
    <wd-button
      round block
      variant="plain"
      type="danger"
      @click="onRelapse"
    >
      我今天复吸了（重新开始）
    </wd-button>

    <view class="qs-none-tip">
      戒烟模块可独立移除：删除 quit-smoking 目录 + 入口清单即可
    </view>
  </view>
</template>

<style lang="scss" scoped>
.qs-page {
  min-height: 100%;
  padding: 24rpx 24rpx 60rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

/* 渐变头 */
.qs-hero {
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 56rpx 40rpx 48rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));
  text-align: center;

  .qs-hero-label {
    font-size: 26rpx;
    color: #ffffffb3;
  }

  .qs-hero-number {
    margin-top: 16rpx;
    font-size: 96rpx;
    font-weight: 700;
    line-height: 1.1;
    color: #fff;

    .qs-hero-unit {
      margin-left: 8rpx;
      font-size: 32rpx;
      font-weight: 500;
      color: #ffffffa6;
    }
  }

  .qs-hero-tip {
    margin-top: 24rpx;
    font-size: 24rpx;
    color: #ffffff99;
  }
}

/* 数据卡 */
.qs-group {
  margin-top: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
}

.qs-stat {
  border-radius: 20rpx;
  padding: 28rpx 24rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .qs-stat-value {
    font-size: 44rpx;
    font-weight: 700;

    &.is-success {
      color: var(--t-success, #67c23a);
    }

    &.is-warning {
      color: var(--t-warning, #e6a23c);
    }
  }

  .qs-stat-label {
    margin-top: 8rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
  }
}

.qs-section-title {
  font-size: 30rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

/* 模块导览 2 列网格 */
.qs-nav {
  margin-top: 20rpx;
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20rpx;

  .qs-nav-item {
    display: flex;
    flex-direction: column;
    align-items: flex-start;
    border-radius: 20rpx;
    padding: 24rpx;
    background-color: var(--t-bg-fill, #f7f8fa);

    &.is-active,
    &:active {
      transform: scale(0.98);
      background-color: var(--t-bg-hover, #f2f3f5);
    }
  }

  .qs-nav-icon {
    width: 56rpx;
    height: 56rpx;
    border-radius: 16rpx;
    font-size: 32rpx;
    color: var(--t-text-invert, #fff);
    background-color: var(--t-brand, #1c1c1c);
  }

  .qs-nav-title {
    margin-top: 16rpx;
    font-size: 28rpx;
    font-weight: 600;
    color: var(--t-text-main, #333);
  }

  .qs-nav-desc {
    margin-top: 6rpx;
    font-size: 20rpx;
    color: var(--t-text-aux, #999);
  }
}

/* 今日目标 */
.qs-goal {
  margin-top: 20rpx;
  display: flex;
  align-items: center;
  border-radius: 16rpx;
  padding: 24rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .qs-goal-emoji {
    font-size: 44rpx;
  }

  .qs-goal-text {
    margin-left: 20rpx;
    font-size: 26rpx;
    color: var(--t-text-main, #333);
  }
}

/* 复吸提示 */
.qs-none-tip {
  margin-top: 40rpx;
  font-size: 20rpx;
  color: var(--t-text-light, #c0c4cc);
  text-align: center;
}
</style>
