<script setup>
import { defineEmits, defineProps } from 'vue'

const props = defineProps({
  data: { type: Array, default: () => [] },
  loading: { type: Boolean, default: false },
  pagination: {
    type: Object,
    default: () => ({
      currentPage: 1,
      pageSize: 10,
      total: 0,
    }),
  },
})

const emit = defineEmits(['page-change'])
function onPageChange(page) {
  emit('page-change', page)
}
</script>

<template>
  <el-card shadow="never" class="page-table">
    <el-table v-loading="loading" :data="data" stripe style="width: 100%">
      <slot />
      <template #empty>
        <slot name="empty">
          <el-empty description="暂无数据" />
        </slot>
      </template>
    </el-table>
    <div class="pagination-container mart-20">
      <div v-if="pagination && typeof pagination.total === 'number'" class="total-cn">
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

<style scoped>
.pagination-container {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.total-cn { color: #606266; font-size: 13px; }
</style>
