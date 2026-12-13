<script setup lang="ts">
import type { VNode } from 'vue'
import type { PageBreadcrumbItem } from '@/composables/useBreadcrumbs'
import { computed } from 'vue'
import { usePageBreadcrumbs } from '@/composables/useBreadcrumbs'

/** PageContainer 属性 */
export interface PageContainerProps {
  /**
   * 面包屑列表。
   * - 显式传入且非空时优先使用（逃生口：静态路由页面不在菜单树里，需手写层级）
   * - 未传入或为空时，自动从菜单树按当前路由 name（=菜单 code）回溯父链生成
   */
  breadcrumbs?: PageBreadcrumbItem[]
}

/** PageContainer 插槽 */
export interface PageContainerSlots {
  /** 页面主体内容 */
  default?: () => VNode[]
}

const props = withDefaults(defineProps<PageContainerProps>(), {
  breadcrumbs: () => [],
})

defineSlots<PageContainerSlots>()
const breadcrumbItems = computed(() => props.breadcrumbs)
usePageBreadcrumbs(breadcrumbItems)
</script>

<template>
  <div class="page-container">
    <div class="page-content">
      <el-scrollbar>
        <div class="page-content-inner">
          <slot />
        </div>
      </el-scrollbar>
    </div>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.page-container {
  padding: 0;
  background-color: var(--el-bg-color-page);
  height: 100%;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
}

.page-content {
  flex: 1;
  overflow: hidden;
  width: 100%;

  :deep(.el-scrollbar) {
    height: 100%;
  }

  :deep(.el-scrollbar__wrap) {
    overflow-x: hidden;
  }

  .page-content-inner {
    padding: 14px 16px 16px 16px;
    display: flex;
    flex-direction: column;
    gap: 0;
    min-height: 100%;

    :deep(.search-card) {
      position: sticky;
      top: 0;
      z-index: 9;
      background-color: var(--el-bg-color);
      box-shadow: 0 2px 6px 0 rgba(0, 0, 0, 0.06);
    }
  }
}
</style>
