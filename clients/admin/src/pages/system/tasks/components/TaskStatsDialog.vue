<script setup lang="ts">
import type { EChartsOption } from 'echarts'
import type { CallbackDataParams } from 'echarts/types/dist/shared'
import type { RecurringTask, TaskHistoryItem, TrendPoint } from '../data'
/**
 * 执行统计弹框：布局与配色对齐「登录日志 → 登录趋势」弹窗（图标汇总卡 + 渐变折线主图）。
 * 主趋势图支持 7 日 / 30 日区间切换，配色取自 element 语义色（随主题切换）。
 */
import { CircleCheck, CircleClose, DataLine, Timer } from '@element-plus/icons-vue'
import { graphic } from 'echarts/core'
import { computed, ref, useTemplateRef, watch } from 'vue'
import { useEcharts } from '@/composables/useEcharts'
import { taskTag } from '../data'

const props = defineProps<{
  visible: boolean
  history: TaskHistoryItem[]
  tasks: RecurringTask[]
}>()

const emit = defineEmits<{
  (e: 'update:visible', v: boolean): void
}>()

/** 辅助统计图（成功率排行 / 分组启停分布）暂缓展示：原型迭代期先隐藏，后续数据口径稳定后再开放 */
const showExtraCharts = false

const trendChartRef = useTemplateRef<HTMLDivElement>('trendChartRef')
const rankChartRef = useTemplateRef<HTMLDivElement>('rankChartRef')
const groupStatusChartRef = useTemplateRef<HTMLDivElement>('groupStatusChartRef')

/* ---------------- 主趋势数据：按日聚合成功 / 失败 ---------------- */

const trendData = computed<TrendPoint[]>(() => {
  const start = new Date()
  start.setDate(start.getDate() - 29)
  start.setHours(0, 0, 0, 0)

  const buckets = new Map<string, TrendPoint>()
  for (let i = 0; i < 30; i++) {
    const date = new Date(start)
    date.setDate(start.getDate() + i)
    const key = date.toISOString().slice(0, 10)
    buckets.set(key, { date: key, success: 0, failed: 0 })
  }

  props.history.forEach((item) => {
    if (item.status === 'running')
      return
    const date = item.runAt.slice(0, 10)
    const point = buckets.get(date)
    if (!point)
      return
    if (item.status === 'success')
      point.success += 1
    else if (item.status === 'failed')
      point.failed += 1
  })

  return Array.from(buckets.values())
})

/** 主图时间区间（登录趋势同款切换：7 日 / 30 日） */
const rangeDays = ref(30)

/** 当前区间取尾部 N 天 */
const rangeData = computed(() => trendData.value.slice(-rangeDays.value))

const isTrendEmpty = computed(() => rangeData.value.every(point => point.success === 0 && point.failed === 0))

/* ---------------- 顶部汇总指标（登录趋势同款图标卡） ---------------- */

const summary = computed(() => {
  const done = props.history.filter(h => h.status !== 'running')
  const success = done.filter(h => h.status === 'success').length
  const failed = done.filter(h => h.status === 'failed').length
  const total = success + failed
  const successRate = total > 0 ? Math.round((success / total) * 100) : 0
  return {
    taskCount: props.tasks.length,
    success,
    failed,
    successRate,
    total,
  }
})

const summaryCards = computed(() => [
  { key: 'taskCount', label: '任务总数', value: summary.value.taskCount, icon: Timer, accentClass: 'is-primary' },
  { key: 'success', label: '成功次数', value: summary.value.success, icon: CircleCheck, accentClass: 'is-success' },
  { key: 'failed', label: '失败次数', value: summary.value.failed, icon: CircleClose, accentClass: 'is-danger' },
  {
    key: 'successRate',
    label: '总体成功率',
    value: summary.value.total > 0 ? `${summary.value.successRate}%` : '--',
    icon: DataLine,
    accentClass: 'is-warning',
  },
])

/* ---------------- 主趋势图：成功 / 失败渐变折线（配色随系统语义色） ---------------- */

