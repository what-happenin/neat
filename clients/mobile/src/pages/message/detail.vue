<script lang="ts" setup>
// 公告详情 · 原型页：按 id 从消息中心公告数据中读取（写死，不对接后端）
import type { IAnnouncement } from './data'
import { announcements } from './data'

definePage({
  style: {
    navigationBarTitleText: '公告详情',
  },
})

const ann = ref<IAnnouncement | null>(null)

onLoad((query?: Record<string, string>) => {
  const id = Number(query?.id)
  ann.value = announcements.find(item => item.id === id) ?? null
})

const paragraphs = computed(() => ann.value?.content.split('\n').filter(Boolean) ?? [])
</script>

<template>
  <view class="detail-page">
    <template v-if="ann">
      <view class="detail-header">
        <view class="detail-title-row">
          <view v-if="ann.isTop" class="detail-top">
            置顶
          </view>
          <text class="detail-title">{{ ann.title }}</text>
        </view>
        <view class="detail-meta">
          <text>{{ ann.source }}</text>
          <text class="detail-time">{{ ann.publishTime }}</text>
        </view>
      </view>

      <view class="detail-body">
        <view v-for="(p, i) in paragraphs" :key="i" class="detail-para">
          {{ p }}
        </view>
      </view>
    </template>

    <PageEmpty
      v-else
      title="公告不存在"
      description="该公告可能已被撤回或链接有误"
    />
  </view>
</template>

<style lang="scss" scoped>
.detail-page {
  min-height: 100%;
  background-color: var(--t-bg-card, #fff);
}

.detail-header {
  padding: 40rpx 40rpx 32rpx;
  border-bottom: 16rpx solid #f7f8fa;
}

.detail-title-row {
  display: flex;
  align-items: flex-start;
}

.detail-top {
  flex-shrink: 0;
  margin: 6rpx 12rpx 0 0;
  padding: 2rpx 12rpx;
  border-radius: 8rpx;
  background-color: var(--t-danger, #f56c6c);
  font-size: 20rpx;
  color: var(--t-text-invert, #fff);
}

.detail-title {
  flex: 1;
  font-size: 36rpx;
  font-weight: 600;
  line-height: 1.5;
  color: var(--t-text-main, #1c1c1c);
}

.detail-meta {
  margin-top: 20rpx;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
}

.detail-time {
  margin-left: 24rpx;
}

.detail-body {
  padding: 32rpx 40rpx;

  .detail-para {
    margin-bottom: 24rpx;
    font-size: 30rpx;
    line-height: 1.8;
    color: var(--t-text-main, #333);
  }
}
</style>
