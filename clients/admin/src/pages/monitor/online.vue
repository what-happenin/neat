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
import { computed, getCurrentInstance, nextTick, onBeforeUnmount, onMounted, ref } from 'vue'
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

/**
 * 全球视图常用国家英中映射（ECharts nameMap：key 必须与 world.json feature name 完全一致，已逐一核验 57 国；
 * 未收录国家保持英文原名，不臆造译名）
 */
const WORLD_NAME_MAP: Record<string, string> = {
  'China': '中国',
  'United States': '美国',
  'Japan': '日本',
  'United Kingdom': '英国',
  'Germany': '德国',
  'France': '法国',
  'Italy': '意大利',
  'Spain': '西班牙',
  'Portugal': '葡萄牙',
  'Netherlands': '荷兰',
  'Belgium': '比利时',
  'Switzerland': '瑞士',
  'Austria': '奥地利',
  'Sweden': '瑞典',
  'Norway': '挪威',
  'Finland': '芬兰',
  'Denmark': '丹麦',
  'Poland': '波兰',
  'Ukraine': '乌克兰',
  'Greece': '希腊',
  'Ireland': '爱尔兰',
  'Hungary': '匈牙利',
  'Russia': '俄罗斯',
  'Turkey': '土耳其',
  'Korea': '韩国',
  'Mongolia': '蒙古',
  'Kazakhstan': '哈萨克斯坦',
  'India': '印度',
  'Pakistan': '巴基斯坦',
  'Bangladesh': '孟加拉国',
  'Nepal': '尼泊尔',
  'Sri Lanka': '斯里兰卡',
  'Myanmar': '缅甸',
  'Thailand': '泰国',
  'Vietnam': '越南',
  'Philippines': '菲律宾',
  'Malaysia': '马来西亚',
  'Indonesia': '印度尼西亚',
  'Singapore': '新加坡',
  'Iran': '伊朗',
  'Saudi Arabia': '沙特阿拉伯',
  'Israel': '以色列',
  'United Arab Emirates': '阿联酋',
  'Egypt': '埃及',
  'South Africa': '南非',
  'Canada': '加拿大',
  'Mexico': '墨西哥',
  'Brazil': '巴西',
  'Argentina': '阿根廷',
  'Chile': '智利',
  'Colombia': '哥伦比亚',
  'Peru': '秘鲁',
  'Cuba': '古巴',
  'Australia': '澳大利亚',
  'New Zealand': '新西兰',
  'Iceland': '冰岛',
  'Luxembourg': '卢森堡',
}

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

// 右侧列表表格最大高度：让整页一屏放得下，表格区内部滚动（随窗口缩放自适应）
const tableMaxHeight = ref(360)
function fitTableHeight() {
  tableMaxHeight.value = Math.max(200, window.innerHeight - 470)
}

// IP 分布地图（中国/全球切换 + 热门列表）
const mapData = ref<OnlineMapData>({})
const mapView = ref<'china' | 'world'>('china')
const mapLoading = ref(false)
const mapRenderError = ref(false)
// 全球视图国家名默认隐藏（密集难看），开关打开才显示
const showWorldLabels = ref(false)
const mapChartRef = ref<HTMLDivElement | null>(null)
const { instance: mapInstance, setOption: mapSetOption } = useEcharts(mapChartRef, { buildOption: buildMapOption })

// 统计卡配置（图标 + 单位 + 主题色：图标底块用色值的 10% 透明度）
const statCards = computed(() => [
  { title: t('monitor.online.stats.onlineSessions'), icon: Connection, value: stats.value.onlineSessions, unit: t('monitor.online.stats.unitSession'), color: '#409EFF' },
  { title: t('monitor.online.stats.onlineUsers'), icon: User, value: stats.value.onlineUsers, unit: t('monitor.online.stats.unitUser'), color: '#67C23A' },
  { title: t('monitor.online.stats.todayLogins'), icon: Avatar, value: stats.value.todayLogins, unit: t('monitor.online.stats.unitSession'), color: '#E6A23C' },
  { title: t('monitor.online.stats.todayIndependentUsers'), icon: Aim, value: stats.value.todayIndependentUsers, unit: t('monitor.online.stats.unitUser'), color: '#8B5CF6' },
  { title: t('monitor.online.stats.todayFailedLogins'), icon: Failed, value: stats.value.todayFailedLogins, unit: t('monitor.online.stats.unitSession'), color: '#F56C6C' },
])

