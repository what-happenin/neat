<template>
  <el-card shadow="never" class="page-table">
    <el-table :data="data" stripe style="width: 100%" v-loading="loading">
      <slot></slot>
      <template #empty>
        <slot name="empty">
          <el-empty description="暂无数据" />
        </slot>
      </template>
    </el-table>
    <div class="pagination-container mart-20">
      <div class="total-cn" v-if="pagination && typeof pagination.total === 'number'">
        共 {{ pagination.total }} 条
      </div>
      <el-pagination
        :current-page="pagination.currentPage"
        :page-size="pagination.pageSize"
        :total="pagination.total"
        layout="prev, pager, next"
        @current-change="onPageChange"
      />
    </div>
  </el-card>
</template>

<script setup>
import { defineProps, defineEmits } from 'vue'

const props = defineProps({
  data: { type: Array, default: () => [] },
  loading: { type: Boolean, default: false },
  pagination: {
    type: Object,
    default: () => ({
      currentPage: 1,
      pageSize: 10,
      total: 0
    })
  }
})

const emit = defineEmits(['page-change'])
const onPageChange = (page) => {
  emit('page-change', page)
}
</script>

<style scoped>
.pagination-container {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.total-cn { color: #606266; font-size: 13px; }
</style>
