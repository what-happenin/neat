<script setup>
import { computed, ref } from 'vue'
import { DEFAULT_PAGE_SIZE, PAGE_SIZE_OPTIONS } from '@/constants/layout'

/*
  组件名称：ProTreeTable（树列表）
  用途：树形数据的"列表"形态（菜单、组织、文件、任务），外壳与 ProTable 一致，表格为树表。
  约定（新骨架标准）：
  1. 数据字段：id / children / hasChildren（可通过 rowKey / treeProps 覆盖）。
  2. 默认展开：树深 ≤ autoExpandMaxDepth 时全展开，否则收起（避免深树一屏展开刷屏）。
  3. 工具栏统一靠右（toolbar-right 插槽）。
*/

const props = defineProps({
  data: {
    type: Array,
    default: () => [],
  },
  rowKey: {
    type: String,
    default: 'id',
  },
  // 树字段约定：children / hasChildren
  treeProps: {
    type: Object,
    default: () => ({ children: 'children', hasChildren: 'hasChildren' }),
  },
  loading: {
    type: Boolean,
    default: false,
  },
  // 树深 ≤ 该值 → 默认全展开；否则默认收起
  autoExpandMaxDepth: {
    type: Number,
    default: 2,
  },
  // 强制全展开
  defaultExpandAll: {
    type: Boolean,
    default: false,
  },
  showToolbar: {
    type: Boolean,
    default: true,
  },
  border: {
    type: Boolean,
    default: true,
  },
  stripe: {
    type: Boolean,
    default: true,
  },
  // 分页（树列表通常不分页，默认关闭）
  pagination: {
    type: Boolean,
    default: false,
  },
  total: {
    type: Number,
    default: 0,
  },
  page: {
    type: Number,
    default: 1,
  },
  pageSize: {
    type: Number,
    default: DEFAULT_PAGE_SIZE,
  },
})

const emit = defineEmits(['refresh', 'selection-change', 'sort-change', 'update:page', 'update:pageSize'])

const tableRef = ref(null)

const childField = computed(() => props.treeProps?.children || 'children')

/** 计算树的最大深度 */
function maxDepth(nodes, depth = 1) {
  if (!Array.isArray(nodes) || nodes.length === 0)
    return depth - 1
  return nodes.reduce((max, node) => {
    const children = node?.[childField.value]
    const childDepth = Array.isArray(children) && children.length
      ? maxDepth(children, depth + 1)
      : depth
    return Math.max(max, childDepth)
  }, depth)
}

/** 收集全部有子节点的 key */
function collectExpandableKeys(nodes, acc = []) {
  (nodes || []).forEach((node) => {
    const children = node?.[childField.value]
    if (Array.isArray(children) && children.length) {
      acc.push(node[props.rowKey])
      collectExpandableKeys(children, acc)
    }
  })
  return acc
}

// 默认展开的节点：树浅则全展开，树深则收起
const expandRowKeys = computed(() => {
  if (props.defaultExpandAll)
    return collectExpandableKeys(props.data)
  return maxDepth(props.data) <= props.autoExpandMaxDepth
    ? collectExpandableKeys(props.data)
    : []
})

function handleSelectionChange(val) {
  emit('selection-change', val)
}

function handleSizeChange(val) {
  emit('update:pageSize', val)
  emit('refresh')
}

function handleCurrentChange(val) {
  emit('update:page', val)
  emit('refresh')
}

function clearSelection() {
  tableRef.value?.clearSelection()
}

defineExpose({
  tableRef,
  clearSelection,
})
</script>

<template>
  <div class="pro-tree-table-container">
    <!-- Toolbar：统一靠右 -->
    <div v-if="showToolbar" class="table-toolbar">
      <slot name="toolbar-right" />
    </div>

    <el-table
      ref="tableRef"
      v-bind="$attrs"
      v-loading="loading"
      :data="data"
      :row-key="rowKey"
      :tree-props="treeProps"
      :expand-row-keys="expandRowKeys"
      :border="border"
      :stripe="stripe"
      style="width: 100%"
      @selection-change="handleSelectionChange"
      @sort-change="(val) => emit('sort-change', val)"
    >
      <slot />
    </el-table>

    <div v-if="pagination" class="pagination-box">
      <el-pagination
        :current-page="page"
        :page-size="pageSize"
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

.pro-tree-table-container {
  /* 工具栏：统一靠右 */
  .table-toolbar {
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 10px;
    margin-bottom: var(--app-margin);
  }

  /* 分页：靠右，顶部留白 */
  .pagination-box {
    margin-top: var(--app-margin);
    display: flex;
    justify-content: flex-end;
  }
}
</style>
