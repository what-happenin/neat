<script setup lang="ts">
import type { ChartDataRow } from '@/components/chart/ChartLine.vue'
import type { ChartPieDataItem } from '@/components/chart/ChartPie.vue'
import type { ChartRadarDataItem, ChartRadarIndicator } from '@/components/chart/ChartRadar.vue'
import ChartLine from '@/components/chart/ChartLine.vue'
import ChartPie from '@/components/chart/ChartPie.vue'
import ChartRadar from '@/components/chart/ChartRadar.vue'

// --- 图表数据 ---
const chartData: ChartDataRow[] = [
  { date: '1月', value: 820 },
  { date: '2月', value: 932 },
  { date: '3月', value: 901 },
  { date: '4月', value: 934 },
  { date: '5月', value: 1290 },
  { date: '6月', value: 1330 },
  { date: '7月', value: 1320 },
]

const scatterData: ChartDataRow[] = [
  { x: 10.0, y: 8.04 },
  { x: 8.0, y: 6.95 },
  { x: 13.0, y: 7.58 },
  { x: 9.0, y: 8.81 },
  { x: 11.0, y: 8.33 },
  { x: 14.0, y: 9.96 },
  { x: 6.0, y: 7.24 },
  { x: 4.0, y: 4.26 },
  { x: 12.0, y: 10.84 },
  { x: 7.0, y: 4.82 },
  { x: 5.0, y: 5.68 },
]

const pieData: ChartPieDataItem[] = [
  { value: 1048, name: 'Search Engine' },
  { value: 735, name: 'Direct' },
  { value: 580, name: 'Email' },
  { value: 484, name: 'Union Ads' },
  { value: 300, name: 'Video Ads' },
]

const radarIndicator: ChartRadarIndicator[] = [
  { name: 'Sales', max: 6500 },
  { name: 'Administration', max: 16000 },
  { name: 'Information Technology', max: 30000 },
  { name: 'Customer Support', max: 38000 },
  { name: 'Development', max: 52000 },
  { name: 'Marketing', max: 25000 },
]

const radarData: ChartRadarDataItem[] = [
  {
    value: [4200, 3000, 20000, 35000, 50000, 18000],
    name: 'Allocated Budget',
  },
  {
    value: [5000, 14000, 28000, 31000, 42000, 21000],
    name: 'Actual Spending',
  },
]
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="12">
        <el-card shadow="hover" header="ChartLine (折线图)">
          <ChartLine
            width="100%"
            height="350px"
            :data="chartData"
            :node="{ name: 'date', value: 'value' }"
            :title="{ text: '月度销售趋势' }"
          />
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="ChartLine (Type='bar' 柱状图)">
          <ChartLine
            type="bar"
            width="100%"
            height="350px"
            :data="chartData"
            :node="{ name: 'date', value: 'value' }"
            :title="{ text: '月度销售对比' }"
          />
        </el-card>
      </el-col>
    </el-row>
    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="ChartLine (Type='scatter' 散点图)">
          <ChartLine
            type="scatter"
            width="100%"
            height="350px"
            :data="scatterData"
            :node="{ name: 'x', value: 'y' }"
            :title="{ text: '数据分布' }"
            :symbol-size="14"
          />
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="ChartPie (饼图)">
          <ChartPie
            width="100%"
            height="350px"
            :data="pieData"
            :title="{ text: '访问来源' }"
          />
        </el-card>
      </el-col>
    </el-row>
    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="ChartRadar (雷达图)">
          <ChartRadar
            width="100%"
            height="350px"
            :data="radarData"
            :indicator="radarIndicator"
            :title="{ text: '预算 vs 开销' }"
          />
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<style lang="scss" scoped>
.component-group {
  padding: 10px;
}
.mt-20 { margin-top: 20px; }
</style>
