<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import { ref, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'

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

// 统一由 useEcharts 管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: (): EChartsOption => ({
    // 统一色板：饼图切片按序取色（与 ChartLine/ChartRadar 同源，视觉协调）
    color: ['#409EFF', '#67C23A', '#E6A23C', '#F56C6C', '#909399'],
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