/**
 * 全球视图默认常显国名（会话数 Top 主流国家；无论有无数据都显示名称，避免空数据时全球地图无任何国名，
 * 开关打开后显示 world.json 全部国名）。name 与 world.json feature 一致。
 */
const MAIN_COUNTRIES = [
  'China', 
'United States', 
'Japan', 
'United Kingdom', 
'Germany', 
'France',
  'Russia', 
'India', 
'Korea', 
'Singapore', 
'Australia', 
'Canada', 
'Brazil',
  'South Africa', 
'Egypt', 
'Saudi Arabia', 
'Indonesia', 
'Thailand', 
'Mexico', 
'Turkey',
]

/** 当前视图是否有可展示数据（无则地图区显示降级文案，不报错）。全球视图常显主流国名，不需要降级文案 */
const hasMapData = computed(() => {
  if (mapRenderError.value)
    return false
  if (mapView.value === 'world')
    return true
  const list = mapData.value.china ?? []
  return (mapData.value.locatedSessions ?? 0) > 0 && list.length > 0
})

/** 热门位置（取 Top 省份 + 其头部城市/运营商，供地图下热门提示行） */
const hotPlaces = computed(() => {
  if (mapRenderError.value || mapView.value !== 'china') {
    return []
  }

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
  }
  catch {
    proxy.$message?.({ type: 'warning', message: t('monitor.online.map.loadFail'), duration: 2000 })
  }
  finally {
    mapLoading.value = false
  }

  await renderMapOption()
}

/** 构建地图 EChartsOption（读 mapData/mapView 实时数据） */
function buildMapOption(): EChartsOption {
  const view = mapView.value
  const located = mapData.value
  const isChina = view === 'china'
  // 中国视图数据 = 省份；全球视图数据 = 主流国家（无数据补 0，保证国名常显）+ 其余有数据国家。
  // 注意：带 nameMap 时 data 项 name 必须用 nameMap 后的显示名（中文），否则匹配不到区域、不着色（SSR 实证）
  let items: Array<{ name: string, value: number }>
  if (isChina) {
    items = (located.china ?? [])
      .map((i: { name?: string, count?: number }) => ({ name: i.name ?? '', value: i.count ?? 0 }))
  }
  else {
    const byName = new Map<string, number>()
    for (const c of located.world ?? []) {
      if (!c.name)
        continue
      const zh = WORLD_NAME_MAP[c.name] ?? c.name
      byName.set(zh, c.count ?? 0)
    }
    items = MAIN_COUNTRIES.map((en) => {
      const zh = WORLD_NAME_MAP[en] ?? en
      return { name: zh, value: byName.get(zh) ?? 0 }
    })
    items.push(
      ...(located.world ?? [])
        .filter((c): c is MapCountry & { name: string } => !!c.name && !MAIN_COUNTRIES.includes(c.name))
        .map(c => ({ name: WORLD_NAME_MAP[c.name] ?? c.name, value: c.count ?? 0 })),
    )
  }
  const max = Math.max(1, ...items.map(i => i.value))
  // 中国视图始终全显；全球视图默认只显示主流国名（开关打开显示全部国名）
  const showAllWorldLabels = isChina || showWorldLabels.value
  // 主流国名的最终显示名集合（formatter 收到的 name 是 nameMap 后中文，按显示名白名单过滤）
  const mainLabelNames = isChina
    ? null
    : new Set(MAIN_COUNTRIES.map(en => WORLD_NAME_MAP[en] ?? en))

  return {
    tooltip: {
      trigger: 'item',
      formatter: mapTooltip,
    },
    // 不用 visualMap：实证在 ECharts 6 地图系列上不生效（所有区域保持底色），改由 data 项级 areaColor 着色 + HTML 图例
    series: [{
      type: 'map',
      map: view,
      roam: true,
      zoom: isChina ? 1.6 : 1.3,
      center: isChina ? [104.2, 35.8] : undefined,
      scaleLimit: { min: 1, max: 10 },
      // label.show 必须为 true（formatter 只在显示状态下生效），用 formatter 把非主流国名置空不渲染：
      // 已验证 ECharts 6 map 系列「数据项级 label.show 覆盖 series.show=false」不生效，只能走 formatter。
      // formatter 恒下发（merge setOption 不会残留旧配置），内部按当前开关状态判断
      label: {
        show: true,
        fontSize: 10,
        color: '#4a5568',
        formatter: (p: { name?: string }) => {
          if (showAllWorldLabels || !mainLabelNames || !p.name)
            return p.name ?? ''
          return mainLabelNames.has(p.name) ? p.name : ''
        },
      },
      // 全球视图常用国家显示中文（key 已逐一核验与 world.json 一致，未收录保持英文）
      nameMap: isChina ? undefined : WORLD_NAME_MAP,
      itemStyle: { borderColor: '#c9d6e2', borderWidth: 0.6 },
      emphasis: {
        label: { show: true, fontWeight: 'bold', color: '#333' },
        itemStyle: { areaColor: '#ffd666' },
      },
      select: { disabled: true },
      // 数据项级着色：value 按 max 分档取色（无数据保持浅底色）
      data: items.map(it => ({
        ...it,
        itemStyle: { areaColor: areaColorByValue(it.value, max) },
      })),
    }],
  }
}