function buildTrendOption(): EChartsOption {
  const data = rangeData.value
  const style = getComputedStyle(document.documentElement)
  const successColor = style.getPropertyValue('--el-color-success').trim() || '#67c23a'
  const dangerColor = style.getPropertyValue('--el-color-danger').trim() || '#f56c6c'

  return {
    tooltip: {
      trigger: 'axis',
      axisPointer: { type: 'line', lineStyle: { color: '#c0c4cc', type: 'dashed' } },
      formatter(params) {
        const rows = (Array.isArray(params) ? params : [params]) as CallbackDataParams[]
        const name = rows[0]?.name ?? ''
        const success = Number(rows.find(row => row.seriesName === '成功')?.value ?? 0)
        const failed = Number(rows.find(row => row.seriesName === '失败')?.value ?? 0)
        return [
          name,
          `成功：${success} 次`,
          `失败：${failed} 次`,
          `总计：${success + failed} 次`,
        ].join('<br/>')
      },
    },
    legend: {
      data: ['成功', '失败'],
      top: 0,
      right: 0,
      itemWidth: 14,
      itemHeight: 8,
      textStyle: { fontSize: 12, color: '#606266' },
    },
    grid: { left: 42, right: 16, top: 34, bottom: 22 },
    xAxis: {
      type: 'category',
      boundaryGap: false,
      data: data.map(point => point.date.slice(5)),
      axisTick: { show: false },
      axisLine: { lineStyle: { color: '#dcdfe6' } },
      axisLabel: { color: '#909399', fontSize: 11, interval: rangeDays.value > 10 ? 2 : 0 },
    },
    yAxis: {
      type: 'value',
      minInterval: 1,
      name: '次数',
      nameTextStyle: { color: '#909399', fontSize: 11 },
      axisLabel: { color: '#909399', fontSize: 11 },
      splitLine: { lineStyle: { color: '#ebeef5' } },
    },
    series: [
      {
        name: '成功',
        type: 'line',
        smooth: true,
        showSymbol: false,
        lineStyle: { width: 2, color: successColor },
        itemStyle: { color: successColor },
        emphasis: { focus: 'series' },
        areaStyle: {
          opacity: 0.18,
          color: new graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: successColor },
            { offset: 1, color: 'rgba(255, 255, 255, 0)' },
          ]),
        },
        data: data.map(point => point.success),
      },
      {
        name: '失败',
        type: 'line',
        smooth: true,
        showSymbol: false,
        lineStyle: { width: 2, color: dangerColor },
        itemStyle: { color: dangerColor },
        emphasis: { focus: 'series' },
        areaStyle: {
          opacity: 0.18,
          color: new graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: dangerColor },
            { offset: 1, color: 'rgba(255, 255, 255, 0)' },
          ]),
        },
        data: data.map(point => point.failed),
      },
    ],
  }
}

const { setOption: setTrendOption } = useEcharts(trendChartRef, { buildOption: buildTrendOption })

watch([rangeData, rangeDays], () => setTrendOption(), { deep: true })

/* ---------------- 任务成功率排行：紧凑 bullet 风格 ---------------- */

const rankData = computed(() =>
  props.tasks
    .filter(task => task.runCount > 0)
    .map(task => ({ name: task.displayName, value: Math.round(task.successRate) }))
    .sort((a, b) => b.value - a.value)
    .slice(0, 6),
)
const isRankEmpty = computed(() => rankData.value.length === 0)

function buildRankOption(): EChartsOption {
  const style = getComputedStyle(document.documentElement)
  const primaryColor = style.getPropertyValue('--el-color-primary').trim() || '#409eff'

  return {
    tooltip: {
      trigger: 'axis',
      axisPointer: { type: 'shadow' },
      valueFormatter: value => `${value}%`,
    },
    grid: { left: 6, right: 28, top: 8, bottom: 8, containLabel: true },
    xAxis: { type: 'value', min: 0, max: 100, show: false },
    yAxis: {
      type: 'category',
      inverse: true,
      axisTick: { show: false },
      axisLine: { show: false },
      data: rankData.value.map(item => item.name),
      axisLabel: {
        color: '#606266',
        fontSize: 12,
        width: 110,
        overflow: 'truncate',
      },
    },
    series: [
      {
        type: 'bar',
        data: rankData.value.map(() => 100),
        barWidth: 12,
        barGap: '-100%',
        itemStyle: { color: '#f5f7fa', borderRadius: 999 },
        silent: true,
        z: 1,
      },
      {
        type: 'bar',
        data: rankData.value.map(item => item.value),
        barWidth: 12,
        itemStyle: { color: primaryColor, borderRadius: 999 },
        label: {
          show: true,
          position: 'right',
          color: primaryColor,
          fontSize: 11,
          formatter: '{c}',
        },
        z: 2,
      },
    ],
  }
}

