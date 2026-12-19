<script lang="ts" setup>
// 错误态组件（原型通用骨架，T4）
defineOptions({
  name: 'PageError',
})

withDefaults(defineProps<{
  title?: string
  description?: string
}>(), {
  title: '加载失败',
  description: '请检查网络后重试',
})

const emit = defineEmits<{
  (e: 'retry'): void
}>()
</script>

<template>
  <view class="page-error">
    <wd-empty
      icon="close-circle-fill"
      icon-size="72px"
    />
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
        重新加载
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

  &-title {
    margin-top: 24rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--wot-text-color, #1c1c1c);
  }

  &-desc {
    margin-top: 12rpx;
    font-size: 24rpx;
    color: var(--wot-text-color-2, #999);
  }

  &-btn {
    margin-top: 40rpx;
  }
}
</style>
