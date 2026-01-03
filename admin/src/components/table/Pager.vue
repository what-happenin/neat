<template>
  <div class="pager-box">
    <el-pagination
      background
      :current-page="pageIndex"
      :page-sizes="pageSizes"
      :page-size="pageSize"
      :layout="layout"
      :total="totalCount"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  pageIndex: { type: Number, default: 1 },
  pageSize: { type: Number, default: 10 },
  totalCount: { type: Number, default: 0 },
  pageSizes: { type: Array, default: () => [10, 20, 50, 100] },
  layout: { type: String, default: 'total, sizes, prev, pager, next, jumper' },
})

// 事件说明：
// - update:pageIndex(Number): 在页码变化时触发，向父组件同步当前页码
// - update:pageSize(Number): 在每页数量变化时触发，向父组件同步每页数量
// - change({ pageIndex, pageSize }): 在任一分页参数变化后触发，便于一次性监听并发起数据刷新
const emits = defineEmits(['update:pageIndex', 'update:pageSize', 'change'])

// 触发时机：用户修改“每页数量”
// 负责任务：同步 pageSize，并以变更后的 pageSize 携带当前 pageIndex 回调 change
const handleSizeChange = (val) => {
  emits('update:pageSize', val)
  emits('change', { pageIndex: props.pageIndex, pageSize: val })
}

// 触发时机：用户切换页码
// 负责任务：同步 pageIndex，并以变更后的 pageIndex 携带当前 pageSize 回调 change
const handleCurrentChange = (val) => {
  emits('update:pageIndex', val)
  emits('change', { pageIndex: val, pageSize: props.pageSize })
}
</script>

<style scoped>
.pager-box {
  margin-top: 12px;
}
</style>