const { setOption: setRankOption } = useEcharts(rankChartRef, { buildOption: buildRankOption })

/* ---------------- 分组启停分布：堆叠条形 ---------------- */

const groupStatusData = computed(() => {
  const map = new Map<string, { enabled: number, disabled: number }>()
  props.tasks.forEach((task) => {
    const group = taskTag(task)
    const current = map.get(group) ?? { enabled: 0, disabled: 0 }
    if (task.enabled)
      current.enabled += 1
    else
      current.disabled += 1
    map.set(group, current)
  })
  return Array.from(map.entries(), ([name, value]) => ({ name, ...value }))
})
const isGroupStatusEmpty = computed(() => groupStatusData.value.length === 0)

function buildGroupStatusOption(): EChartsOption {
  return {
    color: ['#67c23a', '#c0c4cc'],
    tooltip: {
      trigger: 'axis',
      axisPointer: { type: 'shadow' },
      valueFormatter: value => `${value} 个`,
    },
    legend: {
      data: ['启用', '停用'],
      top: 0,
      right: 0,
      itemWidth: 12,
      itemHeight: 8,
      textStyle: { fontSize: 12, color: '#606266' },
    },
    grid: { left: 10, right: 10, top: 34, bottom: 20, containLabel: true },
    xAxis: {
      type: 'category',
      data: groupStatusData.value.map(item => item.name),
      axisTick: { show: false },
      axisLine: { lineStyle: { color: '#dcdfe6' } },
      axisLabel: { color: '#909399', fontSize: 11, interval: 0 },
    },
    yAxis: {
      type: 'value',
      minInterval: 1,
      axisLabel: { color: '#909399', fontSize: 11 },
      splitLine: { lineStyle: { color: '#ebeef5' } },
    },
    series: [
      {
        name: '启用',
        type: 'bar',
        stack: 'total',
        barMaxWidth: 24,
        itemStyle: { color: '#67c23a', borderRadius: [4, 4, 0, 0] },
        data: groupStatusData.value.map(item => item.enabled),
      },
      {
        name: '停用',
        type: 'bar',
        stack: 'total',
        barMaxWidth: 24,
        itemStyle: { color: '#c0c4cc' },
        data: groupStatusData.value.map(item => item.disabled),
      },
    ],
  }
}

const { setOption: setGroupStatusOption } = useEcharts(groupStatusChartRef, { buildOption: buildGroupStatusOption })

watch(
  () => props.tasks,
  () => {
    setRankOption()
    setGroupStatusOption()
  },
  { deep: true },
)
</script>

<template>
  <el-dialog
    :model-value="visible"
    width="86vw"
    top="6vh"
    class="task-stats-dialog"
    :style="{ maxWidth: '1280px' }"
    @update:model-value="(v: boolean) => emit('update:visible', v)"
  >
    <template #header>
      <div class="dialog-header">
        <div class="dialog-title">
          执行统计
        </div>
        <div class="dialog-subtitle">
          聚合查看任务执行质量与分组运行状态，数据跟随当前页面任务与执行历史实时变化。
        </div>
      </div>
    </template>

    <!-- 内容区用 el-scrollbar 接管滚动，滚动条样式与系统统一 -->
    <el-scrollbar class="stats-scroll">
      <div class="stats-panel">
        <!-- 汇总卡片：登录趋势同款（图标底 + 大数字） -->
        <div class="summary-grid">
          <div
            v-for="card in summaryCards"
            :key="card.key"
            class="summary-card"
          >
            <div class="summary-icon" :class="card.accentClass">
              <el-icon>
                <component :is="card.icon" />
              </el-icon>
            </div>
            <div class="summary-info">
              <span class="summary-label">{{ card.label }}</span>
              <span class="summary-value">{{ card.value }}</span>
            </div>
          </div>
        </div>

        <!-- 主趋势图：折线 + 区间切换 -->
        <section class="chart-section chart-section-main">
          <div class="section-header">
            <div>
              <div class="section-title">
                执行趋势
              </div>
              <div class="section-desc">
                成功 / 失败按日统计
              </div>
            </div>
            <el-radio-group v-model="rangeDays" size="small">
              <el-radio-button :value="7">
                近 7 天
              </el-radio-button>
              <el-radio-button :value="30">
                近 30 天
              </el-radio-button>
            </el-radio-group>
          </div>
          <div class="chart-panel">
            <div ref="trendChartRef" class="chart chart-main" :class="{ 'is-hidden': isTrendEmpty }" />
            <el-empty v-if="isTrendEmpty" description="当前区间暂无执行数据" class="chart-empty chart-empty-main" />
          </div>
        </section>

        <!-- 辅助统计图（暂缓展示） -->
        <div v-if="showExtraCharts" class="chart-grid">
          <section class="chart-section">
            <div class="section-header">
              <div>
                <div class="section-title">
                  任务成功率排行
                </div>
                <div class="section-desc">
                  保留重点任务横向对比
                </div>
              </div>
            </div>
            <div class="chart-panel">
              <div ref="rankChartRef" class="chart chart-side" :class="{ 'is-hidden': isRankEmpty }" />
              <el-empty v-if="isRankEmpty" description="暂无可统计的执行数据" class="chart-empty" />
            </div>
          </section>

          <section class="chart-section">
            <div class="section-header">
              <div>
                <div class="section-title">
                  分组启停分布
                </div>
                <div class="section-desc">
                  看清哪些分组仍在运行，哪些已停用
                </div>
              </div>
            </div>
            <div class="chart-panel">
              <div ref="groupStatusChartRef" class="chart chart-side" :class="{ 'is-hidden': isGroupStatusEmpty }" />
              <el-empty v-if="isGroupStatusEmpty" description="暂无分组统计数据" class="chart-empty" />
            </div>
          </section>
        </div>
      </div>
    </el-scrollbar>
  </el-dialog>
