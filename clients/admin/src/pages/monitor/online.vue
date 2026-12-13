<script setup lang="ts">
import type { EChartsOption } from 'echarts'
/**
 * 在线用户监控页：当前在线会话统计 / 在线用户列表（含强退）/ 最近登录。
 * 数据 30 秒自动刷新（默认开）+ 手动刷新；强退为危险操作需二次确认（权限码 system:monitor:online:kick）。
 */
import type { ComponentPublicInstance } from 'vue'
import { Aim, Avatar, Connection, Failed, Monitor, Refresh, User } from '@element-plus/icons-vue'
import * as echarts from 'echarts/core'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OnlineUserMonitorApi } from '@/api/generated/system'
import chinaGeo from '@/assets/geo/china.json'
import worldGeo from '@/assets/geo/world.json'
import PageContainer from '@/components/layout/PageContainer.vue'
import { useEcharts } from '@/composables/useEcharts'
import { usePagination } from '@/composables/useListHelpers'

// 离线注册地图（ECharts 6 不再内置 geo JSON，由本地静态文件提供）
type GeoJsonInput = NonNullable<Parameters<typeof echarts.registerMap>[1]>
echarts.registerMap('china', chinaGeo as unknown as GeoJsonInput)
echarts.registerMap('world', worldGeo as unknown as GeoJsonInput)

type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 在线会话行（后端 sessions 接口返回） */
interface OnlineSessionRow {
  sessionId: string
  userId: number
  userName?: string
  realName?: string
  ip?: string
  location?: string
  device?: string
  loginTime?: string
  expiredTime?: string
  status?: string
}

/** 最近登录行（后端 login-logs 接口返回，复用登录日志 DTO） */
interface RecentLoginRow {
  id: number
  userId: number
  userName?: string
  loginType?: number
  isSuccess?: boolean
  failReason?: string
  ip?: string
  location?: string
  operatingSystem?: string
  browser?: string
  loginTime?: string
}

/** 地图数据（后端 map-data 接口返回） */
interface MapCity { name?: string, count?: number, isp?: string }
interface MapProvince { name?: string, count?: number, cities?: MapCity[] }
interface MapCountry { name?: string, count?: number }
interface OnlineMapData {
  totalSessions?: number
  locatedSessions?: number
  china?: MapProvince[]
  world?: MapCountry[]
}

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()
const onlineUserMonitorApi = createApi(OnlineUserMonitorApi)

// 统计卡
const stats = ref({ onlineSessions: 0, onlineUsers: 0, todayLogins: 0, todayIndependentUsers: 0, todayFailedLogins: 0 })

// 双 Tab（在线用户 / 最近登录）
const activeTab = ref('online')

// 在线会话列表 + 筛选 + 分页
const onlineUserP = usePagination(10)
const sessionRows = ref<OnlineSessionRow[]>([])
const sessionLoading = ref(false)
const sessionFilter = ref({ ip: '', location: '' })

// 最近登录列表 + 筛选 + 分页
const loginLogP = usePagination(10)
const loginLogRows = ref<RecentLoginRow[]>([])
const loginLogLoading = ref(false)
const loginLogFilter = ref({ userName: '' })

const refreshing = ref(false)
const autoRefresh = ref(true)
const updatedAt = ref('')
let timer: number | null = null

// IP 分布地图（中国/全球切换 + 热门列表）
const mapData = ref<OnlineMapData>({})
const mapView = ref<'china' | 'world'>('china')
const mapLoading = ref(false)
const mapChartRef = ref<HTMLDivElement | null>(null)
const { instance: mapInstance, setOption: mapSetOption } = useEcharts(mapChartRef, { buildOption: buildMapOption })

// 统计卡配置（图标 + 单位）
const statCards = computed(() => [
  { title: t('monitor.online.stats.onlineSessions'), icon: Connection, value: stats.value.onlineSessions, unit: t('monitor.online.stats.unitSession') },
  { title: t('monitor.online.stats.onlineUsers'), icon: User, value: stats.value.onlineUsers, unit: t('monitor.online.stats.unitUser') },
  { title: t('monitor.online.stats.todayLogins'), icon: Avatar, value: stats.value.todayLogins, unit: t('monitor.online.stats.unitSession') },
  { title: t('monitor.online.stats.todayIndependentUsers'), icon: Aim, value: stats.value.todayIndependentUsers, unit: t('monitor.online.stats.unitUser') },
  { title: t('monitor.online.stats.todayFailedLogins'), icon: Failed, value: stats.value.todayFailedLogins, unit: t('monitor.online.stats.unitSession') },
])

