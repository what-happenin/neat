<script setup lang="ts">
/**
 * 服务器监控页：当前进程/容器视角的 CPU / 内存 / 磁盘 / 节点实时监控。
 * 数据 30 秒自动刷新（默认开）+ 手动刷新；状态按 <60 正常 / 60-80 警告 / >80 危险判色。
 */
import type { ComponentPublicInstance } from 'vue'
import type { ServerCpuDto } from '@/api/generated/system/model/server-cpu-dto'
import type { ServerDiskDto } from '@/api/generated/system/model/server-disk-dto'
import type { ServerMemoryDto } from '@/api/generated/system/model/server-memory-dto'
import type { ServerNodeDto } from '@/api/generated/system/model/server-node-dto'
import type { ServerOverviewDto } from '@/api/generated/system/model/server-overview-dto'
import { Refresh } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ServerMonitorApi } from '@/api/generated/system'
import ChartPie from '@/components/chart/ChartPie.vue'
import PageContainer from '@/components/layout/PageContainer.vue'

type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 状态档位 */
type StatusLevel = 'normal' | 'warning' | 'danger'

/** 阈值（与后端一处口径：60/80） */
const NORMAL_MAX = 60
const WARNING_MAX = 80

/** 判定状态档位 */
function judgeStatus(usage: number | null | undefined): StatusLevel {
  const v = Number(usage ?? 0)
  if (Number.isNaN(v)) 
return 'normal'
  if (v < NORMAL_MAX) 
return 'normal'
  if (v <= WARNING_MAX) 
return 'warning'
  return 'danger'
}

/** 字节 → 人读单位 */
function formatBytes(bytes: number | null | undefined): string {
  const b = Number(bytes ?? 0)
  if (!b || b <= 0) 
return '--'
  const units = ['B', 'KB', 'MB', 'GB', 'TB']
  let i = 0
  let v = b
  while (v >= 1024 && i < units.length - 1) {
    v /= 1024
    i++
  }
  return `${v.toFixed(v >= 100 ? 0 : 1)}${units[i]}`
}

/** 运行时长格式化（分钟 → 天/时/分） */
function formatUptime(raw: string | null | undefined): string {
  return raw || '--'
}

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()
const serverMonitorApi = createApi(ServerMonitorApi)

// 数据模型（对齐后端生成的 ServerMonitorDto 系列类型，字段 camelCase）
const overview = ref<ServerOverviewDto>({})
const cpu = ref<ServerCpuDto>({})
const memory = ref<ServerMemoryDto>({})
const disks = ref<ServerDiskDto[]>([])
const node = ref<ServerNodeDto>({})

const loading = ref(false)
const refreshing = ref(false)
const autoRefresh = ref(true)
const updatedAt = ref('')
let timer: number | null = null

// CPU 环形图中心数字：使用率（用户态 + 系统态），与概览四卡口径一致
const cpuUsageText = computed(() => `${((cpu.value.user ?? 0) + (cpu.value.system ?? 0)).toFixed(1)}%`)

// 顶部状态：任一指标进入警告/危险即"需关注"
const overall = computed(() => {
  const isWarn = [overview.value.cpuUsage, overview.value.memoryUsage, overview.value.diskMaxUsage, overview.value.appProcessUsage]
    .some(v => judgeStatus(v) !== 'normal')
  return isWarn ? 'warning' : 'normal'
})

// 概览四卡
const statCards = computed(() => [
  {
    title: t('monitor.server.cpu'),
    status: judgeStatus(overview.value.cpuUsage),
    value: overview.value.cpuUsage ?? 0,
    unit: '%',
    detail: `${overview.value.cpuCores ?? 0} ${t('monitor.server.cores')} · ${t('monitor.server.sys')} ${overview.value.cpuSystem ?? 0}%`,
  },
  {
    title: t('monitor.server.memory'),
    status: judgeStatus(overview.value.memoryUsage),
    value: overview.value.memoryUsage ?? 0,
    unit: '%',
    detail: `${formatBytes(overview.value.memoryUsed)} / ${formatBytes(overview.value.memoryTotal)}`,
  },
  {
    title: t('monitor.server.diskMax'),
    status: judgeStatus(overview.value.diskMaxUsage),
    value: overview.value.diskMaxUsage ?? 0,
    unit: '%',
    detail: `${overview.value.diskMountCount ?? 0} ${t('monitor.server.mounts')} · ${t('monitor.server.max')} ${overview.value.diskMaxUsage ?? 0}%`,
  },
  {
    title: t('monitor.server.appMem'),
    status: judgeStatus(overview.value.appProcessUsage),
    value: overview.value.appProcessUsage ?? 0,
    unit: '%',
    detail: `${formatBytes(overview.value.appProcessMemory)}`,
  },
])

