<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import { ref, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'

/** 折线图支持的系列类型 */
export type ChartSeriesType = 'line' | 'bar' | 'scatter'

/** 数据项（行数据）：字段名 -> 基础值 */
export type ChartDataRow = Record<string, string | number>

/** 标题配置 */
export interface ChartTitleConfig {
  /** 主标题 */
  text: string
  /** 副标题 */
  subtext?: string
  /** 系列名称 */
  valtext?: string
}

/** 节点字段映射：name 取 X 轴/类目字段，value 取数值字段 */
export interface ChartLineNode {
  name: string | null
  value: string | null
}

/** ChartLine 属性 */
export interface ChartLineProps {
  /** 图表类型 */
  type?: ChartSeriesType
  /** 源数据 */
  data?: ChartDataRow[]
  /** 节点字段映射 */
  node: ChartLineNode
  /** 显示标题 */
  title: ChartTitleConfig
  /** 容器宽度 */
  width?: string
  /** 容器高度 */
  height?: string
  /** 散点/标记大小（px，默认由 ECharts 决定；scatter 图可传数字放大） */
  symbolSize?: number
}

// 接收props传值
const props = withDefaults(defineProps<ChartLineProps>(), {
  // 图标类型
  type: 'line',
  // 源数据
  data: () => [],
  // 容器宽度
  width: '100%',
  // 容器高度
  height: '320px',
})

// 定义REF
const chartRef = ref<HTMLDivElement | null>(null)

// 交给 useEcharts 统一管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: (): EChartsOption => {
    // 处理数据
    const titles: (string | number)[] = []
    const values: (string | number)[] = []
    props.data.forEach((item) => {
      if (props.node.name)
        titles.push(item[props.node.name])
      if (props.node.value)
        values.push(item[props.node.value])
    })
    // 绘制图表
    return {
      // 统一色板：以 Element Plus 主色为基准，折线/柱状/散点单系列取第一项
      color: ['#409EFF', '#67C23A', '#E6A23C', '#F56C6C', '#909399'],
      title: { text: props.title.text, subtext: props.title.subtext, textStyle: { fontSize: 16, fontWeight: 'normal' } },
      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'shadow',
        },
      },
      grid: {
        left: '2%',
        right: '2%',
        bottom: '5%',
        width: 'auto',
        height: 'auto',
        containLabel: true,
      },
      xAxis: {
        data: titles,
      },
      yAxis: {
        type: 'value',
        minInterval: 1,
      },
      series: [{
        name: props.title.valtext,
        type: props.type,
        data: values,
        // 可选：散点/标记大小（仅在显式传值时写入，避免依赖 ECharts 对 undefined 的隐式处理）
        ...(props.symbolSize !== undefined ? { symbolSize: props.symbolSize } : {}),
      }],
    }
  },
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
