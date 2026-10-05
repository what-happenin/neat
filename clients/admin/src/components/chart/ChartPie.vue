<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import * as echarts from 'echarts'
import { nextTick, onMounted, ref, watch } from 'vue'

/** 饼图数据项 */
export interface ChartPieDataItem {
  name: string
  value: number
}

/** 饼图标题配置 */
export interface ChartPieTitle {
  text: string
  subtext?: string
}

/** ChartPie 属性 */
export interface ChartPieProps {
  /** 源数据 */
  data?: ChartPieDataItem[]
  /** 显示标题 */
  title: ChartPieTitle
  /** 容器宽度 */
  width?: string
  /** 容器高度 */
  height?: string
  /** 饼图半径（内径、外径） */
  radius?: string[]
}

const props = withDefaults(defineProps<ChartPieProps>(), {
  data: () => [],
  width: '100%',
  height: '320px',
  radius: () => ['40%', '70%'],
})

const chartRef = ref<HTMLDivElement | null>(null)

let chartInstance: echarts.ECharts | null = null

function initChart() {
  if (!chartInstance)
    return false

  const option: EChartsOption = {
    title: {
      text: props.title.text,
      subtext: props.title.subtext,
      left: 'center',
    },
    tooltip: {
      trigger: 'item',
    },
    legend: {
      orient: 'vertical',
      left: 'left',
    },
    series: [
      {
        name: props.title.text,
        type: 'pie',
        radius: props.radius,
        data: props.data,
        emphasis: {
          itemStyle: {
            shadowBlur: 10,
            shadowOffsetX: 0,
            shadowColor: 'rgba(0, 0, 0, 0.5)',
          },
        },
      },
    ],
  }
  chartInstance.setOption(option)
}

onMounted(async () => {
  await nextTick()
  // 模板 ref 在挂载 + nextTick 后必然存在，此处断言仅为通过类型检查
  chartInstance = echarts.init(chartRef.value!)
  initChart()
  const resizeObserver = new ResizeObserver((entries) => {
    entries.forEach((entry) => {
      chartInstance!.resize()
    })
  })
  resizeObserver.observe(chartRef.value!)
})

watch(() => props.data, (newVal) => {
  if (newVal) {
    initChart()
  }
}, { deep: true })
</script>

<template>
  <div ref="chartRef" class="chart-box" :style="`width:${props.width};height:${props.height};`" />
</template>