// CPU 环形图数据（用户/系统/空闲）
const cpuPieData = computed(() => [
  { name: t('monitor.server.user'), value: cpu.value.user ?? 0 },
  { name: t('monitor.server.sys'), value: cpu.value.system ?? 0 },
  { name: t('monitor.server.idle'), value: cpu.value.idle ?? 0 },
])

// 内存环形图数据（已用/空闲）
const memoryPieData = computed(() => {
  const used = memory.value.usage ?? 0
  return [
    { name: t('monitor.server.used'), value: used },
    { name: t('monitor.server.free'), value: Math.max(0, 100 - used) },
  ]
})

// 节点信息（两列布局项）
const nodeItems = computed(() => [
  { label: t('monitor.server.serverName'), value: node.value.serverName || '--' },
  { label: t('monitor.server.os'), value: node.value.operatingSystem || '--' },
  { label: t('monitor.server.ip'), value: node.value.ip || '--' },
  { label: t('monitor.server.arch'), value: node.value.architecture || '--' },
  { label: t('monitor.server.runtimeName'), value: node.value.runtimeName || '--' },
  { label: t('monitor.server.runtimeVersion'), value: node.value.runtimeVersion || '--' },
  { label: t('monitor.server.startedAt'), value: node.value.startedAt || '--' },
  { label: t('monitor.server.uptime'), value: formatUptime(node.value.uptime) },
  { label: t('monitor.server.installPath'), value: node.value.installPath || '--' },
  { label: t('monitor.server.projectPath'), value: node.value.projectPath || '--' },
])

/** 拉取全量数据 */
async function loadData(manual = false) {
  if (loading.value) 
return // 防重入
  loading.value = true
  if (manual) 
refreshing.value = true
  try {
    const res = await serverMonitorApi.apiAdminMonitorServerGet()
    const data = res.data ?? {}
    overview.value = data.overview ?? {}
    cpu.value = data.cpu ?? {}
    memory.value = data.memory ?? {}
    disks.value = (data.disks ?? []).slice().sort((a, b) => (b.usage ?? 0) - (a.usage ?? 0))
    node.value = data.node ?? {}
    updatedAt.value = new Date().toLocaleTimeString()
  }
  catch {
    // 接口失败不白屏：保留旧数据，给一次提示（不刷屏）
    proxy.$message?.({ type: 'warning', message: t('monitor.server.loadFail'), duration: 2000 })
  }
  finally {
    loading.value = false
    refreshing.value = false
  }
}

/** 手动刷新 */
async function handleRefresh() {
  await loadData(true)
}

/** 30 秒自动刷新开关 */
function toggleAutoRefresh() {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
  if (autoRefresh.value) {
    timer = window.setInterval(loadData, 30_000, false)
  }
}

onMounted(() => {
  loadData(true)
  if (autoRefresh.value) {
    timer = window.setInterval(loadData, 30_000, false)
  }
})

onBeforeUnmount(() => {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
})
</script>

