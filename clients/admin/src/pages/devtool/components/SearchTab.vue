<script setup lang="ts">
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { ElMessage } from 'element-plus'
import { reactive } from 'vue'
import SearchForm from '@/components/search/SearchForm.vue'

// --- 搜索表单（本地 mock 三条件） ---
const searchModel = reactive<SearchFormModel>({
  keyword: '',
  dept: '',
  createDate: '',
})

const searchColumns: SearchFormColumn[] = [
  { prop: 'keyword', label: '关键字', type: 'input', placeholder: '名称 / 编码模糊搜索' },
  {
    prop: 'dept',
    label: '部门',
    type: 'select',
    options: [
      { label: '前端组', value: 'fe' },
      { label: '后端组', value: 'be' },
      { label: '市场部', value: 'market' },
    ],
  },
  { prop: 'createDate', label: '创建时间', type: 'date-picker', props: { type: 'date' } },
]

function handleSearch() {
  ElMessage.info('演示查询：联调时替换为真实列表请求')
}

function handleReset() {
  searchModel.keyword = ''
  searchModel.dept = ''
  searchModel.createDate = ''
  ElMessage.info('已重置查询条件')
}
</script>

<template>
  <div class="component-group">
    <el-card shadow="hover" header="SearchForm (搜索表单)">
      <SearchForm v-model="searchModel" :columns="searchColumns" @search="handleSearch" @reset="handleReset" />
    </el-card>
  </div>
</template>

<style lang="scss" scoped>
.component-group {
  padding: 10px;
}
</style>
