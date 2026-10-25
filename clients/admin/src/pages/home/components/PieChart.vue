<!--
  PieChart.vue
  功能：饼图组件，用于展示数据分布（如用户浏览器分布）。
  包含：
  - ECharts 饼图渲染
  - 自动适配主题颜色 (CSS Variables)
  - 响应式调整（由 useEcharts 管理）
-->
<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import type { ChartPieDataItem } from '@/components/chart/ChartPie.vue'
import { computed, ref, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'

const props = withDefaults(defineProps<{
  title?: string
  data?: ChartPieDataItem[]
}>(), {
  data: () => [],
})

/** 无数据（接口未返回或为空） */
const isEmpty = computed(() => props.data.length === 0)

const chartRef = ref<HTMLDivElement | null>(null)

// 统一由 useEcharts 管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: (): EChartsOption => {
    // 获取 CSS 变量颜色，确保与主题一致
    const style = getComputedStyle(document.documentElement)
    const colors = [
      style.getPropertyValue('--el-color-primary').trim() || '#409EFF',
      style.getPropertyValue('--el-color-success').trim() || '#67C23A',
      style.getPropertyValue('--el-color-warning').trim() || '#E6A23C',
      style.getPropertyValue('--el-color-danger').trim() || '#F56C6C',
      style.getPropertyValue('--el-color-info').trim() || '#909399',
    ]

    return {
      tooltip: {
        trigger: 'item',
      },
      color: colors, // 应用主题色
      legend: {
        bottom: '0%',
        left: 'center',
      },
      series: [
        {
          name: props.title,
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
          data: props.data,
        },
      ],
    }
  },
})

// 监听 data 变化重绘（数组需深度监听）
watch(() => props.data, () => {
  setOption()
}, { deep: true })
</script>

<template>
  <el-card shadow="hover" class="chart-card" :body-style="{ padding: '10px', height: 'calc(100% - 45px)' }">
    <template #header>
      <div class="card-header">
        <span>{{ title }}</span>
      </div>
    </template>
    <div class="chart-body">
      <!-- 图表容器常驻：useEcharts 仅 onMounted 初始化一次，切换 v-if 会导致实例丢失 -->
      <div ref="chartRef" style="width: 100%; height: 100%;" />
      <div v-if="isEmpty" class="chart-empty">
        {{ $t('home.browser.empty') }}
      </div>
    </div>
  </el-card>
</template>

<style scoped>
.chart-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
.chart-body {
  position: relative;
  width: 100%;
  height: 100%;
}
.chart-empty {
  position: absolute;
  inset: 0;
  z-index: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--el-text-color-secondary);
  font-size: 13px;
  background: var(--el-bg-color);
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
