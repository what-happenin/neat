<script setup lang="ts">
import type { VNode } from 'vue'
import type { RouteLocationRaw } from 'vue-router'
import { HomeFilled } from '@element-plus/icons-vue'

/** 面包屑项 */
export interface PageBreadcrumbItem {
  /** 显示文本 */
  title: string
  /** 可选的跳转地址（透传给 el-breadcrumb-item 的 to） */
  to?: RouteLocationRaw
}

/** PageContainer 属性 */
export interface PageContainerProps {
  /** 面包屑列表，为空则不渲染面包屑区域 */
  breadcrumbs?: PageBreadcrumbItem[]
}

/** PageContainer 插槽 */
export interface PageContainerSlots {
  /** 页面主体内容 */
  default?: () => VNode[]
}

withDefaults(defineProps<PageContainerProps>(), {
  breadcrumbs: () => [],
})

defineSlots<PageContainerSlots>()
</script>

<template>
  <div class="page-container">
    <!-- Breadcrumb Section -->
    <div v-if="breadcrumbs.length > 0" class="page-header">
      <el-breadcrumb separator="/">
        <el-breadcrumb-item :to="{ path: '/' }">
          <el-icon class="home-icon">
            <HomeFilled />
          </el-icon>
          <span>首页</span>
        </el-breadcrumb-item>
        <el-breadcrumb-item v-for="(item, index) in breadcrumbs" :key="index" :to="item.to">
          {{ item.title }}
        </el-breadcrumb-item>
      </el-breadcrumb>
    </div>

    <!-- Main Content -->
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
  /* 使用 padding 控制整体留白 */
  padding: 0; /* 移除外层 Padding，由内部控制以适应滚动条 */
  background-color: var(--el-bg-color-page); /* 页面背景色 */
  height: 100%; /* 占满高度 */
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
}

.page-header {
  /* 面包屑区域：sticky 固定 + 底部分隔线，避免向下滚动时与内容“贴太近” */
  padding: 10px 16px 12px 16px;
  flex-shrink: 0;
  position: sticky;
  top: 0;
  z-index: 10;
  background-color: var(--el-bg-color-page);
  border-bottom: 1px solid var(--el-border-color-lighter);
  box-shadow: 0 1px 3px 0 rgba(0, 0, 0, 0.03);
  margin-bottom: 6px;

  /* 优化面包屑样式 */
  :deep(.el-breadcrumb) {
    font-size: 13px; /* 缩小字体 */

    .el-breadcrumb__item {
      display: inline-flex;
      align-items: center;
    }

    .home-icon {
      margin-right: 4px;
      vertical-align: middle; /* 调整对齐方式 */
      position: relative;
      top: -1px; /* 微调位置 */
      font-size: 14px; /* 确保图标大小可见 */
    }
  }
}

.page-content {
  flex: 1;
  overflow: hidden; /* 确保滚动条在区域内 */
  width: 100%;

  .page-content-inner {
    padding: 10px 16px 16px 16px; /* 内容区域留白（收紧） */
    display: flex;
    flex-direction: column;
    gap: 0px; /* 减小内容块之间的间距 */

    /* 搜索区吸顶：长列表滚动时搜索卡片固定在顶部，便于随时调整筛选条件 */
    /* 搜索卡片来自插槽（父页面），需 :deep 穿透组件边界才能命中（problem #5） */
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
