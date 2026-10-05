<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import * as echarts from 'echarts'
import { nextTick, onMounted, ref, watch } from 'vue'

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

// 定义 Chart 实例
let chartInstance: echarts.ECharts | null = null

// 初始化图表
function initChart() {
  if (!chartInstance)
    return false

  // 处理数据
  const titles: (string | number)[] = []
  const values: (string | number)[] = []
  props.data.forEach((item, index) => {
    if (props.node.name) {
      titles.push(item[props.node.name])
    }
    if (props.node.value) {
      values.push(item[props.node.value])
    }
  })
  // 绘制图表
  const option: EChartsOption = {
    color: ['#3398DB'],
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
    }],
  }
  chartInstance.setOption(option)
}

// 页面加载完成事件
onMounted(async () => {
  await nextTick()
  // 创建 chart实例（模板 ref 在挂载 + nextTick 后必然存在，此处断言仅为通过类型检查）
  chartInstance = echarts.init(chartRef.value!)
  // 初始化 chart实例
  initChart()
  // 监听页面宽度
  const resizeObserver = new ResizeObserver((entries) => {
    entries.forEach((entry) => {
      // console.log('DIV宽度变化:', entry.target.offsetWidth)
      chartInstance!.resize()
    })
  })
  resizeObserver.observe(chartRef.value!)
})
// 监听 data 的变化，由于是数组需要深度监听
watch(() => props.data, (newVal, oldVal) => {
  if (newVal.length) {
    initChart()
  }
}, { immediate: true, deep: true })
</script>

<template>
  <div ref="chartRef" class="chart-box" :style="`width:${props.width};height:${props.height};`" />
</template>
