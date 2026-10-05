<script setup lang="ts">
import type { ChartPieDataItem } from '@/components/chart/ChartPie.vue'
import { ref } from 'vue'
import LogChart from './components/LogChart.vue'
import PieChart from './components/PieChart.vue'
import StatCard from './components/StatCard.vue'
import SystemInfo from './components/SystemInfo.vue'
import TrendChart from './components/TrendChart.vue'
import UpdateLog from './components/UpdateLog.vue'

/** 首页透传的用户信息（由 Home 布局经 router-view 传入，允许缺失） */
export interface DashboardUser {
  lastLoginTime?: string
  lastLoginIp?: string
  createdTime?: string
  lastIp?: string
  lastTime?: string
  avatar?: string
  userName?: string
}

/** 首页透传的站点配置（仅使用其中少量字段） */
export interface DashboardConfig {
  webName?: string
  webVersion?: string
}

// Props passed from router-view
withDefaults(defineProps<{
  user?: DashboardUser
  config?: DashboardConfig
}>(), {
  user: () => ({}),
  config: () => ({}),
})

// Mock Data
interface StatItem {
  title: string
  value: number
  unit: string
  icon: string
  color: string
}

// 使用 CSS 变量传递颜色，StatCard 组件需要支持 CSS 变量
const stats = ref<StatItem[]>([
  { title: '在线用户', value: 128, unit: '人', icon: 'UserFilled', color: 'var(--el-color-primary)' },
  { title: '用户总数', value: 3450, unit: '位', icon: 'User', color: 'var(--el-color-success)' },
  { title: '组织数量', value: 12, unit: '个', icon: 'OfficeBuilding', color: 'var(--el-color-warning)' },
  { title: '近7天操作', value: 2341, unit: '次', icon: 'Timer', color: 'var(--el-color-info)' },
])

const pieData = ref<ChartPieDataItem[]>([
  { value: 1048, name: 'Chrome' },
  { value: 735, name: 'Edge' },
  { value: 580, name: 'Firefox' },
  { value: 484, name: 'Safari' },
  { value: 300, name: 'Other' },
])
</script>

<template>
  <div class="dashboard-container">
    <!-- 顶部统计卡片 (Flex 0) -->
    <el-row :gutter="20" class="row-stats">
      <el-col
        v-for="(item, index) in stats"
        :key="index"
        :xs="24"
        :sm="12"
        :md="6"
        class="col-stat"
      >
        <StatCard
          :title="item.title"
          :value="item.value"
          :unit="item.unit"
          :icon="item.icon"
          :color="item.color"
        />
      </el-col>
    </el-row>

    <!-- 中部图表区域 (Flex 1) -->
    <el-row :gutter="20" class="row-charts">
      <el-col :xs="24" :lg="16" class="col-chart-left">
        <TrendChart title="访问趋势" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-chart-right">
        <PieChart title="用户分布" :data="pieData" />
      </el-col>
    </el-row>

    <!-- 底部区域 (Flex 1) -->
    <el-row :gutter="20" class="row-bottom">
      <el-col :xs="24" :lg="8" class="col-bottom">
        <LogChart title="系统健康度" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-bottom">
        <SystemInfo :user="user" :config="config" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-bottom">
        <UpdateLog />
      </el-col>
    </el-row>
  </div>
</template>

<style scoped lang="scss">
.dashboard-container {
  padding: 15px;
  height: 100%;
  display: flex;
  flex-direction: column;
  box-sizing: border-box;
  overflow: hidden; /* 禁止滚动 */
}

.row-stats {
  flex-shrink: 0;
  margin-bottom: 15px;
}

.row-charts {
  flex: 3; /* 占比大一点 */
  margin-bottom: 15px;
  min-height: 0; /* 允许 Flex 子项收缩 */
}

.row-bottom {
  flex: 2; /* 占比小一点 */
  min-height: 0;
}

/* 确保列填满高度 */
.el-col {
  height: 100%;
}

/* 适配移动端 */
@media only screen and (max-width: 768px) {
  .dashboard-container {
    height: auto;
    overflow-y: auto;
  }
  .row-stats, .row-charts, .row-bottom {
    flex: none;
    height: auto;
    margin-bottom: 15px;
  }
  .el-col {
    height: 300px; /* 移动端给个固定高度 */
    margin-bottom: 15px;
  }
  .col-stat {
    height: auto;
  }
}
</style>
