<script lang="ts" setup>
// 冲动加油站（T3）：戒断冲动来袭时的应急卡片，点击展开应对步骤
// 数据写死见 data.ts；本地演示态记录"挺过去了"计数
import { ref } from 'vue'
import { cravingCards } from './data'

definePage({
  style: {
    navigationBarTitleText: '冲动加油站',
  },
})

const cards = ref(cravingCards.map(c => ({ ...c, opened: false, overcome: false })))

/** 展开/收起应对步骤 */
function toggleCard(key: string) {
  const card = cards.value.find(c => c.key === key)
  if (!card)
    return
  if (card.overcome)
    return
  card.opened = !card.opened
}

/** 标记"我挺过去了" */
function overcome(key: string) {
  const card = cards.value.find(c => c.key === key)
  if (!card)
    return
  card.overcome = true
  card.opened = false
  uni.showToast({ title: '太棒了，又战胜一次冲动！', icon: 'success' })
}
</script>

<template>
  <view class="qs-page">
    <view class="qs-hero">
      <view class="qs-hero-title">
        你现在想吸一口？
      </view>
      <view class="qs-hero-sub">
        冲动通常只持续 3~5 分钟。挑一个方法，陪自己渡过这一刻。
      </view>
    </view>

    <!-- 应急卡片 -->
    <view
      v-for="card in cards"
      :key="card.key"
      class="qs-card"
      :class="{ 'is-overcome': card.overcome }"
      @click="toggleCard(card.key)"
    >
      <view class="qs-card-head">
        <view class="qs-card-title">
          <text class="qs-card-emoji">{{ card.emoji }}</text>
          <text class="qs-card-name">{{ card.title }}</text>
        </view>
        <view v-if="card.overcome" class="qs-card-done">
          已战胜 ✓
        </view>
      </view>
      <view class="qs-card-desc">
        {{ card.desc }}
      </view>

      <!-- 展开步骤 -->
      <view v-if="card.opened" class="qs-steps">
        <view
          v-for="(step, i) in card.steps"
          :key="i"
          class="qs-step"
        >
          <text class="qs-step-index">{{ i + 1 }}</text>
          <text class="qs-step-text">{{ step }}</text>
        </view>
        <wd-button
          round block
          size="small"
          type="success"
          @click.stop="overcome(card.key)"
        >
          我挺过去了
        </wd-button>
      </view>
    </view>

    <view class="qs-tip">
      冲动是一阵风，不追它，它会自己过去。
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

.qs-card {
  margin-top: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 28rpx 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  &.is-overcome {
    border: 2rpx solid rgb(103 194 58 / 30%);
  }

  .qs-card-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .qs-card-title {
    display: flex;
    align-items: center;
  }

  .qs-card-emoji {
    font-size: 40rpx;
  }

  .qs-card-name {
    margin-left: 16rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }

  .qs-card-done {
    font-size: 22rpx;
    color: var(--t-success, #67c23a);
  }

  .qs-card-desc {
    margin-top: 12rpx;
    font-size: 24rpx;
    line-height: 1.6;
    color: var(--t-text-aux, #999);
  }

  .qs-steps {
    margin-top: 20rpx;
    border-radius: 16rpx;
    padding: 8rpx 24rpx 24rpx;
    background-color: var(--t-bg-fill, #f7f8fa);
  }

  .qs-step {
    margin-top: 16rpx;
    display: flex;
    align-items: center;
  }

  .qs-step-index {
    flex-shrink: 0;
    display: flex;
    align-items: center;
    justify-content: center;
    width: 36rpx;
    height: 36rpx;
    border-radius: 50%;
    font-size: 20rpx;
    color: #fff;
    background-color: var(--t-brand, #1c1c1c);
  }

  .qs-step-text {
    margin-left: 16rpx;
    font-size: 24rpx;
    color: var(--t-text-main, #333);
  }
}

.qs-tip {
  margin-top: 40rpx;
  font-size: 22rpx;
  color: var(--t-text-light, #c0c4cc);
  text-align: center;
}
</style>
