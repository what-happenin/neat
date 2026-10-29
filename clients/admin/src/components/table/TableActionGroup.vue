<script setup lang="ts">
/**
 * 表格操作列按钮组容器：统一按钮之间间距与水平对齐。
 * 列表页操作列（行内编辑、更多下拉等）直接复用本组件包一层，
 * 避免每个页面各自手写 margin / flex，样式全局一致。
 */
</script>

<template>
  <div class="table-action-group">
    <slot />
  </div>
</template>

<style scoped>
.table-action-group {
  display: inline-flex;
  align-items: center;
  gap: 8px;
}
</style>