/** 当前视图是否有可展示数据（无则地图区显示降级文案，不报错） */
const hasMapData = computed(() => {
  const list = mapView.value === 'china' ? (mapData.value.china ?? []) : (mapData.value.world ?? [])
  return (mapData.value.locatedSessions ?? 0) > 0 && list.length > 0
})

/** 热门位置（取 Top 省份 + 其头部城市/运营商，供地图下热门提示行） */
const hotPlaces = computed(() => {
  return (mapData.value.china ?? [])
    .slice(0, 4)
    .map((p) => {
      const city = p.cities?.[0]
      const spot = city ? `${p.name} ${city.name}` : p.name
      return { key: p.name, text: `${spot}${city?.isp ? ` ${city.isp}` : ''} · ${p.count ?? 0}` }
    })
})

/** 拉取统计卡 */
async function loadStats() {
  try {
    const res = await onlineUserMonitorApi.apiAdminMonitorOnlineStatsGet()
    const data = res.data as unknown as {
      onlineSessions?: number
      onlineUsers?: number
      todayLogins?: number
      todayIndependentUsers?: number
      todayFailedLogins?: number
    }
    stats.value = {
      onlineSessions: data.onlineSessions ?? 0,
      onlineUsers: data.onlineUsers ?? 0,
      todayLogins: data.todayLogins ?? 0,
      todayIndependentUsers: data.todayIndependentUsers ?? 0,
      todayFailedLogins: data.todayFailedLogins ?? 0,
    }
  }
  catch {
    // 统计失败不阻断列表，但与列表不同给出轻提示（不静默吞错）
    proxy.$message?.({ type: 'warning', message: t('monitor.online.loadFail'), duration: 2000 })
  }
}

/** 在线会话：应用筛选（重置到第 1 页再查询，避免缩页后停在空页） */
function searchSessions() {
  onlineUserP.p.pageIndex = 1
  loadSessions()
}

/** 最近登录：应用筛选（同上） */
function searchLoginLogs() {
  loginLogP.p.pageIndex = 1
  loadLoginLogs()
}

/** 拉取在线会话列表 */
async function loadSessions() {
  if (sessionLoading.value)
    return // 防重入（30s 轮询与手动/筛选并发时不再叠发）
  sessionLoading.value = true
  try {
    const res = await onlineUserMonitorApi.apiAdminMonitorOnlineSessionsGet(
      sessionFilter.value.ip || undefined,
      sessionFilter.value.location || undefined,
      onlineUserP.p.pageIndex,
      onlineUserP.p.pageSize,
    )
    const headers = res.headers?.['x-pagination'] as string | undefined
    if (headers)
      onlineUserP.setFromHeaders(headers)
    const raw = res.data as unknown as Array<Record<string, unknown>>
    sessionRows.value = Array.isArray(raw) ? (raw as unknown as OnlineSessionRow[]) : []
  }
  catch {
    proxy.$message?.({ type: 'warning', message: t('monitor.online.loadSessFail'), duration: 2000 })
  }
  finally {
    sessionLoading.value = false
  }
}

/** 拉取最近登录列表 */
async function loadLoginLogs() {
  if (loginLogLoading.value)
    return // 防重入
  loginLogLoading.value = true
  try {
    const res = await onlineUserMonitorApi.apiAdminMonitorOnlineLoginLogsGet(
      loginLogFilter.value.userName || undefined,
      loginLogP.p.pageIndex,
      loginLogP.p.pageSize,
    )
    const headers = res.headers?.['x-pagination'] as string | undefined
    if (headers)
      loginLogP.setFromHeaders(headers)
    const raw = res.data as unknown as Array<Record<string, unknown>>
    loginLogRows.value = Array.isArray(raw) ? (raw as unknown as RecentLoginRow[]) : []
  }
  catch {
    proxy.$message?.({ type: 'warning', message: t('monitor.online.loadLogFail'), duration: 2000 })
  }
  finally {
    loginLogLoading.value = false
  }
}

