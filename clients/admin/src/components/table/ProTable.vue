<script setup lang="ts" generic="T = Record<string, unknown>">
import type { TableInstance } from 'element-plus'
import type { VNode } from 'vue'
import type { SortChange } from '@/composables/useListHelpers'
import { WarningFilled } from '@element-plus/icons-vue'
import { reactive, ref, watch } from 'vue'
import { DEFAULT_PAGE_SIZE, PAGE_SIZE_OPTIONS } from '@/constants/layout'

/*
  组件名称：ProTable (高级表格组件)
  作用：封装 Element Plus Table 与 Pagination，统一处理分页、加载状态、工具栏布局。
  特点：
  1. 内置分页逻辑，通过 v-model:page 和 v-model:pageSize 双向绑定。
  2. 提供 toolbar-right 插槽（**统一靠右**，符合新骨架标准）。
  3. 统一 Loading 状态展示。
*/

/** 表格行数据的默认形状（页面可传入具体实体类型覆盖） */
export type ProTableRow = Record<string, unknown>

/** 列定义：供页面层复用的列项类型（本组件通过默认插槽渲染 el-table-column） */
export interface ProTableColumn<T = ProTableRow> {
  /** 字段名 */
  prop?: keyof T & string
  /** 列标题 */
  label?: string
  /** 固定宽度 */
  width?: number | string
  /** 最小宽度 */
  minWidth?: number | string
  /** 固定列 */
  fixed?: boolean | 'left' | 'right'
  /** 对齐方式 */
  align?: 'left' | 'center' | 'right'
  /** 是否可排序（'custom' 表示后端排序） */
  sortable?: boolean | 'custom'
  /** 内容过长时是否显示 tooltip */
  showOverflowTooltip?: boolean
  /** 自定义插槽名（默认插槽内使用） */
  slot?: string
  /** 格式化函数 */
  formatter?: (row: T, column?: unknown, cellValue?: unknown, index?: number) => string
  /** 透传给 el-table-column 的额外属性 */
  props?: Record<string, unknown>
}

/** 分页对象：配合 v-model:page / v-model:pageSize 使用 */
export interface ProTablePagination {
  page: number
  pageSize: number
  total: number
}

/** ProTable 属性 */
export interface ProTableProps<T = ProTableRow> {
  /** 表格数据源 */
  data?: T[]
  /** 分页页码 */
  page?: number
  /** 分页大小 */
  pageSize?: number
  /** 加载状态 (Loading) */
  loading?: boolean
  /** 加载失败状态 (加载中不显示；展示失败占位 + 重试按钮) */
  error?: boolean
  /** 数据总条数 (用于分页) */
  total?: number
  /** 是否显示分页组件 */
  pagination?: boolean
  /** 是否显示顶部工具栏 */
  showToolbar?: boolean
  /** 是否显示导出按钮 (默认关闭) */
  showExport?: boolean
  /** 是否显示表格边框 */
  border?: boolean
  /** 是否显示斑马纹 */
  stripe?: boolean
  /**
   * 表格行 key（Element Plus row-key，支持字段名或函数）
   * 默认按数据主键 id 生成，翻页时行按主键重建而非按 index 复用，
   * 避免行 DOM 原地 patch 引发 v-if/v-else 分支并存帧导致行高抖动。
   * 数据源主键非 id 时可传自定义字段名（或函数）覆盖。
   */
  rowKey?: string | ((row: T) => string)
}

/** ProTable 事件 */
export interface ProTableEmits<T = ProTableRow> {
  'update:page': [val: number]
  'update:pageSize': [val: number]
  'refresh': []
  'selection-change': [val: T[]]
  'sort-change': [val: SortChange]
}

/** ProTable 插槽 */
export interface ProTableSlots {
  /** 默认插槽：放置 el-table-column */
  'default'?: () => VNode[]
  /** 工具栏右侧操作区 */
  'toolbar-right'?: () => VNode[]
}

