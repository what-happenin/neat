<script setup lang="ts">
import type { VNode } from 'vue'
import type { RouteLocationRaw } from 'vue-router'
import type { MenuTreeItem } from '@/stores/permission'
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { usePermissionStore } from '@/stores/permission'

/** 面包屑项 */
export interface PageBreadcrumbItem {
  /** 显示文本 */
  title: string
  /** 可选的跳转地址（透传给 el-breadcrumb-item 的 to） */
  to?: RouteLocationRaw
}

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

const route = useRoute()
const permissionStore = usePermissionStore()

/**
 * 从菜单树按路由 name（=菜单 code）回溯父链，返回从根到命中节点的路径。
 * 命中失败返回空数组（页面不在菜单树中，如静态路由或隐藏子页面）。
 */
function findMenuPath(menus: MenuTreeItem[], code: string): PageBreadcrumbItem[] {
  for (const menu of menus) {
    if (menu.code === code) {
      return [{ title: menu.text || '', to: menu.routePath || undefined }]
    }
    if (menu.children?.length) {
      const sub = findMenuPath(menu.children, code)
      if (sub.length) {
        return [{ title: menu.text || '', to: menu.routePath || undefined }, ...sub]
      }
    }
  }
  return []
}

/** 最终渲染的面包屑：显式优先，否则自动生成 */
const finalBreadcrumbs = computed<PageBreadcrumbItem[]>(() => {
  if (props.breadcrumbs.length > 0)
    return props.breadcrumbs
  const routeName = String(route.name || '')
  if (!routeName)
    return []
  return findMenuPath(permissionStore.menuList, routeName)
})
</script>

<template>
  <div class="page-container">
    <div class="page-content">
      <el-scrollbar>
        <div class="page-content-inner">
          <!-- 面包屑：极简内联，无背景/无分隔线，直接在内容区顶部 -->
          <el-breadcrumb
            v-if="finalBreadcrumbs.length > 0"
            class="page-breadcrumb"
            separator="/"
          >
            <el-breadcrumb-item v-for="(item, index) in finalBreadcrumbs" :key="index" :to="item.to">
              {{ item.title }}
            </el-breadcrumb-item>
          </el-breadcrumb>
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

  .page-content-inner {
    padding: 14px 16px 16px 16px;
    display: flex;
    flex-direction: column;
    gap: 0px;

    /* 面包屑：极简内联，不占独立区域，只是一行淡色文字导航 */
    :deep(.page-breadcrumb) {
      margin-bottom: 14px;
      font-size: 13px;
      line-height: 20px;

      .el-breadcrumb__item {
        display: inline-flex;
        align-items: center;
      }

      /* 父级链接用次要色，不抢内容焦点 */
      .el-breadcrumb__inner {
        color: var(--el-text-color-secondary);
        font-weight: 400;
      }

      /* 分隔符更淡 */
      .el-breadcrumb__separator {
        color: var(--el-text-color-placeholder);
      }

      /* 当前页（最后一级）用主色加粗，快速定位 */
      .el-breadcrumb__item:last-child .el-breadcrumb__inner {
        color: var(--el-text-color-primary);
        font-weight: 500;
      }
    }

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