</template>

<style scoped lang="scss">
.dialog-header {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.dialog-title {
  font-size: 22px;
  font-weight: 600;
  line-height: 1.2;
  color: var(--el-text-color-primary);
}

.dialog-subtitle {
  font-size: 13px;
  line-height: 1.5;
  color: var(--el-text-color-secondary);
}

.stats-panel {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

// 汇总卡：登录趋势同款灰底卡片，图标底 + 大数字
.summary-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 12px;
}

.summary-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 14px 16px;
  border-radius: 8px;
  background: var(--el-fill-color-light);
}

.summary-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 48px;
  height: 48px;
  flex-shrink: 0;
  border-radius: 10px;
  font-size: 26px;

  &.is-primary {
    background: var(--el-color-primary-light-8);
    color: var(--el-color-primary);
  }

  &.is-success {
    background: var(--el-color-success-light-8);
    color: var(--el-color-success);
  }

  &.is-danger {
    background: var(--el-color-danger-light-8);
    color: var(--el-color-danger);
  }

  &.is-warning {
    background: var(--el-color-warning-light-8);
    color: var(--el-color-warning);
  }

  :deep(.el-icon) {
    display: flex;
    width: 26px;
    height: 26px;

    svg {
      width: 100%;
      height: 100%;
    }
  }
}

.summary-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
  min-width: 0;
}

.summary-label {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  white-space: nowrap;
}

.summary-value {
  font-size: 24px;
  font-weight: 700;
  line-height: 1.25;
  color: var(--el-text-color-primary);
}

.chart-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 16px;
}

.chart-section {
  padding: 18px;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 12px;
}

.chart-section-main {
  padding-bottom: 14px;
}

.section-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.section-title {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc {
  margin-top: 2px;
  font-size: 12px;
  line-height: 1.5;
  color: var(--el-text-color-secondary);
}

.chart {
  width: 100%;
}

.chart-panel {
  position: relative;
}

.chart-main {
  height: 320px;
}

.chart-side {
  height: 260px;
}

.chart-empty {
  min-height: 260px;
}

.chart-empty-main {
  min-height: 320px;
}

.is-hidden {
  visibility: hidden;
}

.stats-scroll {
  flex: 1;
  min-height: 0;

  // 底部留白，避免滚动到底内容贴边
  :deep(.el-scrollbar__view) {
    padding-bottom: 8px;
  }
}

:deep(.task-stats-dialog .el-dialog__body) {
  display: flex;
  flex-direction: column;
  padding: 8px 0 0;
  max-height: calc(88vh - 96px);
  overflow: hidden;
}

@media (max-width: 1200px) {
  .summary-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .chart-grid {
    grid-template-columns: 1fr;
  }
}
</style>
