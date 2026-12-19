<script lang="ts" setup>
// 图表示例页 · 原型：wot-ui 图表族 + CSS 自绘（统计卡 / 环形 / 进度条 / 柱状 / 迷你折线）
// 数据写死见 data.ts，不对接后端；不引入 ECharts，保持底座轻量
import {
  chartProgress,
  chartStats,
  linePoints,
  ringRate,
  weekBars,
} from './data'

definePage({
  style: {
    navigationBarTitleText: '图表示例',
  },
})

/** 柱状图最高值（归一化用） */
const barMax = Math.max(...weekBars.flatMap(d => [d.success, d.fail])) || 1

/** 迷你折线的 SVG 路径（viewBox 100x60，7 点均匀分布） */
const linePath = computed(() => {
  const w = 100
  const h = 60
  const pad = 8
  const inner = 44
  const ma = Math.max(...linePoints.map(p => p.value)) || 1
  const points = linePoints.map((p, i) => {
    const x = pad + (i / (linePoints.length - 1)) * (w - pad * 2)
    const y = h - pad - (p.value / ma) * inner
    return [x, y]
  })
  return points.map(([x, y], i) => `${i === 0 ? 'M' : 'L'}${x.toFixed(1)},${y.toFixed(1)}`).join(' ')
})
</script>

<template>
  <view class="chart-page">
    <!-- 统计卡 2×2 -->
    <view class="ch-group">
      <view class="ch-section-title">
        数据统计
      </view>
      <view class="grid grid-cols-2 mt-4 gap-3">
        <view
          v-for="card in chartStats"
          :key="card.key"
          class="ch-stat"
        >
          <view class="ch-stat-value" :class="`is-${card.type}`">
            {{ card.value.toLocaleString() }}<text class="ch-stat-unit">{{ card.unit }}</text>
          </view>
          <view class="ch-stat-label">
            {{ card.label }}
          </view>
        </view>
      </view>
    </view>

    <!-- 环形完成率 -->
    <view class="ch-group">
      <view class="ch-section-title">
        任务完成率
      </view>
      <view class="ch-ring-wrap">
        <wd-circle
          :model-value="ringRate"
          :size="160"
          color="#1c1c1c"
          layer-color="#f2f3f5"
          :stroke-width="14"
        >
          <text class="ch-ring-text">{{ ringRate }}%</text>
        </wd-circle>
      </view>
    </view>

    <!-- 数据进度 -->
    <view class="ch-group">
      <view class="ch-section-title">
        维度评分
      </view>
      <view
        v-for="item in chartProgress"
        :key="item.key"
        class="ch-progress"
      >
        <view class="ch-progress-head">
          <text class="ch-progress-label">{{ item.label }}</text>
          <text class="ch-progress-value" :class="`is-${item.status}`">{{ item.percent }}%</text>
        </view>
        <wd-progress
          :percentage="item.percent"
          :color="item.status === 'success' ? '#67c23a' : item.status === 'warning' ? '#e6a23c' : item.status === 'danger' ? '#f56c6c' : '#1c1c1c'"
          stroke-width="10"
          round
        />
      </view>
    </view>

    <!-- 自绘柱状图（双系列） -->
    <view class="ch-group">
      <view class="ch-section-title">
        本周趋势（成功 / 失败）
      </view>
      <view class="ch-bars">
        <view
          v-for="day in weekBars"
          :key="day.label"
          class="ch-bar-col"
        >
          <view class="ch-bar-inner">
            <view
              class="ch-bar is-success"
              :style="{ height: `${(day.success / barMax) * 90 + 6}rpx` }"
            />
            <view
              class="ch-bar is-fail"
              :style="{ height: `${(day.fail / barMax) * 70 + 4}rpx` }"
            />
          </view>
          <view class="ch-bar-label">
            {{ day.label }}
          </view>
        </view>
      </view>
      <view class="ch-legend">
        <view class="ch-legend-item">
          <view class="ch-legend-dot is-success" />
          成功
        </view>
        <view class="ch-legend-item">
          <view class="ch-legend-dot is-fail" />
          失败
        </view>
      </view>
    </view>

    <!-- 迷你折线（SVG 轻量自绘） -->
    <view class="ch-group">
      <view class="ch-section-title">
        访问趋势
      </view>
      <view class="ch-line-wrap">
        <svg
          class="ch-line-svg"
          viewBox="0 0 100 60"
          preserveAspectRatio="none"
        >
          <path
            :d="linePath"
            fill="none"
            stroke="#1c1c1c"
            stroke-width="1.6"
            stroke-linecap="round"
            stroke-linejoin="round"
          />
        </svg>
        <view class="ch-line-labels">
          <text
            v-for="p in linePoints"
            :key="`l-${p.label}`"
            class="ch-line-label"
          >
            {{ p.label }}
          </text>
        </view>
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.chart-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.ch-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
}

