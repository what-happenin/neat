import type { EChartsOption } from 'echarts'
import type { Ref } from 'vue'
import { BarChart, HeatmapChart, LineChart, MapChart, PieChart, RadarChart } from 'echarts/charts'
import {
  CalendarComponent,
  DataZoomComponent,
  GeoComponent,
  GraphicComponent,
  GridComponent,
  LegendComponent,
  RadarComponent,
  TitleComponent,
  TooltipComponent,
  VisualMapComponent,
} from 'echarts/components'
import * as echarts from 'echarts/core'
import { CanvasRenderer } from 'echarts/renderers'
import { nextTick, onMounted, onUnmounted, shallowRef, watch } from 'vue'

// 按需注册项目用到的图表/组件/渲染器（避免整包引入 echarts，显著缩小 chunk）
echarts.use([
  BarChart,
  HeatmapChart,
  LineChart,
  MapChart,
  PieChart,
  RadarChart,
  CalendarComponent,
  DataZoomComponent,
  GeoComponent,
  GraphicComponent,
  GridComponent,
  LegendComponent,
  RadarComponent,
  TitleComponent,
  TooltipComponent,
  VisualMapComponent,
  CanvasRenderer,
])

/**
 * useEcharts —— 图表公共 composable
 *
 * 统一 ECharts 的「初始化 → setOption → ResizeObserver 自适应 → 卸载清理」生命周期，
 * 目标：
 *   1. 收敛六个图表组件中重复的 `echarts.init` / `ResizeObserver` / `.resize()` 样板；
 *   2. 修复 `components/chart/` 下组件缺失 `onUnmounted.dispose()` 导致的内存泄漏；
 *   3. 统一卸载时 `observer.disconnect()` + `instance.dispose()`，防止 ResizeObserver 与实例残留。
 *
 * 使用方只需提供「如何构建 option」，本 composable 负责 DOM 挂载时机与清理。
 *
 * - `chartRef`：指向图表容器的 ref（模板里 `ref="chartRef"` 的 div）。
 * - `options.buildOption`：构建 EChartsOption 的函数（闭包可引用 props/data）。
 * - 返回 `{ instance, setOption }`：`instance` 为 ECharts 实例；`setOption` 无参时重跑 buildOption，也可传 option 覆盖。
 */
export function useEcharts(chartRef: Ref<HTMLDivElement | null>, options: { buildOption: () => EChartsOption }) {
  const instance = shallowRef<echarts.ECharts | null>(null)
  let resizeObserver: ResizeObserver | null = null
  let resizeFrame = 0

  function resizeChart(chart: echarts.ECharts): void {
    const el = chartRef.value
    if (!el || el.clientWidth <= 0 || el.clientHeight <= 0) {
      return
    }

    chart.resize()
  }

  /** 重绘图表：无参走 buildOption，或直接传入 option 覆盖 */
  function setOption(option?: EChartsOption): void {
    const chart = instance.value
    if (!chart)
      return
    chart.setOption(option ?? options.buildOption())
  }

  function initChart() {
    const el = chartRef.value
    if (!el || instance.value)
      return

    const chart = echarts.init(el)
    instance.value = chart
    setOption()

    // 容器为 flex 布局，真实高度要等布局完成后才确定；用 ResizeObserver 同步
    resizeObserver = new ResizeObserver(() => {
      cancelAnimationFrame(resizeFrame)
      resizeFrame = requestAnimationFrame(() => resizeChart(chart))
    })
    resizeObserver.observe(el)
  }

  onMounted(() => {
    // 模板 ref 需在挂载后才存在
    nextTick(() => initChart())
  })

  // 兼容 v-if：如果容器延迟渲染（如 available 变为 true），需重新初始化
  watch(chartRef, (newEl) => {
    if (newEl && !instance.value) {
      nextTick(() => initChart())
    }
  })

  onUnmounted(() => {
    // 卸载必须清理：Observer 断开 + 实例 dispose，否则内存泄漏
    resizeObserver?.disconnect()
    resizeObserver = null
    cancelAnimationFrame(resizeFrame)
    resizeFrame = 0
    instance.value?.dispose()
    instance.value = null
  })

  return { instance, setOption }
}
