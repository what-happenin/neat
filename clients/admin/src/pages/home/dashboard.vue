<script setup lang="ts">
import type { DistributionItemDto, SystemEnvironmentDto, SystemHealthDto, TrendPointDto } from '@/api/generated/system'
import type { ChartPieDataItem } from '@/components/chart/ChartPie.vue'
import { computed, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { DashboardApi } from '@/api/generated/system'
import LogChart from './components/LogChart.vue'
import PieChart from './components/PieChart.vue'
import StatCard from './components/StatCard.vue'
import SystemInfo from './components/SystemInfo.vue'
import TrendChart from './components/TrendChart.vue'
import UpdateLog from './components/UpdateLog.vue'

/** 首页透传的用户信息（来自 account/info 接口，经路由传入，允许缺失） */
export interface DashboardUser {
  lastLoginTime?: string
  lastLoginIp?: string
  createdTime?: string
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

/** 统计卡片项 */
interface StatItem {
  title: string
  value: number
  unit: string
  icon: string
  color: string
}

/** 顶部统计卡片基础配置（数值来自 overview 接口，标签/图标/配色固定） */
const { t } = useI18n()
/** 统计卡片标题/单位（随语言切换响应式更新，数值固定 0 占位） */
const STAT_CARD_BASE = computed(() => [
  { title: t('home.stat.todayActive'), unit: t('home.stat.unitPeople'), icon: 'UserFilled', color: 'var(--el-color-primary)' },
  { title: t('home.stat.userTotal'), unit: t('home.stat.unitUser'), icon: 'User', color: 'var(--el-color-success)' },
  { title: t('home.stat.orgTotal'), unit: t('home.stat.unitOrg'), icon: 'OfficeBuilding', color: 'var(--el-color-warning)' },
  { title: t('home.stat.operation7d'), unit: t('home.stat.unitTimes'), icon: 'Timer', color: 'var(--el-color-info)' },
])

const dashboardApi = createApi(DashboardApi)

// 顶部统计卡（真实数据，来自 overview 接口）
const stats = ref<StatItem[]>(STAT_CARD_BASE.value.map(item => ({ ...item, value: 0 })))

// 浏览器分布（真实数据，来自 login-ua 接口）
const pieData = ref<ChartPieDataItem[]>([])

// 登录趋势（真实数据，来自 trends 接口）
const trendData = ref<TrendPointDto[]>([])

// 系统健康度（真实数据，来自 health 接口）
const healthData = ref<SystemHealthDto>({ normal: 0, abnormal: 0 })

// 运行环境（真实数据，来自 environment 接口）
const environment = ref<SystemEnvironmentDto>({})

const loading = ref(false)

/** 拉取顶部统计卡数据 */
async function loadOverview() {
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardOverviewGet()
    const overview = res.data
    stats.value = [
      { ...STAT_CARD_BASE.value[0], value: overview.todayActiveUsers ?? 0 },
      { ...STAT_CARD_BASE.value[1], value: overview.userTotal ?? 0 },
      { ...STAT_CARD_BASE.value[2], value: overview.orgTotal ?? 0 },
      { ...STAT_CARD_BASE.value[3], value: overview.operation7d ?? 0 },
    ]
  }
  catch {
    // 统计接口失败不影响页面展示，沿用初始 0
  }
}

/** 拉取浏览器分布数据 */
async function loadDistribution() {
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardLoginUaGet(30)
    pieData.value = (res.data ?? []).map((item: DistributionItemDto) => ({ name: item.name ?? '', value: item.value ?? 0 }))
  }
  catch {
    pieData.value = []
  }
}

/** 趋势请求序号：快速切换区间时丢弃过期响应，避免旧数据覆盖新数据 */
let trendRequestSeq = 0

/** 拉取登录趋势数据（切换 7d/30d/1y 时复用） */
async function loadTrends(days: number) {
  const seq = ++trendRequestSeq
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardTrendsGet(days)
    // 已有更新的请求在途，丢弃本次过期响应
    if (seq !== trendRequestSeq)
      return
    trendData.value = res.data ?? []
  }
  catch {
    if (seq === trendRequestSeq)
      trendData.value = []
  }
}

/** 拉取系统健康度数据 */
async function loadHealth() {
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardHealthGet(7)
    healthData.value = res.data ?? { normal: 0, abnormal: 0 }
  }
  catch {
    healthData.value = { normal: 0, abnormal: 0 }
  }
}

/** 拉取运行环境数据 */
async function loadEnvironment() {
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardEnvironmentGet()
    environment.value = res.data ?? {}
  }
  catch {
    environment.value = {}
  }
}

/** 趋势区间切换（TrendChart emit） */
function handleRangeChange(days: number) {
  loadTrends(days)
}

onMounted(async () => {
  loading.value = true
  // 各加载函数内部已独立 try/catch 兜底，Promise.all 不会因单接口失败中断
  await Promise.all([loadOverview(), loadDistribution(), loadTrends(30), loadHealth(), loadEnvironment()])
  loading.value = false
})
</script>

<template>
  <div v-loading="loading" class="dashboard-container">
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
        <TrendChart :title="$t('home.trend.title')" :data="trendData" @range-change="handleRangeChange" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-chart-right">
        <PieChart :title="$t('home.browser.title')" :data="pieData" />
      </el-col>
    </el-row>

    <!-- 底部区域 (Flex 1) -->
    <el-row :gutter="20" class="row-bottom">
      <el-col :xs="24" :lg="8" class="col-bottom">
        <LogChart :title="$t('home.health.title')" :data="healthData" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-bottom">
        <SystemInfo :user="user" :config="config" :environment="environment" />
      </el-col>
      <el-col :xs="24" :lg="8" class="col-bottom">
        <UpdateLog :version="environment.appVersion || '--'" />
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
