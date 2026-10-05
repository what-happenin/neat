<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import * as echarts from 'echarts'
import { nextTick, onMounted, ref, watch } from 'vue'

/** 雷达图数据项 */
export interface ChartRadarDataItem {
  name: string
  value: number[]
}

/** 雷达图指示器 */
export interface ChartRadarIndicator {
  name: string
  max: number
}

/** 雷达图标题配置 */
export interface ChartRadarTitle {
  text: string
  subtext?: string
}

/** ChartRadar 属性 */
export interface ChartRadarProps {
  /** 源数据 */
  data?: ChartRadarDataItem[]
  /** 指示器 */
  indicator?: ChartRadarIndicator[]
  /** 显示标题 */
  title: ChartRadarTitle
  /** 容器宽度 */
  width?: string
  /** 容器高度 */
  height?: string
}

const props = withDefaults(defineProps<ChartRadarProps>(), {
  data: () => [],
  indicator: () => [],
  width: '100%',
  height: '320px',
})

const chartRef = ref<HTMLDivElement | null>(null)

let chartInstance: echarts.ECharts | null = null

function initChart() {
  if (!chartInstance)
    return false

  const option: EChartsOption = {
    title: {
      text: props.title.text,
    },
    tooltip: {},
    legend: {
      data: props.data.map(item => item.name),
      right: 0,
    },
    radar: {
      indicator: props.indicator,
    },
    series: [
      {
        name: props.title.text,
        type: 'radar',
        data: props.data,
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
