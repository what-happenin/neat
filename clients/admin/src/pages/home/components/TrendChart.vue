<!--
  TrendChart.vue
  功能：趋势图表组件，用于展示时间维度的统计数据。
  包含：
  - 7日/30日 切换功能
  - ECharts 折线图渲染
  - 渐变色区域填充
-->
<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import * as echarts from 'echarts'
import { nextTick, onMounted, onUnmounted, ref } from 'vue'

const props = defineProps<{
  title?: string
}>()

const dateRange = ref('30d')
const chartRef = ref<HTMLDivElement | null>(null)
let chartInstance: echarts.ECharts | null = null
let resizeObserver: ResizeObserver | null = null

// Mock Data Generators
function getDays(count: number): string[] {
  const days: string[] = []
  for (let i = count - 1; i >= 0; i--) {
    const d = new Date()
    d.setDate(d.getDate() - i)
    days.push(`${d.getMonth() + 1}-${d.getDate()}`)
  }
  return days
}

function getMonths(): string[] {
  const months: string[] = []
  const today = new Date()
  for (let i = 11; i >= 0; i--) {
    const d = new Date(today.getFullYear(), today.getMonth() - i, 1)
    months.push(`${d.getFullYear()}-${d.getMonth() + 1}`)
  }
  return months
}

function getData(count: number): number[] {
  const value = Math.floor(Math.random() * 200) + 50
  // Array.from({ length }) 无映射函数时元素为 undefined，fill 后运行期全为该数值；断言仅为通过类型检查
  return Array.from({ length: count }).fill(value) as number[]
}

function updateChartData() {
  let xData: string[]
  let yData: number[]

  if (dateRange.value === '1y') {
    xData = getMonths()
    yData = getData(12)
  }
  else {
    const count = dateRange.value === '7d' ? 7 : 30
    xData = getDays(count)
    yData = getData(count)
  }

  // 获取 CSS 变量颜色
  const style = getComputedStyle(document.documentElement)
  const primaryColor = style.getPropertyValue('--el-color-primary').trim() || '#409EFF'

  const option: EChartsOption = {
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
      axisLine: { show: false },
      axisTick: { show: false },
      splitLine: { lineStyle: { color: '#E4E7ED', type: 'dashed' } },
    },
    series: [
      {
        name: '访问量',
        type: 'line',
        smooth: true,
        showSymbol: false,
        itemStyle: { color: primaryColor },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: primaryColor }, // 使用主色
            { offset: 1, color: 'rgba(255, 255, 255, 0)' },
          ]),
          opacity: 0.2,
        },
        data: yData,
      },
    ],
  }
  chartInstance!.setOption(option)
}

function handleDateChange() {
  updateChartData()
}

function initChart() {
  if (!chartRef.value)
    return
  chartInstance = echarts.init(chartRef.value)
  updateChartData()
  // 容器的 flex 高度需等布局完成才确定，用 ResizeObserver 在拿到真实尺寸时同步图表，
  // 避免初始化时容器高度为 0 导致图表被压扁（侧边栏折叠、窗口缩放也会触发）。
  resizeObserver = new ResizeObserver(() => chartInstance?.resize())
  resizeObserver.observe(chartRef.value)
}

onMounted(async () => {
  await nextTick()
  initChart()
})

onUnmounted(() => {
  resizeObserver?.disconnect()
  chartInstance?.dispose()
})
</script>

<template>
  <el-card shadow="hover" class="chart-card" :body-style="{ padding: '10px', height: 'calc(100% - 55px)' }">
    <template #header>
      <div class="card-header">
        <span>{{ title }}</span>
        <el-radio-group v-model="dateRange" size="small" @change="handleDateChange">
          <el-radio-button value="7d">
            近7日
          </el-radio-button>
          <el-radio-button value="30d">
            近30日
          </el-radio-button>
          <el-radio-button value="1y">
            近一年
          </el-radio-button>
        </el-radio-group>
      </div>
    </template>
    <div ref="chartRef" style="width: 100%; height: 100%;" />
  </el-card>
</template>

<style scoped>
.chart-card {
  height: 100%;
  display: flex;
  flex-direction: column;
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
