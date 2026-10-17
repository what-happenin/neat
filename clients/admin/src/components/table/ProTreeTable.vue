<script setup lang="ts" generic="T = Record<string, unknown>">
import type { TableInstance } from 'element-plus'
import type { VNode } from 'vue'
import type { SortChange } from '@/composables/useListHelpers'
import { computed, ref, watch } from 'vue'
import { DEFAULT_PAGE_SIZE, PAGE_SIZE_OPTIONS } from '@/constants/layout'

/*
  组件名称：ProTreeTable（树列表）
  用途：树形数据的"列表"形态（菜单、组织、文件、任务），外壳与 ProTable 一致，表格为树表。
  约定（新骨架标准）：
  1. 数据字段：id / children / hasChildren（可通过 rowKey / treeProps 覆盖）。
  2. 默认展开：树深 ≤ autoExpandMaxDepth 时全展开，否则收起（避免深树一屏展开刷屏）。
  3. 工具栏统一靠右（toolbar-right 插槽）。
*/

/** 树行数据的默认形状（页面可传入具体实体类型覆盖） */
export type ProTreeTableRow = Record<string, unknown>

/** el-table 的 tree-props 配置 */
export interface ProTreeTableTreeProps {
  /** 子节点字段名 */
  children?: string
  /** 是否有子节点字段名 */
  hasChildren?: string
}

/** 展开行的 key 类型 */
export type ProTreeTableRowKey = string | number

/** ProTreeTable 属性 */
export interface ProTreeTableProps<T = ProTreeTableRow> {
  /** 树形数据源 */
  data?: T[]
  /** 行唯一标识字段名 */
  rowKey?: string
  /** 树字段约定：children / hasChildren */
  treeProps?: ProTreeTableTreeProps
  /** 加载状态 */
  loading?: boolean
  /** 树深 ≤ 该值 → 默认全展开；否则默认收起 */
  autoExpandMaxDepth?: number
  /** 强制全展开 */
  defaultExpandAll?: boolean
  /** 是否显示顶部工具栏 */
  showToolbar?: boolean
  /** 是否显示表格边框 */
  border?: boolean
  /** 是否显示斑马纹 */
  stripe?: boolean
  /** 分页（树列表通常不分页，默认关闭） */
  pagination?: boolean
  /** 数据总条数 */
  total?: number
  /** 分页页码 */
  page?: number
  /** 分页大小 */
  pageSize?: number
}

/** ProTreeTable 事件 */
export interface ProTreeTableEmits<T = ProTreeTableRow> {
  'refresh': []
  'selection-change': [val: T[]]
  'sort-change': [val: SortChange]
  'update:page': [val: number]
  'update:pageSize': [val: number]
}

/** ProTreeTable 插槽 */
export interface ProTreeTableSlots {
  /** 默认插槽：放置 el-table-column */
  'default'?: () => VNode[]
  /** 工具栏右侧操作区 */
  'toolbar-right'?: () => VNode[]
}

const props = withDefaults(defineProps<ProTreeTableProps<T>>(), {
  data: () => [],
  rowKey: 'id',
  // 树字段约定：children / hasChildren
  treeProps: () => ({ children: 'children', hasChildren: 'hasChildren' }),
  loading: false,
  // 树深 ≤ 该值 → 默认全展开；否则默认收起
  autoExpandMaxDepth: 2,
  // 强制全展开
  defaultExpandAll: false,
  showToolbar: true,
  border: true,
  stripe: true,
  // 分页（树列表通常不分页，默认关闭）
  pagination: false,
  total: 0,
  page: 1,
  pageSize: DEFAULT_PAGE_SIZE,
})

const emit = defineEmits<ProTreeTableEmits<T>>()

defineSlots<ProTreeTableSlots>()

const tableRef = ref<TableInstance>()

const childField = computed(() => props.treeProps?.children || 'children')

/**
 * 读取节点上的动态字段值。
 * 泛型 T 不保证索引签名，这里按运行期形状收窄为 Record 后取值（不影响运行期）。
 */
function readField(node: T, key: string): unknown {
  return (node as Record<string, unknown>)[key]
}