const props = withDefaults(defineProps<ProTableProps<T>>(), {
  // 表格数据源
  data: () => [],
  // 分页页码
  page: 1,
  // 分页大小
  pageSize: DEFAULT_PAGE_SIZE,
  // 加载状态 (Loading)
  loading: false,
  // 加载失败状态 (默认非失败)
  error: false,
  // 数据总条数 (用于分页)
  total: 0,
  // 是否显示分页组件
  pagination: true,
  // 是否显示顶部工具栏
  showToolbar: true,
  // 是否显示导出按钮 (默认关闭)
  showExport: false,
  // 是否显示表格边框
  border: true,
  // 是否显示斑马纹
  stripe: true,
  // 表格行 key（默认按主键 id）：翻页时行按主键重建，避免行 DOM 原地 patch 引发中间态
  rowKey: 'id',
})

// 定义事件
const emit = defineEmits<ProTableEmits<T>>()

defineSlots<ProTableSlots>()

// 分页信息模型
const pageInfo = reactive<{ pageIndex: number, pageSize: number }>({
  pageIndex: props.page,
  pageSize: props.pageSize,
})

// 监听 props 变化同步到内部 state
watch(() => props.page, val => pageInfo.pageIndex = val)
watch(() => props.pageSize, val => pageInfo.pageSize = val)

// 处理每页条数变化 (Page Size Change)
function handleSizeChange(val: number) {
  emit('update:pageSize', val)
  emit('refresh') // 触发刷新
}

// 处理页码变化 (Current Page Change)
function handleCurrentChange(val: number) {
  emit('update:page', val)
  emit('refresh') // 触发刷新
}

// 处理多选框变化 (Selection Change)
function handleSelectionChange(val: T[]) {
  emit('selection-change', val)
}

// 处理排序变化 (Sort Change)
function handleSortChange(val: SortChange) {
  emit('sort-change', val)
}

// 暴露 Table 实例方法 (Expose Table Methods)
const tableRef = ref<TableInstance>()

// 清除选中
function clearSelection() {
  tableRef.value?.clearSelection()
}

defineExpose({
  tableRef,
  clearSelection,
})
</script>

<template>
  <div class="pro-table-container">
    <!-- Toolbar：统一靠右（顺序由调用方在 slot 内决定：刷新/导出 → 新增 → 批量删除） -->
    <div v-if="showToolbar" class="table-toolbar">
      <slot name="toolbar-right">
        <el-button-group>
          <!-- 导出按钮 (仅当 showExport 为 true 时显示) -->
          <el-button v-if="showExport" icon="Download" circle />
        </el-button-group>
      </slot>
    </div>

    <!-- 表格内容 -->
    <el-table
      ref="tableRef"
      v-bind="$attrs"
      v-loading="loading"
      :data="data"
      :border="border"
      :stripe="stripe"
      :row-key="rowKey"
      style="width: 100%"
      @selection-change="handleSelectionChange"
      @sort-change="handleSortChange"
    >
      <slot />
      <!-- 加载失败占位：数据为空且 error=true 时展示（替代默认"暂无数据"） -->
      <template #empty>
        <div v-if="error && !loading" class="table-error">
          <el-icon :size="24" class="table-error-icon">
            <WarningFilled />
          </el-icon>
          <span>数据加载失败，请重试</span>
          <el-button size="small" type="primary" plain @click="emit('refresh')">
            重试
          </el-button>
        </div>
        <span v-else-if="!loading">暂无数据</span>
      </template>
    </el-table>

    <!-- Pagination -->
    <div v-if="pagination" class="pagination-box">
      <el-pagination
        v-model:current-page="pageInfo.pageIndex"
        v-model:page-size="pageInfo.pageSize"
        :page-sizes="PAGE_SIZE_OPTIONS"
        :background="true"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.pro-table-container {
  /* 工具栏布局：统一靠右（新骨架标准） */
  .table-toolbar {
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 10px;
    margin-bottom: 8px;
  }

  /* 分页栏布局：靠右对齐，顶部留白 */
  .pagination-box {
    margin-top: var(--app-margin); /* 使用 Token */
    display: flex;
    justify-content: flex-end; /* 通常分页靠右更符合习惯，若需靠左可改为 flex-start */
  }

  /* 加载失败占位：图标 + 文案 + 重试按钮垂直居中 */
  .table-error {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 10px;
    .table-error-icon {
      color: var(--el-color-warning);
    }
  }
}
</style>