<template>
  <PageContainer :title="t('monitor.server.title')">
    <!-- 顶部状态栏 -->
    <div class="monitor-header">
      <div class="monitor-header__left">
        <span class="status-tag" :class="`is-${overall}`">
          {{ t(`monitor.status.${overall}`) }}
        </span>
        <span class="monitor-header__info">
          {{ node.serverName || '--' }} · {{ node.operatingSystem || '' }} · {{ node.ip || '' }}
        </span>
      </div>
      <div class="monitor-header__right">
        <span v-if="updatedAt" class="monitor-header__time">{{ t('monitor.server.updatedAt') }} {{ updatedAt }}</span>
        <el-switch
          v-model="autoRefresh"
          :active-text="t('monitor.server.autoRefresh')"
          inline-prompt
          style="--el-switch-on-color: #409EFF"
          @change="toggleAutoRefresh"
        />
        <el-button type="primary" :icon="Refresh" :loading="refreshing" @click="handleRefresh">
          {{ t('monitor.server.refresh') }}
        </el-button>
      </div>
    </div>

    <!-- 四个概览卡片 -->
    <el-row :gutter="16" class="monitor-row">
      <el-col v-for="card in statCards" :key="card.title" :xs="12" :sm="12" :md="6">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-card__top">
            <span class="stat-card__title">{{ card.title }}</span>
            <span class="status-tag" :class="`is-${card.status}`">{{ t(`monitor.status.${card.status}`) }}</span>
          </div>
          <div class="stat-card__value">
            {{ card.value.toFixed(1) }}<span class="stat-card__unit">{{ card.unit }}</span>
          </div>
          <div class="stat-card__detail">
            {{ card.detail }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- CPU / 内存明细 -->
    <el-row :gutter="16" class="monitor-row">
      <el-col :xs="24" :md="12">
        <el-card shadow="never" class="detail-card">
          <template #header>
            <span>{{ t('monitor.server.cpuDetail') }}</span>
          </template>
          <div class="detail-card__body">
            <ChartPie
              :title="{ text: `${cpuUsageText}` }"
              :data="cpuPieData"
              :radius="['55%', '75%']"
              title-center
              hide-legend
              height="200px"
            />
            <div class="detail-card__text">
              <div>{{ t('monitor.server.cores') }}：{{ cpu.cores ?? 0 }}</div>
              <div>{{ t('monitor.server.user') }} {{ cpu.user ?? 0 }}% · {{ t('monitor.server.sys') }} {{ cpu.system ?? 0 }}% · {{ t('monitor.server.idle') }} {{ cpu.idle ?? 0 }}%</div>
            </div>
            <div class="threshold-bar">
              <span class="threshold-bar__item is-normal">{{ t('monitor.status.normal') }} &lt;60%</span>
              <span class="threshold-bar__item is-warning">{{ t('monitor.status.warning') }} 60–80%</span>
              <span class="threshold-bar__item is-danger">{{ t('monitor.status.danger') }} &gt;80%</span>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :xs="24" :md="12">
        <el-card shadow="never" class="detail-card">
          <template #header>
            <span>{{ t('monitor.server.memoryDetail') }}</span>
          </template>
          <div class="detail-card__body">
            <ChartPie
              :title="{ text: `${memory.usage ?? 0}%` }"
              :data="memoryPieData"
              :radius="['55%', '75%']"
              title-center
              hide-legend
              height="200px"
            />
            <div class="detail-card__text">
              <div>{{ t('monitor.server.total') }} {{ formatBytes(memory.total) }} · {{ t('monitor.server.used') }} {{ formatBytes(memory.used) }} · {{ t('monitor.server.free') }} {{ formatBytes(memory.free) }}</div>
              <div>{{ t('monitor.server.appMem') }} {{ formatBytes(memory.app) }}</div>
            </div>
            <div class="threshold-bar">
              <span class="threshold-bar__item is-normal">{{ t('monitor.status.normal') }} &lt;60%</span>
              <span class="threshold-bar__item is-warning">{{ t('monitor.status.warning') }} 60–80%</span>
              <span class="threshold-bar__item is-danger">{{ t('monitor.status.danger') }} &gt;80%</span>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 磁盘使用情况表 -->
    <el-card shadow="never" class="monitor-row">
      <template #header>
        <span>{{ t('monitor.server.disk') }}</span>
        <span class="disk-header-sub">{{ disks.length }} {{ t('monitor.server.mounts') }} · {{ t('monitor.server.max') }} {{ overview.diskMaxUsage ?? 0 }}%</span>
      </template>
      <el-table :data="disks" stripe empty-text="--" size="default">
        <el-table-column prop="path" :label="t('monitor.server.diskPath')" min-width="180" show-overflow-tooltip />
        <el-table-column prop="fileSystem" :label="t('monitor.server.fs')" width="100" />
        <el-table-column :label="t('monitor.server.usage')" width="120">
          <template #default="{ row }">
            <span>{{ (row.usage ?? 0).toFixed(1) }}%</span>
          </template>
        </el-table-column>
        <el-table-column :label="t('monitor.server.status')" width="100">
          <template #default="{ row }">
            <span class="status-tag" :class="`is-${judgeStatus(row.usage)}`">
              {{ t(`monitor.status.${judgeStatus(row.usage)}`) }}
            </span>
          </template>
        </el-table-column>
        <el-table-column :label="t('monitor.server.usedTotal')" min-width="150">
          <template #default="{ row }">
            {{ formatBytes(row.used) }} / {{ formatBytes(row.total) }}
          </template>
        </el-table-column>
        <el-table-column :label="t('monitor.server.available')" width="110">
          <template #default="{ row }">
            <span :class="{ 'disk-danger': judgeStatus(row.usage) === 'danger' }">{{ formatBytes(row.free) }}</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 节点信息 -->
    <el-card shadow="never" class="monitor-row">
      <template #header>
        <span>{{ t('monitor.server.nodeInfo') }}</span>
      </template>
      <el-descriptions :column="2" border>
        <el-descriptions-item v-for="item in nodeItems" :key="item.label" :label="item.label">
          <span class="node-value" :title="item.value">{{ item.value }}</span>
        </el-descriptions-item>
      </el-descriptions>
    </el-card>
  </PageContainer>
</template>

<style scoped>
.monitor-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 12px;
  background: #fff;
  border-radius: 4px;
  padding: 12px 16px;
  margin-bottom: 16px;
}
.monitor-header__left { display: flex; align-items: center; gap: 10px; }
.monitor-header__info { color: #606266; font-size: 13px; }
.monitor-header__right { display: flex; align-items: center; gap: 12px; }
.monitor-header__time { color: #909399; font-size: 12px; }

.status-tag {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 3px;
  font-size: 12px;
  line-height: 20px;
}
.status-tag.is-normal { color: #67C23A; background: #f0f9eb; }
.status-tag.is-warning { color: #E6A23C; background: #fdf6ec; }
.status-tag.is-danger { color: #F56C6C; background: #fef0f0; }

.monitor-row { margin-bottom: 16px; }
.stat-card { min-height: 110px; }
.stat-card__top { display: flex; justify-content: space-between; align-items: center; gap: 8px; }
.stat-card__title { color: #909399; font-size: 14px; line-height: 1.5; }
.stat-card__value { font-size: 30px; font-weight: 600; margin: 14px 0 8px; color: #303133; line-height: 1.2; letter-spacing: -0.5px; font-variant-numeric: tabular-nums; }
.stat-card__unit { font-size: 14px; font-weight: 400; color: #909399; margin-left: 3px; }
.stat-card__detail { color: #909399; font-size: 12px; line-height: 1.5; }

.detail-card__body { text-align: center; padding-top: 8px; }
.detail-card__header-note { color: #909399; font-size: 12px; font-weight: 400; margin-left: 8px; }
.detail-card__text { color: #606266; font-size: 13px; line-height: 1.7; margin: 8px 0 14px; }
.threshold-bar { display: flex; justify-content: center; flex-wrap: wrap; gap: 8px; margin-top: 4px; }
.threshold-bar__item { font-size: 12px; color: #909399; padding: 3px 10px; border-radius: 4px; line-height: 1.5; white-space: nowrap; }
.threshold-bar__item.is-normal { background: #f0f9eb; color: #67C23A; }
.threshold-bar__item.is-warning { background: #fdf6ec; color: #E6A23C; }
.threshold-bar__item.is-danger { background: #fef0f0; color: #F56C6C; }

.disk-header-sub { margin-left: 12px; color: #909399; font-size: 12px; font-weight: 400; }
.disk-danger { color: #F56C6C; font-weight: 600; }
.node-value { max-width: 420px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }

@media (max-width: 768px) {
  .monitor-header { flex-direction: column; align-items: flex-start; }
}
</style>