/** 计算树的最大深度 */
function maxDepth(nodes: T[], depth = 1): number {
  if (!Array.isArray(nodes) || nodes.length === 0)
    return depth - 1
  return nodes.reduce((max, node) => {
    const children = node == null ? undefined : readField(node, childField.value)
    const childDepth = Array.isArray(children) && children.length
      ? maxDepth(children as T[], depth + 1)
      : depth
    return Math.max(max, childDepth)
  }, depth)
}

/** 收集全部有子节点的 key */
function collectExpandableKeys(nodes: T[], acc: ProTreeTableRowKey[] = []): ProTreeTableRowKey[] {
  (nodes || []).forEach((node) => {
    const children = node == null ? undefined : readField(node, childField.value)
    if (Array.isArray(children) && children.length) {
      acc.push(readField(node, props.rowKey) as ProTreeTableRowKey)
      collectExpandableKeys(children as T[], acc)
    }
  })
  return acc
}

/** 按默认策略计算应展开的节点 key 集合 */
function defaultExpandKeys(nodes: T[]): ProTreeTableRowKey[] {
  if (props.defaultExpandAll)
    return collectExpandableKeys(nodes)
  return maxDepth(nodes) <= props.autoExpandMaxDepth
    ? collectExpandableKeys(nodes)
    : []
}

// 受控展开集合：默认用 `defaultExpandKeys` 填充；用户手动展开/收起后以其为真理源，
// 数据刷新（替换 listData）时保留既有展开，避免整棵树被重置为收起/默认态（问题 #7/#8）。
const expandedKeys = ref<ProTreeTableRowKey[]>([])

// 是否已被用户手动干预过（展开/收起）
let userTouched = false

// 数据变化：首次用默认策略；刷新时保留用户展开，并对新出现的可展开节点补默认展开。
watch(() => props.data, (val) => {
  const newData = val || []
  if (!userTouched) {
    expandedKeys.value = defaultExpandKeys(newData)
    return
  }
  // 兼容刷新：合并当前展开与新数据里的默认展开节点
  const merged = new Set(expandedKeys.value)
  defaultExpandKeys(newData).forEach((k: ProTreeTableRowKey) => merged.add(k))
  expandedKeys.value = Array.from(merged)
}, { immediate: true })

/**
 * 用户展开/收起任意行时同步展开集合，并标记已手动干预。
 * el-table 在两种模式下第二个参数不同：
 *  - 树形模式（tree 属性）→ boolean（该行本次是展开还是收起）
 *  - 非树形展开列 → T[]（当前全部展开的行）
 * 这里按运行期形状兼容两种签名，避免裸调 .map 崩溃。
 */
function handleExpandChange(row: T, expanded: T[] | boolean) {
  userTouched = true
  const key = readField(row, props.rowKey) as ProTreeTableRowKey
  if (Array.isArray(expanded)) {
    // 非树形模式：以 el-table 回传的展开行集合为准
    expandedKeys.value = expanded
      .map(r => readField(r, props.rowKey) as ProTreeTableRowKey)
      .filter((k: ProTreeTableRowKey) => k !== null && k !== undefined)
    return
  }
  // 树形模式：按当前行展开/收起增量更新受控集合
  const next = new Set(expandedKeys.value)
  if (expanded) {
    if (key !== null && key !== undefined) {
      next.add(key)
    }
  }
  else {
    next.delete(key)
  }
  expandedKeys.value = Array.from(next)
}

function handleSelectionChange(val: T[]) {
  emit('selection-change', val)
}

function handleSortChange(val: SortChange) {
  emit('sort-change', val)
}

function handleSizeChange(val: number) {
  emit('update:pageSize', val)
  emit('refresh')
}

function handleCurrentChange(val: number) {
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
      :expand-row-keys="expandedKeys"
      :border="border"
      :stripe="stripe"
      style="width: 100%"
      @selection-change="handleSelectionChange"
      @expand-change="handleExpandChange"
      @sort-change="handleSortChange"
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
    margin-bottom: 8px;
  }

  /* 分页：靠右，顶部留白 */
  .pagination-box {
    margin-top: var(--app-margin);
    display: flex;
    justify-content: flex-end;
  }
}
</style>
