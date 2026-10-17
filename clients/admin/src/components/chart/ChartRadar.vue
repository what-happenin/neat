<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import { ref, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'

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

// 统一由 useEcharts 管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: (): EChartsOption => ({
    // 统一色板：多系列雷达按序取主色/警告橙（与 ChartLine/ChartPie 同源，视觉协调）
    color: ['#409EFF', '#E6A23C'],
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
  }),
})

// 监听 data 变化，重绘（数组需深度监听）
watch(() => props.data, (newVal) => {
  if (newVal.length)
    setOption()
}, { deep: true })
</script>

<template>
  <div ref="chartRef" class="chart-box" :style="`width:${props.width};height:${props.height};`" />
</template>
