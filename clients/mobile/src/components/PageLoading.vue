<script lang="ts" setup>
// 加载态组件（T3 视觉升级）：旋转 spinner + 呼吸文案，对齐视觉 token
defineOptions({
  name: 'PageLoading',
})

withDefaults(defineProps<{
  /** 加载文案 */
  text?: string
}>(), {
  text: '加载中…',
})
</script>

<template>
  <view class="page-loading">
    <view class="page-loading-spinner">
      <wd-loading
        size="36px"
        color="var(--t-brand, #1c1c1c)"
      />
    </view>
    <view class="page-loading-text">
      {{ text }}
    </view>
  </view>
</template>

<style lang="scss" scoped>
.page-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 120rpx 0;

  &-spinner {
    animation: pl-pulse 1.6s ease-in-out infinite;
  }

  &-text {
    margin-top: 24rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
    animation: pl-fade 1.6s ease-in-out infinite;
  }
}

@keyframes pl-pulse {
  0%,
  100% {
    opacity: 1;
    transform: scale(1);
  }

  50% {
    opacity: 0.72;
    transform: scale(0.94);
  }
}

@keyframes pl-fade {
  0%,
  100% {
    opacity: 1;
  }

  50% {
    opacity: 0.55;
  }
}
</style>
