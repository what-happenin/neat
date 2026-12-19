<script lang="ts" setup>
// 错误态组件（T3 视觉升级）：图标 + 文案 + 重试按钮，对齐视觉 token
defineOptions({
  name: 'PageError',
})

withDefaults(defineProps<{
  title?: string
  description?: string
  /** 重试按钮文案 */
  retryText?: string
}>(), {
  title: '加载失败',
  description: '请检查网络后重试',
  retryText: '重新加载',
})

const emit = defineEmits<{
  (e: 'retry'): void
}>()
</script>

<template>
  <view class="page-error">
    <view class="page-error-art">
      <wd-empty
        icon="close-circle-fill"
        icon-size="72px"
      />
    </view>
    <view class="page-error-title">
      {{ title }}
    </view>
    <view class="page-error-desc">
      {{ description }}
    </view>
    <view class="page-error-btn">
      <wd-button
        size="small"
        round
        variant="plain"
        @click="emit('retry')"
      >
        {{ retryText }}
      </wd-button>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.page-error {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 120rpx 48rpx;

  &-art {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 160rpx;
    height: 160rpx;
    border-radius: 50%;
    background-color: rgb(245 108 108 / 10%);
  }

  &-title {
    margin-top: 32rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }

  &-desc {
    margin-top: 12rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
  }

  &-btn {
    margin-top: 40rpx;
  }
}
</style>
