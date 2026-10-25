<!--
  TrendChart.vue
  功能：登录趋势图表（折线图），数据由父组件通过 data prop 传入
  - 7日/30日/一年 切换（发起 range-change 事件，由父组件重新拉取数据）
  - ECharts 折线图渲染
  - 渐变色区域填充
  - 响应式与卸载清理由 useEcharts 管理
-->
<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import type { TrendPointDto } from '@/api/generated/system'
import { graphic } from 'echarts/core'
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useEcharts } from '@/composables/useEcharts'

const props = withDefaults(defineProps<{
  title?: string
  /** 登录趋势数据（后端 yyyy-MM-dd，按日期升序） */
  data?: TrendPointDto[]
}>(), {
  data: () => [],
})

const emit = defineEmits<{
  /** 区间切换（参数为天数：7/30/365） */
  (e: 'rangeChange', days: number): void
}>()

const { t } = useI18n()

/** 当前区间（与父组件请求的天数对应） */
const dateRange = ref('30d')
const chartRef = ref<HTMLDivElement | null>(null)

/** 区间标签 → 天数映射 */
const RangeDays: Record<string, number> = { '7d': 7, '30d': 30, '1y': 365 }

/** 无数据（接口未返回或为空） */
const isEmpty = computed(() => props.data.length === 0)

/** 日期显示格式化：30 天内显示 MM-dd，一年内显示 yyyy-MM */
function formatX(date: string | null | undefined): string {
  const value = date ?? ''
  const isYear = dateRange.value === '1y'
  return isYear ? value.slice(0, 7) : value.slice(5)
}

/** 根据外部数据构建 option（data 变化或区间切换时重绘） */
function buildTrendOption(): EChartsOption {
  const xData = props.data.map(item => formatX(item.date))
  const yData = props.data.map(item => item.loginCount ?? 0)

  // 获取 CSS 变量颜色
  const style = getComputedStyle(document.documentElement)
  const primaryColor = style.getPropertyValue('--el-color-primary').trim() || '#409EFF'

  return {
    tooltip: {
      trigger: 'axis',
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      top: '10%',
      containLabel: true,
    },
    xAxis: {
      type: 'category',
      boundaryGap: false,
      data: xData,
      axisLine: { lineStyle: { color: '#909399' } },
    },
    yAxis: {
      type: 'value',
      minInterval: 1,
      axisLine: { show: false },
      axisTick: { show: false },
      splitLine: { lineStyle: { color: '#E4E7ED', type: 'dashed' } },
    },
    series: [
      {
        name: t('home.trend.loginCount'),
        type: 'line',
        smooth: true,
        showSymbol: false,
        itemStyle: { color: primaryColor },
        areaStyle: {
          color: new graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: primaryColor },
            { offset: 1, color: 'rgba(255, 255, 255, 0)' },
          ]),
          opacity: 0.2,
        },
        data: yData,
      },
    ],
  }
}

// 统一由 useEcharts 管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: buildTrendOption,
})

// 数据变化时重绘（切换区间由父组件回填新数据）
watch(
  () => props.data,
  () => setOption(),
  { deep: true },
)

// 切换区间：通知父组件按天数重新拉取
function handleDateChange() {
  emit('rangeChange', RangeDays[dateRange.value] ?? 30)
}
</script>

<template>
  <el-card shadow="hover" class="chart-card" :body-style="{ padding: '10px', height: 'calc(100% - 55px)' }">
    <template #header>
      <div class="card-header">
        <span>{{ title }}</span>
        <el-radio-group v-model="dateRange" size="small" @change="handleDateChange">
          <el-radio-button value="7d">
            {{ $t('home.trend.range7d') }}
          </el-radio-button>
          <el-radio-button value="30d">
            {{ $t('home.trend.range30d') }}
          </el-radio-button>
          <el-radio-button value="1y">
            {{ $t('home.trend.range1y') }}
          </el-radio-button>
        </el-radio-group>
      </div>
    </template>
    <div class="chart-body">
      <!-- 图表容器常驻：useEcharts 仅 onMounted 初始化一次，切换 v-if 会导致实例丢失 -->
      <div ref="chartRef" style="width: 100%; height: 100%;" />
      <div v-if="isEmpty" class="chart-empty">
        {{ $t('home.trend.empty') }}
      </div>
    </div>
  </el-card>
</template>

<style scoped>
.chart-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
.chart-body {
  position: relative;
  width: 100%;
  height: 100%;
}
.chart-empty {
  position: absolute;
  inset: 0;
  z-index: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--el-text-color-secondary);
  font-size: 13px;
  background: var(--el-bg-color);
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
:deep(.el-card__header) {
    padding: 10px 15px;
    border-bottom: 1px solid var(--el-border-color-light);
}
:deep(.el-card__body) {
    flex: 1;
    min-height: 0;
    overflow: hidden;
}
</style>
