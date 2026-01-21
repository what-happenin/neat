<template>
  <div class="neat-toolbar">
    <!-- 1. 搜索区插槽 -->
    <div class="toolbar-search" v-if="$slots.search">
      <slot name="search" />
    </div>
    
    <!-- 2. 操作区插槽 (自动推向右侧) -->
    <div class="toolbar-actions" v-if="$slots.actions">
      <slot name="actions" />
    </div>
  </div>
</template>

<script setup>
// Toolbar 组件：用于列表页顶部的 搜索栏 + 操作按钮栏
</script>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.neat-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: flex-start; /* 顶部对齐 */
  flex-wrap: wrap; /* 允许换行 */
  gap: 12px; /* 减小间距，更紧凑 */
  row-gap: 12px; /* 换行后的行间距 */
  
  /* 使得搜索区可以占据剩余空间，但至少保留一定宽度 */
  .toolbar-search {
    flex: 1;
    min-width: 280px; /* 防止过窄 */
    display: flex;
    align-items: center;
    
    /* 搜索表单内部通常有 margin-bottom，这里可以抵消一部分 */
    :deep(.el-form-item) {
      margin-bottom: 0; /* 在 Toolbar 中默认去除底部间距，除非换行 */
    }
  }

  .toolbar-actions {
    display: flex;
    align-items: center;
    gap: 12px; /* 按钮间距 */
    flex-shrink: 0;
    margin-left: auto; /* 确保靠右 */
    padding-bottom: 2px; /* 微调对齐 */
  }
}
</style>