/** 拉取 IP 分布地图数据（统计/列表共用 30s 轮询） */
async function loadMapData() {
  if (mapLoading.value)
    return // 防重入
  mapLoading.value = true
  try {
    const res = await onlineUserMonitorApi.apiAdminMonitorOnlineMapDataGet()
    mapData.value = (res.data ?? {}) as OnlineMapData
    mapSetOption()
  }
  catch {
    proxy.$message?.({ type: 'warning', message: t('monitor.online.map.loadFail'), duration: 2000 })
  }
  finally {
    mapLoading.value = false
  }
}

/** 构建地图 EChartsOption（读 mapData/mapView 实时数据） */
function buildMapOption(): EChartsOption {
  const view = mapView.value
  const located = mapData.value
  const items = (view === 'china' ? (located.china ?? []) : (located.world ?? []))
    .map((i: { name?: string, count?: number }) => ({ name: i.name ?? '', value: i.count ?? 0 }))
  const max = Math.max(1, ...items.map(i => i.value))

  return {
    tooltip: {
      trigger: 'item',
      formatter: mapTooltip,
    },
    visualMap: {
      min: 0,
      max,
      left: 'left',
      bottom: 10,
      text: [String(max), '0'],
      itemWidth: 14,
      itemHeight: 90,
      inRange: { color: ['#e6f2ff', '#7fc1ff', '#2f7fe0', '#0b3e8c'] },
    },
    series: [{
      type: 'map',
      map: view,
      roam: true,
      label: { show: true, fontSize: 9, color: '#707783' },
      itemStyle: { areaColor: '#f3f7fb', borderColor: '#c9d6e2', borderWidth: 0.6 },
      emphasis: {
        label: { show: true, fontWeight: 'bold', color: '#333' },
        itemStyle: { areaColor: '#ffd666' },
      },
      select: { disabled: true },
      data: items,
    }],
  }
}

/** 地图 tooltip：中国视图带城市明细（名称 + 运营商 + 数量），全球视图只显示国家计数 */
function mapTooltip(params: unknown): string {
  const view = mapView.value
  const name = (params as { name?: string } | undefined)?.name
  if (!name)
    return ''
  const countLabel = t('monitor.online.stats.onlineSessions')
  if (view === 'china') {
    const province = mapData.value.china?.find(p => p.name === name)
    if (!province)
      return `<b>${name}</b><br/>${countLabel}: 0`
    const cities = (province.cities ?? [])
      .slice(0, 5)
      .map(c => `${c.name ?? '--'}${c.isp ? ` ${c.isp}` : ''} · ${c.count ?? 0}`)
      .join('<br/>')
    return `<b>${province.name}</b><br/>${countLabel}: ${province.count ?? 0}${cities ? `<br/>${cities}` : ''}`
  }
  const country = mapData.value.world?.find(c => c.name === name)
  return `<b>${name}</b><br/>${countLabel}: ${country?.count ?? 0}`
}

/** 切换中国/全球视图（重绘 + 重置视角） */
function switchMapView() {
  mapSetOption()
  mapInstance.value?.dispatchAction({ type: 'restore' })
}

/** 重置地图缩放/平移 */
function resetMapView() {
  mapInstance.value?.dispatchAction({ type: 'restore' })
}

/** 强退指定会话（危险操作，二次确认 + kick 权限；后端按 sessionId 反查归属） */
async function handleKick(row: OnlineSessionRow) {
  const confirmed = await ElMessageBox.confirm(
    t('monitor.online.kickConfirmMsg'),
    t('monitor.online.kickConfirmTitle'),
    { confirmButtonText: t('monitor.online.kick'), cancelButtonText: t('common.cancel'), type: 'warning' },
  ).then(() => true).catch(() => false)
  if (!confirmed)
    return

  try {
    await onlineUserMonitorApi.apiAdminMonitorOnlineSessionsSessionIdDelete(row.sessionId)
    ElMessage.success(t('monitor.online.kickSuccess'))
    // 强退后刷新统计 + 列表
    loadStats()
    loadSessions()
  }
  catch {
    // 403/错误提示由 http.ts 统一处理
  }
}

