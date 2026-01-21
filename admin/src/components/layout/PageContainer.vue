<template>
  <div class="page-container">
    <!-- Breadcrumb Section -->
    <div class="page-header" v-if="breadcrumbs.length > 0">
      <el-breadcrumb separator="/">
        <el-breadcrumb-item :to="{ path: '/' }">
          <i class="iconfont icon-home"></i>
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

<script setup>
import { HomeFilled } from '@element-plus/icons-vue'

defineProps({
  breadcrumbs: {
    type: Array,
    default: () => []
  }
});
</script>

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
  /* 面包屑区域 */
  padding: 12px 20px 0 20px; /* 顶部留白 */
  flex-shrink: 0;
  
  /* 优化面包屑样式 */
  :deep(.el-breadcrumb) {
    font-size: 13px; /* 缩小字体 */
    
    .el-breadcrumb__item {
      display: inline-flex;
      align-items: center;
    }
    
    .icon-home {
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
    padding: 12px 20px 20px 20px; /* 内容区域留白 */
    display: flex;
    flex-direction: column;
    gap: 0px; /* 减小内容块之间的间距 */
  }
}
</style>
