<script setup lang="ts">
import type { AxiosError } from 'axios'
import type { EChartsOption } from 'echarts'
import type { CacheCommandStatDto, CacheMonitorDto, CacheOverviewDto } from '@/api/generated/system'
import { Coin, Connection, DataAnalysis, Key, Refresh, Timer, WarningFilled } from '@element-plus/icons-vue'
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { CacheMonitorApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import CacheKeyManagerDialog from '@/components/monitor/CacheKeyManagerDialog.vue'
import InfoGrid from '@/components/monitor/InfoGrid.vue'
import { useEcharts } from '@/composables/useEcharts'
import { usePermissionStore } from '@/stores/permission'

type StatusLevel = 'normal' | 'warning' | 'danger'

const proxyPermission = usePermissionStore()
const { t } = useI18n()
const cacheMonitorApi = createApi(CacheMonitorApi)

const NORMAL_MAX = 60
const WARNING_MAX = 80

/** 状态位 → 主色（进度条/图标统一口径，与 status-tag 视觉一致） */
const STATUS_COLOR: Record<StatusLevel, string> = {
  normal: '#67C23A',
  warning: '#E6A23C',
  danger: '#F56C6C',
}

/** 首载遮罩最小展示时长：本地接口太快时保证用户能感知到 loading（参考主机监控页） */
const MIN_INITIAL_LOADING_MS = 400

const overview = ref<CacheOverviewDto>({ databases: [] })
const commandStats = ref<CacheCommandStatDto[]>([])
const available = ref(true)
const unavailableReason = ref('')
const loading = ref(false)
const refreshing = ref(false)
const autoRefresh = ref(true)
const updatedAt = ref('')
const loadedOnce = ref(false)
const dialogVisible = ref(false)
let timer: number | null = null

const initialLoading = computed(() => loading.value && !loadedOnce.value)
const canManageCache = computed(() => proxyPermission.hasPermission('system:monitor:cache'))
/** v-loading 遮罩文案（Element Plus 指令属性） */
const loadingText = computed(() => t('monitor.cache.loading'))
const chartRef = ref<HTMLDivElement | null>(null)

function judgeStatus(usage: number | null | undefined): StatusLevel {
  const value = Number(usage ?? 0)
  if (Number.isNaN(value) || value < NORMAL_MAX)
    return 'normal'
  if (value <= WARNING_MAX)
    return 'warning'
  return 'danger'
}

function formatBytes(bytes: number | null | undefined): string {
  const value = Number(bytes ?? 0)
  if (!value || value <= 0) {
    return '--'
  }

  const units = ['B', 'KB', 'MB', 'GB', 'TB']
  let current = value
  let index = 0
  while (current >= 1024 && index < units.length - 1) {
    current /= 1024
    index++
  }

  return `${current.toFixed(current >= 100 ? 0 : 1)}${units[index]}`
}

function formatRate(value: number | null | undefined): string {
  const rate = Number(value ?? 0)
  return `${rate.toFixed(rate >= 100 ? 0 : 2)} KB/s`
}

function statusText(): string {
  if (!available.value) {
    return t('monitor.cache.unavailable')
  }
  return t('monitor.cache.running')
}

function statusLevel(): StatusLevel {
  if (!available.value) {
    return 'warning'
  }
  return judgeStatus(overview.value.memoryUsagePercent)
}

const statCards = computed(() => [
  {
    key: 'keys',
    title: t('monitor.cache.cards.keys'),
    icon: Key,
    status: 'normal' as StatusLevel,
    value: `${overview.value.keyCount ?? 0}`,
    detail: t('monitor.cache.cards.keysDetail', { expires: overview.value.expiringKeyCount ?? 0 }),
  },
  {
    key: 'memory',
    title: t('monitor.cache.cards.memory'),
    icon: Coin,
    status: judgeStatus(overview.value.memoryUsagePercent),
    value: `${(overview.value.memoryUsagePercent ?? 0).toFixed(1)}%`,
    detail: `${formatBytes(overview.value.usedMemoryBytes)} / ${overview.value.maxMemoryBytes ? formatBytes(overview.value.maxMemoryBytes) : t('monitor.cache.unlimited')}`,
  },
  {
    key: 'clients',
    title: t('monitor.cache.cards.clients'),
    icon: Connection,
    status: 'normal' as StatusLevel,
    value: `${overview.value.connectedClients ?? 0}`,
    detail: t('monitor.cache.cards.clientsDetail'),
  },
  {
    key: 'network',
    title: t('monitor.cache.cards.network'),
    icon: DataAnalysis,
    status: 'normal' as StatusLevel,
    value: `${formatRate(overview.value.networkInputKbps)} / ${formatRate(overview.value.networkOutputKbps)}`,
    detail: t('monitor.cache.cards.networkDetail'),
  },
  {
    key: 'uptime',
    title: t('monitor.cache.cards.uptime'),
    icon: Timer,
    status: 'normal' as StatusLevel,
    value: t('monitor.cache.daysValue', { count: overview.value.uptimeInDays ?? 0 }),
    detail: t('monitor.cache.cards.uptimeDetail'),
  },
])

const summaryItems = computed(() => [
  { label: t('monitor.cache.summary.memoryUsed'), value: formatBytes(overview.value.usedMemoryBytes) },
  { label: t('monitor.cache.summary.memoryLimit'), value: overview.value.maxMemoryBytes ? formatBytes(overview.value.maxMemoryBytes) : t('monitor.cache.unlimited') },
  { label: t('monitor.cache.summary.clientCount'), value: `${overview.value.connectedClients ?? 0}` },
  { label: t('monitor.cache.summary.keyCount'), value: `${overview.value.keyCount ?? 0}` },
  { label: t('monitor.cache.summary.netIn'), value: formatRate(overview.value.networkInputKbps) },
  { label: t('monitor.cache.summary.netOut'), value: formatRate(overview.value.networkOutputKbps) },
])

const instanceItems = computed(() => [
  { label: t('monitor.cache.instance.version'), value: overview.value.redisVersion || '--' },
  { label: t('monitor.cache.instance.mode'), value: overview.value.mode || '--' },
  { label: t('monitor.cache.instance.port'), value: overview.value.port ? `${overview.value.port}` : '--' },
  { label: t('monitor.cache.instance.db'), value: `db${overview.value.currentDatabase ?? 0}` },
  { label: t('monitor.cache.instance.aof'), value: overview.value.aofEnabled ? overview.value.aofStatus || 'Enabled' : t('monitor.cache.disabled') },
  { label: t('monitor.cache.instance.rdb'), value: overview.value.rdbStatus || '--' },
  { label: t('monitor.cache.instance.lastSave'), value: overview.value.lastRdbSaveTime || '--' },
  { label: t('monitor.cache.instance.instanceName'), value: overview.value.instanceName || '--' },
])

const commandSummary = computed(() => {
  const isEmpty = commandStats.value.length === 0
  const totalCalls = isEmpty
    ? '--'
    : commandStats.value.reduce((sum, item) => sum + Number(item.calls ?? 0), 0)
  const topCommand = commandStats.value[0]?.command ?? '--'
  const topCalls = isEmpty ? '--' : Number(commandStats.value[0]?.calls ?? 0)
  return {
    totalCalls,
    topCommand,
    topCalls,
  }
})

function buildCommandChart(): EChartsOption {
  // Top 8 命令，按调用量降序排列（后端已排序，此处取前 8 并反转用于横向柱状图从上到下展示）
  const items = commandStats.value.slice(0, 8).reverse()
  const isEmpty = items.length === 0
  return {
    tooltip: {
      trigger: 'axis',
      axisPointer: { type: 'shadow' },
      formatter(params: unknown) {
        const list = params as Array<{ name: string, value: number, marker: string }>
        if (!list || list.length === 0)
          return '--'
        const first = list[0]
        return `${first.marker} ${first.name}<br/>${t('monitor.cache.commands.calls')}: <b>${first.value.toLocaleString()}</b>`
      },
    },
    // 无数据时给一张「空图表」而不是替换成卡片：保留坐标轴与背景，仪表面板观感一致
    graphic: isEmpty
      ? [{
          type: 'text',
          left: 'center',
          top: 'middle',
          style: {
            text: t('monitor.cache.commands.emptyTitle'),
            fill: '#909399',
            fontSize: 13,
          },
        }]
      : [],
    grid: { top: 18, right: 24, bottom: 10, left: 96, containLabel: true },
    xAxis: {
      type: 'value',
      axisLabel: { color: '#909399' },
      splitLine: { lineStyle: { color: '#f0f2f5' } },
    },
    yAxis: {
      type: 'category',
      data: items.map(item => item.command ?? '--'),
      axisLabel: { color: '#606266', fontSize: 13 },
      axisTick: { show: false },
      axisLine: { show: false },
    },
    series: [
      {
        type: 'bar',
        barWidth: 16,
        barMaxWidth: 30,
        data: items.map(item => item.calls ?? 0),
        showBackground: true,
        backgroundStyle: {
          color: '#f4f6f8',
          borderRadius: [0, 999, 999, 0],
        },
        itemStyle: {
          borderRadius: [0, 999, 999, 0],
          color: '#409EFF',
        },
        label: {
          show: !isEmpty,
          position: 'right',
          color: '#4b5563',
          fontSize: 12,
          formatter: params => `${Number(params.value ?? 0)}`,
        },
      },
    ],
  }
}

const { setOption } = useEcharts(chartRef, { buildOption: buildCommandChart })

watch(commandStats, () => setOption(), { deep: true })

function readConflictPayload(error: unknown): CacheMonitorDto | null {
  const response = (error as AxiosError<CacheMonitorDto>).response
  if (response?.status !== 409) {
    return null
  }

  return response.data ?? null
}

async function loadData(manual = false) {
  if (loading.value) {
    return
  }

  loading.value = true
  if (manual)
    refreshing.value = true

  const startedAt = Date.now()

  try {
    const res = await cacheMonitorApi.apiAdminMonitorCacheGet(overview.value.currentDatabase ?? 0)
    const data = (res.data ?? {}) as CacheMonitorDto
    available.value = true
    unavailableReason.value = ''
    overview.value = data.overview ?? { databases: [] }
    commandStats.value = data.commandStats ?? []
    updatedAt.value = new Date().toLocaleTimeString()
  }
  catch (error) {
    const conflict = readConflictPayload(error)
    if (conflict) {
      available.value = false
      unavailableReason.value = conflict.unavailableReason || t('monitor.cache.unavailableMessage')
      overview.value = conflict.overview ?? { databases: [] }
      commandStats.value = []
      updatedAt.value = new Date().toLocaleTimeString()
      return
    }

    if (!loadedOnce.value) {
      available.value = false
      unavailableReason.value = t('monitor.cache.loadFail')
      overview.value = { databases: [] }
      commandStats.value = []
    }
  }
  finally {
    // 首载遮罩至少展示 MIN_INITIAL_LOADING_MS，避免接口过快时 loading 一闪而过看不到
    if (!loadedOnce.value) {
      const elapsed = Date.now() - startedAt
      const remain = MIN_INITIAL_LOADING_MS - elapsed
      if (remain > 0)
        await new Promise<void>(resolve => setTimeout(resolve, remain))
    }
    loading.value = false
    refreshing.value = false
    loadedOnce.value = true
  }
}

async function handleRefresh() {
  await loadData(true)
}

function toggleAutoRefresh() {
  if (timer) {
    clearInterval(timer)
    timer = null
  }

  if (autoRefresh.value) {
    timer = window.setInterval(loadData, 30_000, false)
  }
}

function handleDialogRefreshed() {
  void loadData(true)
}

onMounted(() => {
  void proxyPermission.loadPermissions()
  void loadData(true)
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
  <PageContainer :title="t('monitor.cache.title')">
    <div class="monitor-header">
      <div class="monitor-header__left">
        <span class="redis-brand">
          <span class="redis-brand__logo" aria-hidden="true">R</span>
          <span class="redis-brand__name">Redis</span>
        </span>
        <span class="status-tag" :class="`is-${statusLevel()}`">
          {{ statusText() }}
        </span>
        <div class="monitor-header__summary">
          <span>{{ overview.mode || '--' }} · {{ t('monitor.cache.portValue', { port: overview.port || '--' }) }} · {{ overview.redisVersion || '--' }}</span>
          <span>{{ t('monitor.cache.connectedValue', { count: overview.connectedClients ?? 0 }) }}</span>
          <span>{{ t('monitor.cache.networkValue', { input: formatRate(overview.networkInputKbps), output: formatRate(overview.networkOutputKbps) }) }}</span>
        </div>
      </div>
      <div class="monitor-header__right">
        <span v-if="updatedAt" class="monitor-header__time">{{ t('monitor.cache.updatedAt') }} {{ updatedAt }}</span>
        <el-switch
          v-model="autoRefresh"
          :active-text="t('monitor.cache.autoRefresh')"
          inline-prompt
          style="--el-switch-on-color: #409EFF"
          @change="toggleAutoRefresh"
        />
        <el-button
          v-if="canManageCache"
          type="primary"
          plain
          @click="dialogVisible = true"
        >
          {{ t('monitor.cache.manageKeys') }}
        </el-button>
        <el-button type="primary" :icon="Refresh" :loading="refreshing" @click="handleRefresh">
          {{ t('monitor.cache.refresh') }}
        </el-button>
      </div>
    </div>

    <div
      v-loading="initialLoading"
      :element-loading-text="loadingText"
      element-loading-background="rgba(255, 255, 255, 0.7)"
      class="cache-content"
    >
      <template v-if="available">
        <div class="stat-row monitor-row">
          <el-card
            v-for="card in statCards"
            :key="card.key"
            shadow="hover"
            class="stat-card"
          >
            <div class="stat-card__icon-wrap" :class="`is-${card.status}`">
              <el-icon :size="20">
                <component :is="card.icon" />
              </el-icon>
            </div>
            <div class="stat-card__body">
              <div class="stat-card__title">
                {{ card.title }}
              </div>
              <div class="stat-card__value">
                {{ card.value }}
              </div>
              <div class="stat-card__detail">
                {{ card.detail }}
              </div>
            </div>
          </el-card>
        </div>

        <el-row :gutter="16" class="monitor-row">
          <el-col :xs="24" :lg="14" class="detail-col">
            <el-card shadow="never" class="detail-card detail-card--command">
              <template #header>
                <span class="detail-card__header-title">
                  <el-icon aria-hidden="true"><DataAnalysis /></el-icon>
                  <span>{{ t('monitor.cache.commands.title') }}</span>
                </span>
              </template>
              <div class="detail-card__body detail-card__body--column">
                <div class="command-chart__summary">
                  <div class="summary-chip">
                    <span class="summary-chip__label">{{ t('monitor.cache.commands.topCommand') }}</span>
                    <span class="summary-chip__value">{{ commandSummary.topCommand }}</span>
                  </div>
                  <div class="summary-chip">
                    <span class="summary-chip__label">{{ t('monitor.cache.commands.topCalls') }}</span>
                    <span class="summary-chip__value">{{ commandSummary.topCalls }}</span>
                  </div>
                  <div class="summary-chip">
                    <span class="summary-chip__label">{{ t('monitor.cache.commands.totalCalls') }}</span>
                    <span class="summary-chip__value">{{ commandSummary.totalCalls }}</span>
                  </div>
                </div>
                <div ref="chartRef" class="command-chart" />
              </div>
            </el-card>
          </el-col>
          <el-col :xs="24" :lg="10" class="detail-col">
            <el-card shadow="never" class="detail-card detail-card--summary">
              <template #header>
                <div class="card-header-flex">
                  <span class="detail-card__header-title">
                    <el-icon aria-hidden="true"><Coin /></el-icon>
                    <span>{{ t('monitor.cache.summary.title') }}</span>
                  </span>
                  <span class="status-tag" :class="`is-${judgeStatus(overview.memoryUsagePercent)}`">
                    {{ t(`monitor.status.${judgeStatus(overview.memoryUsagePercent)}`) }}
                  </span>
                </div>
              </template>
              <div class="summary-card__body">
                <div class="memory-overview">
                  <div class="memory-overview__label">
                    {{ t('monitor.cache.summary.memoryUsed') }}
                  </div>
                  <div class="memory-overview__value">
                    {{ formatBytes(overview.usedMemoryBytes) }}
                  </div>
                  <div class="memory-overview__limit">
                    {{ t('monitor.cache.summary.memoryLimit') }} {{ overview.maxMemoryBytes ? formatBytes(overview.maxMemoryBytes) : t('monitor.cache.unlimited') }}
                  </div>
                  <el-progress
                    class="memory-overview__bar"
                    :percentage="Math.min(100, Math.round(overview.memoryUsagePercent ?? 0))"
                    :stroke-width="8"
                    :show-text="false"
                    :color="STATUS_COLOR[judgeStatus(overview.memoryUsagePercent)]"
                  />
                </div>
                <InfoGrid :items="summaryItems.slice(2)" :columns="2" />
                <div class="threshold-bar">
                  <span class="threshold-bar__item is-normal">{{ t('monitor.status.normal') }} &lt;60%</span>
                  <span class="threshold-bar__item is-warning">{{ t('monitor.status.warning') }} 60-80%</span>
                  <span class="threshold-bar__item is-danger">{{ t('monitor.status.danger') }} &gt;80%</span>
                </div>
              </div>
            </el-card>
          </el-col>
        </el-row>

        <el-card shadow="never" class="monitor-row">
          <template #header>
            <div class="card-header-flex">
              <span class="detail-card__header-title">
                <el-icon aria-hidden="true"><Connection /></el-icon>
                <span>{{ t('monitor.cache.instance.title') }}</span>
              </span>
              <div class="header-status-group">
                <span class="status-dot-item" :class="{ 'is-active': overview.aofEnabled }">
                  <span class="status-dot" />
                  <span>AOF {{ overview.aofEnabled ? t('monitor.status.enabled') : t('monitor.status.disabled') }}</span>
                </span>
                <span class="status-dot-item" :class="{ 'is-active': overview.rdbStatus?.toLowerCase().includes('ok') || overview.rdbStatus?.toLowerCase().includes('normal') }">
                  <span class="status-dot" />
                  <span>RDB {{ overview.rdbStatus || '--' }}</span>
                </span>
              </div>
            </div>
          </template>
          <InfoGrid :items="instanceItems" :columns="4" />
        </el-card>
      </template>

      <el-card v-else shadow="never" class="unavailable-card">
        <div class="unavailable-card__icon">
          <el-icon :size="26">
            <WarningFilled />
          </el-icon>
        </div>
        <div class="unavailable-card__content">
          <div class="unavailable-card__title">
            {{ t('monitor.cache.unavailableTitle') }}
          </div>
          <div class="unavailable-card__desc">
            {{ unavailableReason || t('monitor.cache.unavailableMessage') }}
          </div>
          <div class="unavailable-card__hint">
            {{ t('monitor.cache.unavailableHint') }}
          </div>
        </div>
      </el-card>
    </div>

    <CacheKeyManagerDialog
      v-if="canManageCache"
      v-model="dialogVisible"
      :databases="overview.databases || []"
      :can-manage="canManageCache"
      @refreshed="handleDialogRefreshed"
    />
  </PageContainer>
</template>

<style scoped>
.cache-content {
  position: relative;
}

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

.monitor-header__left,
.monitor-header__right {
  display: flex;
  align-items: center;
  gap: 12px;
}

/* Redis 品牌标识：红色圆标 + 字标，让用户一眼认出这是 Redis 监控 */
.redis-brand {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding-right: 4px;
}

.redis-brand__logo {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  border-radius: 8px;
  color: #fff;
  font-family: Georgia, 'Times New Roman', serif;
  font-size: 15px;
  font-weight: 700;
  line-height: 1;
  background: linear-gradient(135deg, #ff5a3c 0%, #d92c1f 100%);
  box-shadow: 0 2px 6px rgb(217 44 31 / 28%);
}

.redis-brand__name {
  color: #303133;
  font-size: 16px;
  font-weight: 700;
  letter-spacing: 0.4px;
  line-height: 1.2;
}

.monitor-header__summary {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
  color: #606266;
  font-size: 13px;
}

.monitor-header__time {
  color: #909399;
  font-size: 12px;
}

.status-tag {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 999px;
  font-size: 12px;
  line-height: 20px;
}

.status-tag.is-normal {
  color: #67C23A;
  background: #f0f9eb;
}

.status-tag.is-warning {
  color: #E6A23C;
  background: #fdf6ec;
}

.status-tag.is-danger {
  color: #F56C6C;
  background: #fef0f0;
}

.monitor-row {
  margin-bottom: 16px;
}

.detail-col {
  display: flex;
}

.stat-row {
  display: flex;
  gap: 16px;
}

.stat-row > * {
  flex: 1;
  min-width: 0;
}

.stat-card :deep(.el-card__body) {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
}

.stat-card__icon-wrap {
  flex: none;
  width: 44px;
  height: 44px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.stat-card__icon-wrap.is-normal {
  color: #67C23A;
  background: rgb(103 194 58 / 12%);
}

.stat-card__icon-wrap.is-warning {
  color: #E6A23C;
  background: rgb(230 162 60 / 12%);
}

.stat-card__icon-wrap.is-danger {
  color: #F56C6C;
  background: rgb(245 108 108 / 12%);
}

.stat-card__body {
  flex: 1;
  min-width: 0;
}

.stat-card__title {
  color: #909399;
  font-size: 12px;
}

.stat-card__value {
  margin-top: 4px;
  color: #303133;
  font-size: 22px;
  font-weight: 700;
  line-height: 1.2;
  letter-spacing: -0.4px;
}

.stat-card__detail {
  margin-top: 6px;
  color: #909399;
  font-size: 12px;
  line-height: 1.5;
}

.detail-card__header-title {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  font-weight: 600;
}

.card-header-flex {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}

.header-status-group {
  display: flex;
  align-items: center;
  gap: 16px;
}

.status-dot-item {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  color: #909399;
  font-weight: 400;
}

.status-dot-item.is-active {
  color: #606266;
}

.status-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background-color: #dcdfe6;
}

.status-dot-item.is-active .status-dot {
  background-color: #67C23A;
  box-shadow: 0 0 6px rgba(103, 194, 58, 0.4);
}

.memory-overview {
  margin-bottom: 20px;
  padding-bottom: 16px;
  border-bottom: 1px solid #f1f5f9;
}

.memory-overview__label {
  font-size: 13px;
  color: #909399;
}

.memory-overview__value {
  font-size: 32px;
  font-weight: 700;
  color: #1f2937;
  margin: 8px 0 4px;
  line-height: 1;
}

.memory-overview__limit {
  font-size: 13px;
  color: #606266;
  margin-bottom: 12px;
}

.memory-overview__bar {
  margin-top: 8px;
}

.detail-card__header-title .el-icon {
  color: #409EFF;
}

.detail-card {
  width: 100%;
  height: 100%;
  border: 1px solid #eef2f6;
  box-shadow: 0 10px 28px rgb(15 23 42 / 4%);
}

.detail-card :deep(.el-card__header) {
  padding: 14px 18px 12px;
  border-bottom: 1px solid #f1f5f9;
}

.detail-card :deep(.el-card__body) {
  height: calc(100% - 56px);
  padding: 16px 18px 18px;
}

.detail-card__body--column {
  display: flex;
  flex-direction: column;
  gap: 14px;
  height: 100%;
}

.command-chart__summary {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 10px;
}

.summary-chip {
  min-width: 0;
  padding: 10px 12px;
  border-radius: 10px;
  background: linear-gradient(180deg, #f8fbff 0%, #f4f8fc 100%);
  border: 1px solid #e8eef5;
}

.summary-chip__label {
  display: block;
  color: #8a94a6;
  font-size: 12px;
  line-height: 1.4;
}

.summary-chip__value {
  display: block;
  margin-top: 6px;
  color: #1f2937;
  font-size: 20px;
  font-weight: 700;
  line-height: 1.2;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.command-chart {
  width: 100%;
  min-height: 280px;
  flex: 1;
}

.summary-card__body {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  gap: 18px;
  min-height: 100%;
}

.threshold-bar {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.threshold-bar__item {
  font-size: 12px;
  color: #909399;
  padding: 3px 10px;
  border-radius: 4px;
  line-height: 1.5;
  white-space: nowrap;
}

.threshold-bar__item.is-normal {
  background: #f0f9eb;
  color: #67C23A;
}

.threshold-bar__item.is-warning {
  background: #fdf6ec;
  color: #E6A23C;
}

.threshold-bar__item.is-danger {
  background: #fef0f0;
  color: #F56C6C;
}

.chart-empty {
  display: flex;
  flex: 1;
  min-height: 280px;
  padding: 12px;
  border-radius: 12px;
  background: linear-gradient(180deg, #fbfcfe 0%, #f7f9fc 100%);
  border: 1px dashed #d7e2ee;
  align-items: center;
  justify-content: center;
  flex-direction: column;
  text-align: center;
}

.chart-empty__icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 46px;
  height: 46px;
  border-radius: 14px;
  color: #409EFF;
  background: #ecf5ff;
}

.chart-empty__title {
  margin-top: 14px;
  color: #303133;
  font-size: 14px;
  font-weight: 600;
}

.chart-empty__desc {
  margin-top: 6px;
  color: #909399;
  font-size: 12px;
  line-height: 1.6;
}

.unavailable-card :deep(.el-card__body) {
  display: flex;
  align-items: flex-start;
  gap: 16px;
  padding: 24px;
}

.unavailable-card__icon {
  width: 52px;
  height: 52px;
  border-radius: 14px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #E6A23C;
  background: #fdf6ec;
}

.unavailable-card__content {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.unavailable-card__title {
  color: #303133;
  font-size: 18px;
  font-weight: 600;
}

.unavailable-card__desc {
  color: #606266;
  line-height: 1.7;
}

.unavailable-card__hint {
  color: #909399;
  font-size: 13px;
}

@media (max-width: 1200px) {
  .stat-row {
    flex-wrap: wrap;
  }

  .stat-row > * {
    flex: 1 1 calc(50% - 8px);
  }

  .command-chart__summary {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 768px) {
  .monitor-header {
    flex-direction: column;
    align-items: flex-start;
  }

  .monitor-header__left,
  .monitor-header__right,
  .monitor-header__summary {
    width: 100%;
  }

  .stat-row > * {
    flex-basis: 100%;
  }
}
</style>
