<script setup lang="ts">
import { ref } from 'vue'
// Table
import ProTable from '@/components/table/ProTable.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'

// --- 数据表格（本地 mock） ---
interface DemoTableRow {
  id: number
  name: string
  department: string
  status: string
}

const demoTableData: DemoTableRow[] = [
  { id: 1, name: '张伟', department: '前端组', status: '启用' },
  { id: 2, name: '李娜', department: '后端组', status: '启用' },
  { id: 3, name: '王强', department: '销售一组', status: '停用' },
  { id: 4, name: '赵敏', department: '市场部', status: '启用' },
]

const tablePage = ref(1)
const tablePageSize = ref(10)

// --- 树表格（本地 mock 树） ---
interface DemoTreeRow {
  id: number
  name: string
  type: string
  children?: DemoTreeRow[]
}

const demoTreeData: DemoTreeRow[] = [
  {
    id: 1,
    name: '技术部',
    type: '部门',
    children: [
      { id: 11, name: '前端组', type: '小组' },
      { id: 12, name: '后端组', type: '小组' },
    ],
  },
  {
    id: 2,
    name: '市场部',
    type: '部门',
    children: [
      { id: 21, name: '销售一组', type: '小组' },
    ],
  },
]
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="24">
        <el-card shadow="hover" header="ProTable (高级表格)">
          <ProTable
            v-model:page="tablePage"
            v-model:page-size="tablePageSize"
            :data="demoTableData"
            :total="demoTableData.length"
            :show-toolbar="false"
          >
            <el-table-column type="index" label="序号" width="60" />
            <el-table-column prop="name" label="姓名" min-width="100" />
            <el-table-column prop="department" label="部门" min-width="120" />
            <el-table-column prop="status" label="状态" min-width="80" />
          </ProTable>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="24">
        <el-card shadow="hover" header="ProTreeTable (树表格)">
          <ProTreeTable :data="demoTreeData" row-key="id" :default-expand-all="true">
            <el-table-column prop="name" label="名称" min-width="180" />
            <el-table-column prop="type" label="类型" min-width="100" />
          </ProTreeTable>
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
