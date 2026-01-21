<template>
  <div class="page-form-container" :class="{ 'is-pure': pure }">
    <el-card shadow="never" class="form-card">
      <template #header v-if="title">
        <div class="card-header">
          <span>{{ title }}</span>
        </div>
      </template>
      
      <div class="form-body">
        <slot />
      </div>

      <div class="form-footer" v-if="$slots.footer">
        <slot name="footer" />
      </div>
    </el-card>
  </div>
</template>

<script setup>
defineProps({
  title: {
    type: String,
    default: ''
  },
  pure: {
    type: Boolean,
    default: false
  }
});
</script>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.page-form-container {
  /* 作为一个子容器，不需要额外的 margin/padding，由父级 PageContainer 控制 */
  width: 100%;

  .form-card {
    border: none; /* 移除默认边框，使用扁平化设计或阴影 */
    /* 如果需要阴影，可以添加 class="is-always-shadow" */
    
    :deep(.el-card__body) {
      padding: var(--app-padding);
    }
  }

  /* 纯净模式：去除卡片背景和内边距，用于弹窗或嵌套场景 */
  &.is-pure {
    .form-card {
      background: transparent;
      border: none;
      box-shadow: none;

      :deep(.el-card__body) {
        padding: 0;
      }
      
      :deep(.el-card__header) {
        padding: 0 0 16px 0;
        border-bottom: none;
      }
    }
    
    .form-footer {
      border-top: none;
      padding-top: 0;
      margin-top: 16px;
    }
  }

  .form-body {
    /* 表单内容区 */
  }

  .form-footer {
    margin-top: 20px;
    padding-top: 20px;
    border-top: 1px solid var(--el-border-color-light);
    display: flex;
    justify-content: flex-end; /* 按钮靠右 */
    gap: 12px;
  }
}
</style>
