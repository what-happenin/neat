<!--
  UpdateLog.vue
  功能：系统更新日志组件。
  包含：
  - 时间轴展示 (Timeline)
  - 版本号与更新内容
-->
<script setup lang="ts">
/**
 * 更新日志条目结构。
 * 当前页面为静态内容展示，此类型用于声明内容形状，便于后续接入接口时复用。
 */
export interface UpdateLogItem {
  time: string
  title: string
  desc: string
}
</script>

<template>
  <el-card shadow="hover" class="update-log-card" :body-style="{ padding: '10px 20px', height: 'calc(100% - 45px)' }">
    <template #header>
      <div class="card-header">
        <span>更新日志</span>
        <el-tag size="small" effect="plain">
          v1.0.0
        </el-tag>
      </div>
    </template>
    <el-scrollbar>
      <el-timeline style="padding-top: 10px;">
        <el-timeline-item timestamp="2023-10-27" placement="top" type="primary" :hollow="true">
          <h4>Dashboard 重构</h4>
          <p class="log-desc">
            优化首页布局，增加图表统计。
          </p>
        </el-timeline-item>
        <el-timeline-item timestamp="2023-10-20" placement="top" color="var(--el-color-warning)">
          <h4>用户管理模块</h4>
          <p class="log-desc">
            新增用户导入导出功能。
          </p>
        </el-timeline-item>
        <el-timeline-item timestamp="2023-10-15" placement="top" color="var(--el-color-success)">
          <h4>权限系统升级</h4>
          <p class="log-desc">
            支持按钮级权限控制。
          </p>
        </el-timeline-item>
        <el-timeline-item timestamp="2023-10-01" placement="top">
          <h4>系统初始化</h4>
          <p class="log-desc">
            项目基础架构搭建完成。
          </p>
        </el-timeline-item>
      </el-timeline>
    </el-scrollbar>
  </el-card>
</template>

<style scoped>
.update-log-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.log-desc {
  font-size: 13px;
  color: var(--el-text-color-secondary);
  margin-top: 4px;
}
:deep(.el-card__header) {
    padding: 10px 15px;
    border-bottom: 1px solid var(--el-border-color-light);
}
:deep(.el-card__body) {
    flex: 1;
    overflow: hidden;
}
</style>
