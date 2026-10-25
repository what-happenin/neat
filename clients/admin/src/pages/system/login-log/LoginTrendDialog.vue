<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import type { TrendPointDto } from '@/api/generated/system'
import { DataAnalysis, DataLine, Flag } from '@element-plus/icons-vue'
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { DashboardApi } from '@/api/generated/system'
import { useEcharts } from '@/composables/useEcharts'

/** 登录趋势弹框：近 365 天每日成功登录次数（汇总卡片 + GitHub 风格日历热力图） */
const props = withDefaults(defineProps<{
  modelValue?: boolean
}>(), {
  modelValue: false,
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
}>()

const { t } = useI18n()

const visible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const dashboardApi = createApi(DashboardApi)
const loading = ref(false)
const trendData = ref<TrendPointDto[]>([])
const chartRef = ref<HTMLDivElement | null>(null)

// 汇总：全年成功次数 / 日均 / 峰值日
const summary = computed(() => {
  const total = trendData.value.reduce((acc, item) => acc + (item.loginCount ?? 0), 0)
  let peak = 0
  let peakDate = '-'
  for (const item of trendData.value) {
    const count = item.loginCount ?? 0
    if (count > peak) {
      peak = count
      peakDate = item.date ?? '-'
    }
  }
  return {
    total,
    avg: trendData.value.length > 0 ? (total / trendData.value.length).toFixed(1) : '0',
    peak,
    peakDate,
  }
})

// 打开弹框时拉取全年成功登录趋势（immediate：父级 v-if 挂载即打开，需立即加载）
watch(() => props.modelValue, (val) => {
  if (val)
    loadData()
}, { immediate: true })

async function loadData() {
  loading.value = true
  try {
    const res = await dashboardApi.apiAdminStatisticsDashboardTrendsGet(365, true)
    trendData.value = res.data || []
  }
  catch {
    trendData.value = []
  }
  finally {
    loading.value = false
  }
}

// GitHub 风格日历热力图：X 轴为周列、Y 轴为星期行，365 天每天一个格子，颜色深浅表示当日次数
function buildOption(): EChartsOption {
  const data = trendData.value
    .map(item => [item.date ?? '', item.loginCount ?? 0] as [string, number])
    .filter(([date]) => !!date)

  // 数据为空（异常兜底）或接口无返回时，跳过渲染（外层同时显示空态）
  if (data.length === 0)
    return {}

  const style = getComputedStyle(document.documentElement)
  const primaryColor = (style.getPropertyValue('--el-color-primary').trim() || '#409EFF').slice(0, 7)
  const maxCount = Math.max(1, ...data.map(([, count]) => count))

  // 按容器宽度动态计算格子大小：一年约 53~54 周列，缩窄会截断整年，故自适应撑满
  const chartW = chartRef.value?.clientWidth ?? 960
  const cellW = Math.max(12, Math.floor((chartW - 56) / 54))
  const cellH = 16

  return {
    tooltip: {
      formatter: (params: unknown) => {
        const { value } = params as { value: [string, number] }
        return `${value[0]}：${value[1]} ${t('system.loginLog.trend.successTimes')}`
      },
    },
    // 颜色图例：从浅到深的主题色渐变，0 与缺失日期同为浅灰
    visualMap: {
      min: 0,
      max: maxCount,
      orient: 'horizontal',
      left: 'center',
      bottom: 0,
      itemWidth: 12,
      itemHeight: 80,
      text: [t('system.loginLog.trend.more'), t('system.loginLog.trend.less')],
      textStyle: { color: '#909399' },
      inRange: {
        color: ['#ebedf0', `${primaryColor}33`, `${primaryColor}80`, primaryColor],
      },
    },
    calendar: {
      top: 40,
      left: 16,
      right: 16,
      cellSize: [cellW, cellH],
      range: [data[0][0], data.at(-1)![0]],
      splitLine: { show: false },
      itemStyle: {
        color: '#ebedf0',
        borderColor: '#fff',
        borderWidth: 2,
        borderRadius: 2,
      },
      yearLabel: { show: false },
      // 只保留月份标签，星期行标签省略（格子行稀疏，回归信息量有限）
      dayLabel: { show: false },
      monthLabel: {
        // 月份标签：按当前语言输出 1月 ~ 12月
        nameMap: Array.from({ length: 12 }, (_, i) => t('system.loginLog.trend.monthName', { month: i + 1 })),
        color: '#909399',
      },
    },
    series: [
      {
        type: 'heatmap',
        coordinateSystem: 'calendar',
        data,
      },
    ],
  }
}

const { setOption } = useEcharts(chartRef, { buildOption })

watch(trendData, () => setOption(), { deep: true })
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="$t('system.loginLog.trend.title')"
    width="1000px"
    append-to-body
  >
    <div v-loading="loading" class="trend-dialog">
      <!-- 汇总卡片行：全年成功次数 / 日均 / 峰值日 -->
      <div class="trend-stats">
        <div class="stat-card">
          <div class="stat-icon is-primary">
            <el-icon><DataAnalysis /></el-icon>
          </div>
          <div class="stat-info">
            <span class="stat-label">{{ $t('system.loginLog.trend.total') }}</span>
            <span class="stat-value">{{ summary.total }}</span>
          </div>
        </div>
        <div class="stat-card">
          <div class="stat-icon is-success">
            <el-icon><DataLine /></el-icon>
          </div>
          <div class="stat-info">
            <span class="stat-label">{{ $t('system.loginLog.trend.avg') }}</span>
            <span class="stat-value">{{ summary.avg }}</span>
          </div>
        </div>
        <div class="stat-card">
          <div class="stat-icon is-warning">
            <el-icon><Flag /></el-icon>
          </div>
          <div class="stat-info">
            <span class="stat-label">{{ $t('system.loginLog.trend.peak') }}</span>
            <span class="stat-value">{{ summary.peak }}</span>
            <span class="stat-date">{{ summary.peakDate }}</span>
          </div>
        </div>
      </div>
      <!-- 图表容器常驻：useEcharts 仅初始化一次，不支持 v-if 重建 -->
      <div v-show="trendData.length > 0" ref="chartRef" class="trend-chart" />
      <el-empty v-if="trendData.length === 0" :description="$t('system.loginLog.trend.empty')" />
    </div>
  </el-dialog>
</template>

<style scoped lang="scss">
.trend-dialog {
  min-height: 380px;
}

// 汇总卡片：三卡等宽横排，图标底 + 大数字，峰值日附日期副行
.trend-stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 16px;
  padding: 4px 0 16px;

  .stat-card {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 14px 16px;
    border-radius: 8px;
    background: var(--el-fill-color-light);
  }

  .stat-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 48px;
    height: 48px;
    flex-shrink: 0;
    border-radius: 10px;
    font-size: 26px;

    &.is-primary {
      background: var(--el-color-primary-light-8);
      color: var(--el-color-primary);
    }

    &.is-success {
      background: var(--el-color-success-light-8);
      color: var(--el-color-success);
    }

    &.is-warning {
      background: var(--el-color-warning-light-8);
      color: var(--el-color-warning);
    }

    // 图标 svg 撑满、不继承文字行高干扰
    :deep(.el-icon) {
      display: flex;
      width: 26px;
      height: 26px;

      svg {
        width: 100%;
        height: 100%;
      }
    }
  }

  .stat-info {
    display: flex;
    flex-direction: column;
    min-width: 0;
  }

  .stat-label {
    font-size: 12px;
    color: var(--el-text-color-secondary);
    white-space: nowrap;
  }

  .stat-value {
    font-size: 24px;
    font-weight: 700;
    line-height: 1.25;
    color: var(--el-text-color-primary);
  }

  .stat-date {
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }
}

.trend-chart {
  width: 100%;
  height: 300px;
}
</style>
