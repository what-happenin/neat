<script lang="ts" setup>
// 空态组件（T3 视觉升级）：情感化插画 + 文案 + 操作插槽，对齐视觉 token
// 用法：<PageEmpty title="暂无数据" description="下拉刷新试试" icon="inbox"> <button/> </PageEmpty>
defineOptions({
  name: 'PageEmpty',
})

withDefaults(defineProps<{
  /** 主标题，如「暂无数据」 */
  title?: string
  /** 辅助说明，如「下拉刷新重试」 */
  description?: string
  /** 插画图标：inbox（收件箱）/ search（搜索）/ file（文档）/ wallet（钱包）/ chat（消息） */
  icon?: 'inbox' | 'search' | 'file' | 'wallet' | 'chat'
}>(), {
  icon: 'inbox',
})
</script>

<template>
  <view class="page-empty">
    <!-- 情感化插画（CSS 绘制圆底 + emoji 呼应，避免依赖图片资源） -->
    <view class="page-empty-art" :class="`is-${icon}`">
      <text class="page-empty-emoji">
        {{ icon === 'search' ? '🔍' : icon === 'file' ? '📄' : icon === 'wallet' ? '👛' : icon === 'chat' ? '💬' : '📥' }}
      </text>
    </view>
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

  // 插画圆底 + 表情，按 icon 换淡色底
  .page-empty-art {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 160rpx;
    height: 160rpx;
    border-radius: 50%;
    background-color: var(--t-bg-fill, #f7f8fa);

    &.is-search {
      background-color: rgb(230 162 60 / 10%);
    }

    &.is-file {
      background-color: rgb(28 28 28 / 6%);
    }

    &.is-wallet {
      background-color: rgb(103 194 58 / 10%);
    }

    &.is-chat {
      background-color: rgb(64 158 255 / 10%);
    }

    .page-empty-emoji {
      font-size: 72rpx;
    }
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
    text-align: center;
    line-height: 1.6;
  }

  &-slot {
    margin-top: 40rpx;
  }
}
</style>