/** 地图颜色分档：value 0 用浅底色，≥1 按 0~max 折入 4 档蓝 */
function areaColorByValue(value: number, max: number): string {
  if (!value || max <= 0)
    return '#f3f7fb'
  const palette = ['#e6f2ff', '#7fc1ff', '#2f7fe0', '#0b3e8c']
  const t = Math.min(1, value / max)
  return palette[Math.min(palette.length - 1, Math.floor(t * palette.length))]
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
  const country = mapData.value.world?.find(c => c.name === toWorldEnglish(name))
  const display = toWorldChinese(toWorldEnglish(name))
  return `<b>${display}</b><br/>${countLabel}: ${country?.count ?? 0}`
}

/** 世界视图名称归一：中→英（反查映射），未知保持原样 */
function toWorldEnglish(name: string): string {
  const entry = Object.entries(WORLD_NAME_MAP).find(([, zh]) => zh === name)
  return entry ? entry[0] : name
}

/** 世界视图显示名：英→中（nameMap 同源），未知保持英文 */
function toWorldChinese(name: string): string {
  return WORLD_NAME_MAP[name] ?? name
}

/** 切换中国/全球视图：全量替换 option（notMerge 避免旧中心/缩放在切换后残留，也不触发 restore 弹回） */
function switchMapView() {
  void renderMapOption(true)
}

/** 重置地图缩放/平移（恢复到当前视图的初始 zoom/center） */
function resetMapView() {
  mapInstance.value?.dispatchAction({ type: 'restore' })
}

