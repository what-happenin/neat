<!--
  LogChart.vue
  功能：系统健康度饼图（正常/异常比例），数据由父组件通过 data prop 传入
  - ECharts 饼图渲染
  - 正常/异常 由后端 health 接口按审计日志 2xx 统计
  - 自动适配主题颜色（由 useEcharts 管理响应式与清理）
-->
<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import type { SystemHealthDto } from '@/api/generated/system'
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useEcharts } from '@/composables/useEcharts'

const props = withDefaults(defineProps<{
  title?: string
  /** 系统健康度数据（近 7 天审计日志 2xx 为正常） */
  data?: SystemHealthDto
}>(), {
  data: () => ({ normal: 0, abnormal: 0 }),
})

const { t } = useI18n()

/** 无数据（正常与异常均为 0） */
const isEmpty = computed(() => (props.data?.normal ?? 0) + (props.data?.abnormal ?? 0) === 0)

const chartRef = ref<HTMLDivElement | null>(null)

// 统一由 useEcharts 管理初始化 / ResizeObserver / 卸载 dispose
const { setOption } = useEcharts(chartRef, {
  buildOption: (): EChartsOption => {
    // 获取 CSS 变量颜色
    const style = getComputedStyle(document.documentElement)
    const successColor = style.getPropertyValue('--el-color-success').trim() || '#67C23A'
    const dangerColor = style.getPropertyValue('--el-color-danger').trim() || '#F56C6C'

    return {
      tooltip: {
        trigger: 'item',
      },
      legend: {
        bottom: '0%',
        left: 'center',
      },
      series: [
        {
          name: t('home.health.series'),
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
            { value: props.data?.normal ?? 0, name: t('home.health.normal'), itemStyle: { color: successColor } },
            { value: props.data?.abnormal ?? 0, name: t('home.health.abnormal'), itemStyle: { color: dangerColor } },
          ],
        },
      ],
    }
  },
})

// 数据变化时重绘
watch(
  () => props.data,
  () => setOption(),
  { deep: true },
)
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
        {{ $t('home.health.empty') }}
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
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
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
