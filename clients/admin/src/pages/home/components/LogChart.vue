<!--
  LogChart.vue
  功能：日志统计图表，展示系统健康度。
  包含：
  - ECharts 饼图渲染
  - 正常/异常 比例展示
  - 自动适配主题颜色
-->
<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import * as echarts from 'echarts'
import { nextTick, onMounted, onUnmounted, ref } from 'vue'

const props = defineProps<{
  title?: string
}>()

const chartRef = ref<HTMLDivElement | null>(null)
let chartInstance: echarts.ECharts | null = null
let resizeObserver: ResizeObserver | null = null

function initChart() {
  if (!chartRef.value)
    return
  chartInstance = echarts.init(chartRef.value)

  // 获取 CSS 变量颜色
  const style = getComputedStyle(document.documentElement)
  const successColor = style.getPropertyValue('--el-color-success').trim() || '#67C23A'
  const dangerColor = style.getPropertyValue('--el-color-danger').trim() || '#F56C6C'

  const option: EChartsOption = {
    tooltip: {
      trigger: 'item',
    },
    legend: {
      bottom: '0%',
      left: 'center',
    },
    series: [
      {
        name: '系统日志',
        type: 'pie',
        radius: ['40%', '70%'],
        center: ['50%', '45%'],
        avoidLabelOverlap: false,
        itemStyle: {
          borderRadius: 10,
          borderColor: '#fff',
          borderWidth: 2,
        },
        label: {
          show: false,
          position: 'center',
        },
        emphasis: {
          label: {
            show: true,
            fontSize: 20,
            fontWeight: 'bold',
          },
        },
        labelLine: {
          show: false,
        },
        data: [
          { value: 980, name: '正常', itemStyle: { color: successColor } },
          { value: 20, name: '异常', itemStyle: { color: dangerColor } },
        ],
      },
    ],
  }
  chartInstance.setOption(option)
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
  <el-card shadow="hover" class="chart-card" :body-style="{ padding: '10px', height: 'calc(100% - 45px)' }">
    <template #header>
      <div class="card-header">
        <span>{{ title }}</span>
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