.ch-section-title {
  font-size: 30rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

/* ---- 统计卡 ---- */
.ch-stat {
  border-radius: 20rpx;
  padding: 28rpx 24rpx;
  background-color: var(--t-bg-fill, #f7f8fa);

  .ch-stat-value {
    font-size: 44rpx;
    font-weight: 700;
    line-height: 1.2;

    &.is-info {
      color: var(--t-text-main, #1c1c1c);
    }

    &.is-success {
      color: var(--t-success, #67c23a);
    }

    &.is-warning {
      color: var(--t-warning, #e6a23c);
    }

    &.is-danger {
      color: var(--t-danger, #f56c6c);
    }
  }

  .ch-stat-unit {
    margin-left: 4rpx;
    font-size: 22rpx;
    font-weight: 400;
    color: var(--t-text-aux, #999);
  }

  .ch-stat-label {
    margin-top: 8rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
  }
}

/* ---- 环形 ---- */
.ch-ring-wrap {
  margin-top: 24rpx;
  display: flex;
  justify-content: center;
}

.ch-ring-text {
  font-size: 36rpx;
  font-weight: 700;
  color: var(--t-text-main, #1c1c1c);
}

/* ---- 进度 ---- */
.ch-progress {
  margin-top: 24rpx;

  .ch-progress-head {
    margin-bottom: 12rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .ch-progress-label {
    font-size: 26rpx;
    color: var(--t-text-main, #333);
  }

  .ch-progress-value {
    font-size: 26rpx;
    font-weight: 600;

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
}

/* ---- 柱状 ---- */
.ch-bars {
  margin-top: 24rpx;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  height: 220rpx;
}

.ch-bar-col {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: flex-end;
  flex: 1;
}

.ch-bar-inner {
  display: flex;
  align-items: flex-end;
  gap: 8rpx;
}

.ch-bar {
  width: 16rpx;
  border-radius: 8rpx 8rpx 0 0;

  &.is-success {
    background-color: var(--t-success, #67c23a);
  }

  &.is-fail {
    background-color: var(--t-danger, #f56c6c);
  }
}

.ch-bar-label {
  margin-top: 10rpx;
  font-size: 20rpx;
  color: var(--t-text-aux, #999);
}

.ch-legend {
  margin-top: 20rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 32rpx;
  font-size: 22rpx;
  color: var(--t-text-sub, #666);

  .ch-legend-item {
    display: flex;
    align-items: center;
    gap: 8rpx;
  }

  .ch-legend-dot {
    width: 16rpx;
    height: 16rpx;
    border-radius: 4rpx;

    &.is-success {
      background-color: var(--t-success, #67c23a);
    }

    &.is-fail {
      background-color: var(--t-danger, #f56c6c);
    }
  }
}

/* ---- 迷你折线 ---- */
.ch-line-wrap {
  margin-top: 24rpx;
}

.ch-line-svg {
  width: 100%;
  height: 180rpx;
}

.ch-line-labels {
  margin-top: 8rpx;
  display: flex;
  justify-content: space-between;

  .ch-line-label {
    font-size: 20rpx;
    color: var(--t-text-aux, #999);
  }
}
</style>
