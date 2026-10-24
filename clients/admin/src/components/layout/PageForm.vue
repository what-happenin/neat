<script setup lang="ts">
import type { VNode } from 'vue'

/** PageForm 属性 */
export interface PageFormProps {
  /** 卡片标题，为空则不渲染头部 */
  title?: string
  /** 纯净模式：去除卡片背景与内边距（用于弹窗或嵌套场景） */
  pure?: boolean
}

/** PageForm 插槽 */
export interface PageFormSlots {
  /** 表单主体 */
  default?: () => VNode[]
  /** 标题右侧附加内容（有内容时才渲染，与标题同行，常用于放提示/统计） */
  headerExtra?: () => VNode[]
  /** 底部操作区（有内容时才渲染） */
  footer?: () => VNode[]
}

withDefaults(defineProps<PageFormProps>(), {
  title: '',
  pure: false,
})

defineSlots<PageFormSlots>()
</script>

<template>
  <div class="page-form-container" :class="{ 'is-pure': pure }">
    <el-card shadow="never" class="form-card">
      <template v-if="title" #header>
        <div class="card-header">
          <span class="card-header__title">{{ title }}</span>
          <span v-if="$slots.headerExtra" class="card-header__extra">
            <slot name="headerExtra" />
          </span>
        </div>
      </template>

      <div class="form-body">
        <slot />
      </div>

      <div v-if="$slots.footer" class="form-footer">
        <slot name="footer" />
      </div>
    </el-card>
  </div>
</template>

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

  .card-header {
    display: flex;
    align-items: center;
    justify-content: flex-start;
    gap: 12px;

    &__extra {
      display: inline-flex;
      align-items: center;
    }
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