/** 单独收敛地图重绘：渲染异常不再误报成接口失败，并在成功重绘后清空降级状态。 */
async function renderMapOption(notMerge = false) {
  try {
    await nextTick()
    if (notMerge) {
      mapInstance.value?.setOption(buildMapOption(), true)
    }
    else {
      mapSetOption()
    }
    mapRenderError.value = false
  }
  catch (error) {
    mapRenderError.value = true
    console.error('[monitor.online] map render failed', error)
  }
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
  fitTableHeight()
  window.addEventListener('resize', fitTableHeight)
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
  window.removeEventListener('resize', fitTableHeight)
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

    <!-- 五个统计卡（flex 等宽一行铺满）：左侧主题色图标块 + 右侧标题/数值 -->
    <div class="stat-row monitor-row">
      <el-card
        v-for="card in statCards"
        :key="card.title"
        shadow="hover"
        class="stat-card"
      >
        <div
          class="stat-card__icon-wrap"
          :style="{ background: `${card.color}1A`, color: card.color }"
          aria-hidden="true"
        >
          <el-icon :size="22">
            <component :is="card.icon" />
          </el-icon>
        </div>
        <div class="stat-card__body">
          <div class="stat-card__title">
            {{ card.title }}
          </div>
          <div class="stat-card__value">
            {{ card.value }}<span v-if="card.unit" class="stat-card__unit">{{ card.unit }}</span>
          </div>
        </div>
      </el-card>
    </div>

    <!-- 地图（左 2/3）+ 在线用户/最近登录（右 1/3）：行高锁定为视口余量，整页一屏不滚动 -->
    <el-row :gutter="16" class="monitor-row monitor-row--main">
      <el-col :xs="24" :lg="16">
        <el-card v-loading="mapLoading" shadow="never" class="map-card">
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
            <!-- 全球视图：默认隐藏密集国家名，开关打开才显示 -->
            <el-switch
              v-if="mapView === 'world'"
              v-model="showWorldLabels"
              size="small"
              inline-prompt
              :active-text="t('monitor.online.map.showAllLabels')"
              @change="renderMapOption()"
            />
            <div class="map-bar__right">
              <span class="map-legend" aria-hidden="true">
                <span class="map-legend__label">0</span>
                <span class="map-legend__bar" />
                <span class="map-legend__label">{{ mapData.locatedSessions ?? 0 }}</span>
              </span>
              <el-button size="small" plain @click="resetMapView">
                {{ t('monitor.online.map.resetView') }}
              </el-button>
            </div>
          </div>
          <div
            v-show="hasMapData"
            ref="mapChartRef"
            class="map-chart"
          />
          <div v-if="!hasMapData" class="map-empty">
            {{ t('monitor.online.map.empty') }}
          </div>
          <div v-if="hasMapData && hotPlaces.length" class="map-hot">
            <span class="map-hot__label">{{ t('monitor.online.map.hot') }}:</span>
            <span v-for="item in hotPlaces" :key="item.key" class="map-hot__item">{{ item.text }}</span>
          </div>
        </el-card>
      </el-col>

      <el-col :xs="24" :lg="8">
        <!-- 双 Tab：在线用户 / 最近登录 -->
        <el-card shadow="never" class="list-card">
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
                size="small"
                table-layout="fixed"
                :max-height="tableMaxHeight"
                :default-sort="{ prop: 'loginTime', order: 'descending' }"
              >
                <!-- 账号信息宽列：账号 / IP·位置 / 设备·时间 折叠在一列，避免窄容器横滚 -->
                <el-table-column :label="t('monitor.online.accountInfo')" show-overflow-tooltip>
                  <template #default="{ row }">
                    <div class="row-account">
                      <span class="row-account__name">{{ row.userName || '--' }}</span>
                      <span v-if="row.realName" class="row-account__real">{{ row.realName }}</span>
                      <span class="status-tag is-online">{{ t('monitor.online.online') }}</span>
                    </div>
                    <div class="row-line">
                      <span class="row-meta">
                        <span class="row-label">{{ t('monitor.online.ip') }}</span>
                        <span class="row-value">{{ row.ip || '--' }}</span>
                      </span>
                      <span v-if="row.location" class="row-meta row-meta--sep">{{ row.location }}</span>
                    </div>
                    <div class="row-line row-line--muted">
                      <span v-if="row.device" class="row-meta">{{ row.device }}</span>
                      <span class="row-meta row-meta--time">{{ row.loginTime }}</span>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column :label="t('monitor.online.operations')" width="80" align="center">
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
                size="small"
                table-layout="fixed"
                :max-height="tableMaxHeight"
                :default-sort="{ prop: 'loginTime', order: 'descending' }"
              >
                <!-- 账号信息宽列：账号 + 结果 + 失败原因 + IP/位置折叠在一列（自适应撑满，登录时间列定宽） -->
                <el-table-column :label="t('monitor.online.accountInfo')" show-overflow-tooltip>
                  <template #default="{ row }">
                    <div class="row-account">
                      <span class="row-account__name">{{ row.userName || '--' }}</span>
                      <span
                        v-if="row.isSuccess !== undefined"
                        class="status-tag"
                        :class="row.isSuccess ? 'is-online' : 'is-offline'"
                      >
                        {{ row.isSuccess ? t('monitor.online.resultSuccess') : t('monitor.online.resultFail') }}
                      </span>
                    </div>
                    <div
                      class="row-sub"
                      :class="row.isSuccess === undefined ? 'is-plain' : (row.isSuccess ? 'is-success' : 'is-fail')"
                    >
                      {{ row.isSuccess === undefined ? '--' : (row.isSuccess ? t('monitor.online.loginSuccess') : (row.failReason || '--')) }}
                    </div>
                    <div class="row-line">
                      <span class="row-meta">
                        <span class="row-label">{{ t('monitor.online.ip') }}</span>
                        <span class="row-value">{{ row.ip || '--' }}</span>
                      </span>
                      <span v-if="row.location" class="row-meta row-meta--sep">{{ row.location }}</span>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column :label="t('monitor.online.loginTime')" width="150" show-overflow-tooltip>
                  <template #default="{ row }">
                    <div class="row-main">
                      {{ row.loginTime }}
                    </div>
                    <div class="row-sub">
                      {{ row.browser && row.operatingSystem ? `${row.browser} · ${row.operatingSystem}` : '--' }}
                    </div>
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
      </el-col>
    </el-row>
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
  padding: 8px 14px;
  margin-bottom: 10px;
}
.monitor-header__left { display: flex; align-items: center; gap: 8px; }
.monitor-header__icon { color: #409EFF; font-size: 18px; display: inline-flex; }
.monitor-header__title { font-size: 15px; font-weight: 600; color: #303133; }
.monitor-header__sub { color: #909399; font-size: 12px; }
.monitor-header__right { display: flex; align-items: center; gap: 12px; }
.monitor-header__time { color: #909399; font-size: 12px; }

.status-tag {
  display: inline-block;
  padding: 1px 8px;
  border-radius: 999px;
  font-size: 11px;
  line-height: 18px;
  flex: none;
}
.status-tag.is-online { color: #67C23A; background: #f0f9eb; }
.status-tag.is-offline { color: #909399; background: #f4f4f5; }

.monitor-row { margin-bottom: 10px; }
/* 地图+列表主行：锁定为「视口余量」高度，整页一屏不必外滚 */
.monitor-row--main { height: calc(100vh - 282px); min-height: 420px; }

/* 5 张统计卡：flex 等宽一行铺满（gutter 16px 与下方 el-row 一致） */
.stat-row { display: flex; gap: 16px; }
.stat-row > * { flex: 1; min-width: 0; }
.stat-card { min-height: 78px; }
.stat-card :deep(.el-card__body) { display: flex; align-items: center; gap: 12px; padding: 12px 16px; }
.stat-card__icon-wrap {
  flex: none;
  width: 38px;
  height: 38px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}
.stat-card__body { flex: 1; min-width: 0; }
.stat-card__title { color: #909399; font-size: 12px; line-height: 1.4; }
.stat-card__value { font-size: 21px; font-weight: 600; margin-top: 2px; color: #303133; line-height: 1.2; letter-spacing: -0.5px; font-variant-numeric: tabular-nums; }
.stat-card__unit { font-size: 12px; font-weight: 400; color: #909399; margin-left: 3px; }

.tab-filter { display: flex; gap: 8px; margin-bottom: 10px; flex-wrap: wrap; }
.tab-filter__item { flex: 1; min-width: 110px; }

.row-account { display: flex; align-items: center; gap: 6px; flex-wrap: wrap; }
.row-account__name { font-weight: 600; font-size: 13px; color: #303133; }
.row-account__real { color: #909399; font-size: 12px; }
/* 状态 tag 靠右对齐（账号行左对齐、状态右对齐，视觉平衡） */
.row-account .status-tag { margin-left: auto; }

/* 合并列：主信息 + 次信息（换行显示） */
.row-main { color: #303133; font-size: 13px; line-height: 1.4; font-variant-numeric: tabular-nums; }
.row-sub { color: #909399; font-size: 12px; line-height: 1.4; margin-top: 1px; word-break: break-all; }
.row-sub.is-success { color: #67C23A; }
.row-sub.is-fail { color: #F56C6C; }
.row-sub.is-plain { color: #909399; }
/* 账号信息宽列的字段行：标签与值分组（.row-meta），弱化辅助信息 */
.row-line { color: #606266; font-size: 12px; line-height: 1.4; margin-top: 1px; word-break: break-all; }
.row-line--muted { color: #b0b3b8; }
.row-meta { display: inline-flex; align-items: baseline; }
.row-meta--sep { margin-left: 10px; }
.row-meta--sep::before { content: '·'; margin-right: 10px; color: #c0c4cc; }
.row-meta--time { color: #b0b3b8; }
.row-label { color: #909399; margin-right: 4px; }
.row-value { color: #606266; font-variant-numeric: tabular-nums; }

.table-footer { display: flex; justify-content: flex-end; margin-top: 8px; }

.map-bar { display: flex; align-items: center; gap: 16px; flex-wrap: wrap; margin-bottom: 8px; }
.map-bar__located { color: #606266; font-size: 13px; }
.map-bar__right { margin-left: auto; display: inline-flex; align-items: center; gap: 14px; }
/* 颜色图例（visualMap 对地图不生效，自绘渐变条代替） */
.map-legend { display: inline-flex; align-items: center; gap: 6px; font-size: 12px; color: #909399; }
.map-legend__bar { width: 88px; height: 10px; border-radius: 4px; background: linear-gradient(90deg, #e6f2ff, #7fc1ff, #2f7fe0, #0b3e8c); }

/* 左右等高 + 地图撑满（:deep 穿透 el-card 子组件，否则 scoped 样式不作用于其内部 .el-card__body） */
.map-card, .list-card { height: 100%; overflow: hidden; }
.map-card :deep(.el-card__body), .list-card :deep(.el-card__body) { height: 100%; padding: 12px 14px; }
.map-card :deep(.el-card__body) { position: relative; display: flex; flex-direction: column; }
/* 列表卡：body 纵向 flex，让 tabs 填满可用高度（表格区再靠 max-height 内部滚动） */
.list-card :deep(.el-card__body) { display: flex; flex-direction: column; }
.list-card :deep(.el-tabs) { flex: 1; display: flex; flex-direction: column; min-height: 0; }
.list-card :deep(.el-tabs__content) { flex: 1; overflow: hidden; }
.list-card :deep(.el-tab-pane) { height: 100%; }
.map-chart { flex: 1; min-height: 0; width: 100%; position: relative; }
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
  .tab-filter__item { flex: 1 1 100%; min-width: 0; }
  .stat-row { flex-wrap: wrap; }
  .stat-row > * { flex: 1 1 calc(50% - 8px); }
  /* 小屏堆叠：地图卡不再等高拉伸，固定合理高度 */
  .map-card, .list-card { height: auto; }
  .map-card :deep(.el-card__body) { display: block; }
  .map-chart { flex: none; height: 320px; }
}

@media (min-height: 900px) {
  .map-chart {
    min-height: 360px;
  }
}
</style>
