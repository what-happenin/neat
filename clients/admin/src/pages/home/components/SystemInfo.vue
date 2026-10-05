<!--
  SystemInfo.vue
  功能：系统信息展示卡片。
  包含：
  - 显示用户登录信息 (IP, 时间)
  - 显示系统版本与环境信息
  - 响应式列表展示
-->
<script setup lang="ts">
import type { DashboardConfig, DashboardUser } from '../dashboard.vue'

withDefaults(defineProps<{
  user?: DashboardUser
  config?: DashboardConfig
}>(), {
  user: () => ({}),
  config: () => ({}),
})
</script>

<template>
  <el-card shadow="hover" class="system-info-card" :body-style="{ padding: '15px 20px', height: 'calc(100% - 45px)', overflow: 'auto' }">
    <template #header>
      <div class="card-header">
        <span>系统信息</span>
      </div>
    </template>
    <div class="info-content">
      <el-descriptions :column="1" border size="small">
        <el-descriptions-item label="登录IP">
          {{ user.lastIp || '192.168.1.10' }}
        </el-descriptions-item>
        <el-descriptions-item label="登录时间">
          {{ user.lastTime || '2025-01-19 09:30:00' }}
        </el-descriptions-item>
        <el-descriptions-item label="系统名称">
          {{ config.webName || 'Neat Admin' }}
        </el-descriptions-item>
        <el-descriptions-item label="系统版本">
          {{ config.webVersion || 'v1.0.0' }}
        </el-descriptions-item>
        <el-descriptions-item label="运行环境">
          .NET 8.0 / Win Server 2022
        </el-descriptions-item>
        <el-descriptions-item label="数据库">
          PostgreSQL 16.0
        </el-descriptions-item>
        <!-- <el-descriptions-item label="缓存服务">Redis 7.2 (Cluster)</el-descriptions-item> -->
        <el-descriptions-item label="磁盘使用">
          <el-progress :percentage="45" :stroke-width="15" :text-inside="true" />
        </el-descriptions-item>
      </el-descriptions>
    </div>
  </el-card>
</template>

<style scoped>
.system-info-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
:deep(.el-card__header) {
    padding: 10px 15px;
    border-bottom: 1px solid var(--el-border-color-light);
}
:deep(.el-card__body) {
    flex: 1;
}
</style>
