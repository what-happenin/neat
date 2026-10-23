<script setup lang="ts">
import { ref } from 'vue'
import PageContainer from '@/components/layout/PageContainer.vue'
// Tab 子组件（私有演示，就近 `devtool/components/`，不污染全局组件库）
import ChartTab from './components/ChartTab.vue'
import ControlTab from './components/ControlTab.vue'
import LayoutTab from './components/LayoutTab.vue'
import MediaTab from './components/MediaTab.vue'
import SearchTab from './components/SearchTab.vue'
import TableTab from './components/TableTab.vue'
import UploadTab from './components/UploadTab.vue'

const activeTab = ref('control')
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '开发者工具' }, { title: '组件展示' }]">
    <!-- 页头定位说明：组件橱窗的真实用途 -->
    <el-alert
      class="page-intro"
      type="info"
      :closable="false"
      show-icon
      title="开发者用组件橱窗：真实渲染 + 可交互示例，改动组件后据此做视觉回归"
    />

    <el-card class="box-card" shadow="never">
      <el-tabs v-model="activeTab">
        <el-tab-pane label="表单控件" name="control">
          <ControlTab />
        </el-tab-pane>
        <el-tab-pane label="数据表格" name="table">
          <TableTab />
        </el-tab-pane>
        <el-tab-pane label="搜索" name="search">
          <SearchTab />
        </el-tab-pane>
        <el-tab-pane label="布局" name="layout">
          <LayoutTab />
        </el-tab-pane>
        <el-tab-pane label="文件上传" name="upload">
          <UploadTab />
        </el-tab-pane>
        <el-tab-pane label="媒体" name="media">
          <MediaTab />
        </el-tab-pane>
        <!-- 图表（lazy：首次激活才挂载，避免隐藏容器下 ECharts 拿不到宽度渲染 100px 兜底） -->
        <el-tab-pane label="图表" name="chart" lazy>
          <ChartTab />
        </el-tab-pane>
      </el-tabs>
    </el-card>
  </PageContainer>
</template>

<style lang="scss" scoped>
.box-card {
  min-height: calc(100vh - 120px);
}
.page-intro {
  margin-bottom: 12px;
}
</style>
