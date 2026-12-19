<script lang="ts" setup>
// 加载态组件（原型通用骨架，T4）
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
    <wd-loading
      size="36px"
      color="var(--wot-color-theme, #1c1c1c)"
    />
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

  &-text {
    margin-top: 20rpx;
    font-size: 24rpx;
    color: var(--wot-text-color-2, #999);
  }
}
</style>