/** 手动刷新 */
async function handleRefresh() {
  refreshing.value = true
  try {
    await Promise.all([loadStats(), loadSessions(), loadLoginLogs(), loadMapData()])
    updatedAt.value = new Date().toLocaleTimeString()
  }
  finally {
    refreshing.value = false
  }
}

/** 30 秒自动刷新开关 */
function toggleAutoRefresh() {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
  if (autoRefresh.value) {
    timer = window.setInterval(handleRefresh, 30_000)
  }
}

onMounted(() => {
  loadStats()
  loadSessions()
  loadLoginLogs()
  loadMapData()
  updatedAt.value = new Date().toLocaleTimeString()
  if (autoRefresh.value) {
    timer = window.setInterval(handleRefresh, 30_000)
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
  <PageContainer :title="t('monitor.online.title')">
    <!-- 顶部状态栏 -->
    <div class="monitor-header">
      <div class="monitor-header__left">
        <span class="monitor-header__icon">
          <el-icon aria-hidden="true"><Monitor /></el-icon>
        </span>
        <span class="monitor-header__title">{{ t('monitor.online.title') }}</span>
        <span class="monitor-header__sub">{{ t('monitor.online.sessionAndLoginInfo') }}</span>
      </div>
      <div class="monitor-header__right">
        <span v-if="updatedAt" class="monitor-header__time">{{ t('monitor.online.updatedAt') }} {{ updatedAt }}</span>
        <el-switch
          v-model="autoRefresh"
          :active-text="t('monitor.online.autoRefresh')"
          inline-prompt
          style="--el-switch-on-color: #409EFF"
          @change="toggleAutoRefresh"
        />
        <el-button type="primary" :icon="Refresh" :loading="refreshing" @click="handleRefresh">
          {{ t('monitor.online.refresh') }}
        </el-button>
      </div>
    </div>

    <!-- 五个统计卡 -->
    <el-row :gutter="16" class="monitor-row">
      <el-col
        v-for="card in statCards"
        :key="card.title"
        :xs="12"
        :sm="12"
        :md="8"
        :lg="4"
      >
        <el-card shadow="hover" class="stat-card">
          <div class="stat-card__top">
            <el-icon class="stat-card__icon" aria-hidden="true">
              <component :is="card.icon" />
            </el-icon>
            <span class="stat-card__title">{{ card.title }}</span>
          </div>
          <div class="stat-card__value">
            {{ card.value }}<span v-if="card.unit" class="stat-card__unit">{{ card.unit }}</span>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- IP 分布地图（中国/全球切换 + 热门位置） -->
    <el-card v-loading="mapLoading" shadow="never" class="monitor-row">
      <div class="map-bar">
        <el-radio-group v-model="mapView" size="small" @change="switchMapView">
          <el-radio-button value="china">
            {{ t('monitor.online.map.viewChina') }}
          </el-radio-button>
          <el-radio-button value="world">
            {{ t('monitor.online.map.viewWorld') }}
          </el-radio-button>
        </el-radio-group>
        <span class="map-bar__located">
          {{ t('monitor.online.map.located', { located: mapData.locatedSessions ?? 0, total: mapData.totalSessions ?? 0 }) }}
        </span>
        <div class="map-bar__right">
          <el-button size="small" plain @click="resetMapView">
            {{ t('monitor.online.map.resetView') }}
          </el-button>
        </div>
      </div>
      <div ref="mapChartRef" class="map-chart" />
      <div v-if="!hasMapData" class="map-empty">
        {{ t('monitor.online.map.empty') }}
      </div>
      <div class="map-hot">
        <template v-if="hotPlaces.length">
          <span class="map-hot__label">{{ t('monitor.online.map.hot') }}:</span>
          <span v-for="item in hotPlaces" :key="item.key" class="map-hot__item">{{ item.text }}</span>
        </template>
      </div>
    </el-card>

    <!-- 双 Tab：在线用户 / 最近登录 -->
    <el-card shadow="never" class="monitor-row">
      <el-tabs v-model="activeTab">
        <!-- 在线用户 Tab：会话列表 + 强退 -->
        <el-tab-pane :label="t('monitor.online.onlineTab')" name="online">
          <div class="tab-filter">
            <el-input
              v-model="sessionFilter.ip"
              :placeholder="t('monitor.online.searchPlaceholderIp')"
              clearable
              class="tab-filter__item"
              @keyup.enter="searchSessions"
            />
            <el-input
              v-model="sessionFilter.location"
              :placeholder="t('monitor.online.searchPlaceholderLocation')"
              clearable
              class="tab-filter__item"
              @keyup.enter="searchSessions"
            />
            <el-button type="primary" plain @click="searchSessions">
              {{ t('monitor.server.refresh') }}
            </el-button>
          </div>
          <el-table
            v-loading="sessionLoading"
            :data="sessionRows"
            stripe
            empty-text="--"
            size="default"
            :default-sort="{ prop: 'loginTime', order: 'descending' }"
          >
            <el-table-column :label="t('monitor.online.account')" min-width="130" show-overflow-tooltip>
              <template #default="{ row }">
                <div class="row-account">
                  <span class="row-account__name">{{ row.userName || '--' }}</span>
                  <span v-if="row.realName" class="row-account__real">{{ row.realName }}</span>
                </div>
              </template>
            </el-table-column>
            <el-table-column :label="t('monitor.online.status')" width="90">
              <template #default>
                <span class="status-tag is-online">{{ t('monitor.online.online') }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="ip" :label="t('monitor.online.ip')" min-width="130" show-overflow-tooltip />
            <el-table-column prop="location" :label="t('monitor.online.location')" min-width="150" show-overflow-tooltip>
              <template #default="{ row }">
                {{ row.location || '--' }}
              </template>
            </el-table-column>
            <el-table-column prop="device" :label="t('monitor.online.device')" min-width="150" show-overflow-tooltip />
            <el-table-column prop="loginTime" :label="t('monitor.online.loginTime')" min-width="170" sortable show-overflow-tooltip />
            <el-table-column :label="t('monitor.online.operations')" width="100" fixed="right">
              <template #default="{ row }">
                <el-button v-permission="'system:monitor:online:kick'" type="danger" link :icon="Failed" @click="handleKick(row)">
                  {{ t('monitor.online.kick') }}
                </el-button>
              </template>
            </el-table-column>
          </el-table>
          <div class="table-footer">
            <el-pagination
              background
              layout="total, prev, pager, next"
              :total="onlineUserP.p.totalCount"
              :page-size="onlineUserP.p.pageSize"
              :current-page="onlineUserP.p.pageIndex"
              @current-change="(v: number) => onlineUserP.onCurrentChange(v, loadSessions)"
            />
          </div>
        </el-tab-pane>

        <!-- 最近登录 Tab：成功 + 失败记录 -->
        <el-tab-pane :label="t('monitor.online.loginLogTab')" name="recent">
          <div class="tab-filter">
            <el-input
              v-model="loginLogFilter.userName"
              :placeholder="t('monitor.online.searchPlaceholderUserName')"
              clearable
              class="tab-filter__item"
              @keyup.enter="searchLoginLogs"
            />
            <el-button type="primary" plain @click="searchLoginLogs">
              {{ t('monitor.server.refresh') }}
            </el-button>
          </div>
          <el-table
            v-loading="loginLogLoading"
            :data="loginLogRows"
            stripe
            empty-text="--"
            size="default"
            :default-sort="{ prop: 'loginTime', order: 'descending' }"
          >
            <el-table-column prop="userName" :label="t('monitor.online.account')" min-width="130" show-overflow-tooltip />
            <el-table-column :label="t('monitor.online.result')" width="100">
              <template #default="{ row }">
                <span class="status-tag" :class="row.isSuccess ? 'is-online' : 'is-offline'">
                  {{ row.isSuccess ? t('monitor.online.resultSuccess') : t('monitor.online.resultFail') }}
                </span>
              </template>
            </el-table-column>
            <el-table-column prop="loginTime" :label="t('monitor.online.loginTime')" min-width="170" sortable show-overflow-tooltip />
            <el-table-column prop="ip" :label="t('monitor.online.ip')" min-width="130" show-overflow-tooltip />
            <el-table-column :label="t('monitor.online.location')" min-width="150" show-overflow-tooltip>
              <template #default="{ row }">
                {{ row.location || '--' }}
              </template>
            </el-table-column>
            <el-table-column :label="t('monitor.online.failReason')" min-width="160" show-overflow-tooltip>
              <template #default="{ row }">
                {{ row.isSuccess ? t('monitor.online.loginSuccess') : (row.failReason || '--') }}
              </template>
            </el-table-column>
            <el-table-column :label="t('monitor.online.device')" min-width="140" show-overflow-tooltip>
              <template #default="{ row }">
                {{ row.browser && row.operatingSystem ? `${row.browser} · ${row.operatingSystem}` : '--' }}
              </template>
            </el-table-column>
          </el-table>
          <div class="table-footer">
            <el-pagination
              background
              layout="total, prev, pager, next"
              :total="loginLogP.p.totalCount"
              :page-size="loginLogP.p.pageSize"
              :current-page="loginLogP.p.pageIndex"
              @current-change="(v: number) => loginLogP.onCurrentChange(v, loadLoginLogs)"
            />
          </div>
        </el-tab-pane>
      </el-tabs>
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
.monitor-header__left { display: flex; align-items: center; gap: 8px; }
.monitor-header__icon { color: #409EFF; font-size: 18px; display: inline-flex; }
.monitor-header__title { font-size: 15px; font-weight: 600; color: #303133; }
.monitor-header__sub { color: #909399; font-size: 12px; }
.monitor-header__right { display: flex; align-items: center; gap: 12px; }
.monitor-header__time { color: #909399; font-size: 12px; }

.status-tag {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 3px;
  font-size: 12px;
  line-height: 20px;
}
.status-tag.is-online { color: #67C23A; background: #f0f9eb; }
.status-tag.is-offline { color: #909399; background: #f4f4f5; }

.monitor-row { margin-bottom: 16px; }
.stat-card { min-height: 96px; }
.stat-card__top { display: flex; align-items: center; gap: 8px; min-width: 0; }
.stat-card__icon { font-size: 18px; color: #409EFF; }
.stat-card__title { color: #909399; font-size: 13px; line-height: 1.5; }
.stat-card__value { font-size: 28px; font-weight: 600; margin: 10px 0 0; color: #303133; line-height: 1.2; letter-spacing: -0.5px; font-variant-numeric: tabular-nums; }
.stat-card__unit { font-size: 13px; font-weight: 400; color: #909399; margin-left: 3px; }

.tab-filter { display: flex; gap: 12px; margin-bottom: 14px; flex-wrap: wrap; }
.tab-filter__item { width: 220px; }

.row-account { display: flex; align-items: center; gap: 6px; }
.row-account__name { font-weight: 500; }
.row-account__real { color: #909399; font-size: 12px; }

.table-footer { display: flex; justify-content: flex-end; margin-top: 12px; }

.map-bar { display: flex; align-items: center; gap: 16px; flex-wrap: wrap; margin-bottom: 10px; }
.map-bar__located { color: #606266; font-size: 13px; }
.map-bar__right { margin-left: auto; }
.map-chart { height: 420px; width: 100%; position: relative; }
.map-empty {
  position: absolute;
  inset: 0;
  margin: auto;
  width: max-content;
  height: 32px;
  line-height: 32px;
  color: #909399;
  font-size: 13px;
}
.map-hot { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; margin-top: 10px; }
.map-hot__label { color: #606266; font-size: 13px; font-weight: 500; }
.map-hot__item { color: #409EFF; font-size: 13px; background: #ecf5ff; border-radius: 3px; padding: 2px 10px; }

@media (max-width: 768px) {
  .monitor-header { flex-direction: column; align-items: flex-start; }
  .tab-filter__item { width: 100%; }
}
</style>
