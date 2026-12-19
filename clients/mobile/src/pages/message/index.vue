<script lang="ts" setup>
// 消息中心 · 原型占位页
// 完整功能（公告列表 + 详情 + 站内信）见任务清单 T7，本轮 T3 只建 tab 骨架
defineOptions({
  name: 'Message',
})
definePage({
  style: {
    navigationBarTitleText: '消息',
  },
})
</script>

<template>
  <view class="message-page">
    <PageEmpty
      title="消息中心建设中"
      description="公告与站内信列表将在后续版本呈现（T7）"
    />
  </view>
</template>

<style lang="scss" scoped>
.message-page {
  min-height: 100vh;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}
</style>
