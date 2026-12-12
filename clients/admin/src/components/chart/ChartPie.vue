<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import { ref, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'

/** 饼图数据项 */
export interface ChartPieDataItem {
  name: string
  value: number
  /** 自定义切片颜色（可选）；缺省用统一色板 */
  color?: string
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
  /** 标题居中于环形图圆心（KPI 大数字场景）；默认 false（标题置顶） */
  titleCenter?: boolean
  /** 隐藏图例（环形图 + 下方文字明细场景）；默认 false 显示 */
  hideLegend?: boolean
}

const props = withDefaults(defineProps<ChartPieProps>(), {
  data: () => [],
  width: '100%',
  height: '320px',
  radius: () => ['40%', '70%'],
  titleCenter: false,
  hideLegend: false,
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
      // KPI 大数字场景：标题竖/横均居中于环形图圆心；否则置顶
      top: props.titleCenter ? 'middle' : 'auto',
      itemGap: 4,
      textStyle: props.titleCenter
        ? { fontSize: 28, fontWeight: 600, color: '#303133' }
        : undefined,
      subtextStyle: props.titleCenter
        ? { fontSize: 13, color: '#909399' }
        : undefined,
    },
    tooltip: {
      trigger: 'item',
    },
    legend: props.hideLegend
      ? undefined
      : {
          orient: 'vertical',
          left: 'left',
        },
    series: [
      {
        name: props.title.text,
        type: 'pie',
        radius: props.radius,
        data: props.data.map(item => item.color
          ? { ...item, itemStyle: { color: item.color } }
          : item),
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
