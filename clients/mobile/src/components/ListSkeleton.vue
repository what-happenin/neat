<script lang="ts" setup>
// 列表骨架屏（原型通用组件，T8）：自绘灰色占位块 + 呼吸动画，不依赖第三方
// 用法：首次加载时 <ListSkeleton :rows="5" />，数据到位后切回真实列表
defineOptions({
  name: 'ListSkeleton',
})

withDefaults(defineProps<{
  /** 骨架行数 */
  rows?: number
  /** 是否渲染左侧头像圆块 */
  avatar?: boolean
}>(), {
  rows: 5,
  avatar: false,
})
</script>

<template>
  <view class="list-skeleton">
    <view
      v-for="i in rows"
      :key="i"
      class="ls-item"
    >
      <view v-if="avatar" class="ls-avatar" />
      <view class="ls-body">
        <view class="ls-line is-title" />
        <view class="ls-line is-sub" />
        <view class="ls-line is-sub is-short" />
      </view>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.list-skeleton {
  padding: 24rpx;
}

.ls-item {
  display: flex;
  align-items: center;
  margin-bottom: 20rpx;
  border-radius: 20rpx;
  padding: 28rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 16rpx rgb(0 0 0 / 4%));

  .ls-avatar {
    flex-shrink: 0;
    width: 88rpx;
    height: 88rpx;
    margin-right: 24rpx;
    border-radius: 50%;
    background-color: #f0f2f5;
  }

  .ls-body {
    flex: 1;
    min-width: 0;
  }

  .ls-line {
    height: 32rpx;
    border-radius: 8rpx;
    background: linear-gradient(90deg, #f0f2f5 25%, #e4e7ed 37%, #f0f2f5 63%);
    background-size: 400% 100%;
    animation: ls-shimmer 1.4s ease infinite;

    &.is-title {
      width: 60%;
      height: 36rpx;
    }

    &.is-sub {
      margin-top: 16rpx;
      width: 100%;
      height: 24rpx;
    }

    &.is-short {
      width: 45%;
    }
  }
}

@keyframes ls-shimmer {
  0% {
    background-position: 100% 50%;
  }

  100% {
    background-position: 0 50%;
  }
}
</style>
