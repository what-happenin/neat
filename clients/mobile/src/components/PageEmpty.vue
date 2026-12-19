<script lang="ts" setup>
// 空态组件（原型通用骨架，T4）
defineOptions({
  name: 'PageEmpty',
})

defineProps<{
  /** 主标题，如「暂无数据」 */
  title?: string
  /** 辅助说明，如「下拉刷新重试」 */
  description?: string
}>()
</script>

<template>
  <view class="page-empty">
    <wd-empty />
    <view v-if="title" class="page-empty-title">
      {{ title }}
    </view>
    <view v-if="description" class="page-empty-desc">
      {{ description }}
    </view>
    <view class="page-empty-slot">
      <slot />
    </view>
  </view>
</template>

<style lang="scss" scoped>
.page-empty {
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
    text-align: center;
    line-height: 1.6;
  }

  &-slot {
    margin-top: 32rpx;
  }
}
</style>
