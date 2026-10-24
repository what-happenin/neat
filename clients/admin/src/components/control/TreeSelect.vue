<script setup lang="ts">
/*
  通用树形选择组件（TreeSelect）
  用途：树形结构数据的"单选/多选"下拉选择，适用于组织、菜单、权限、分类等场景。
  实现：基于 Element Plus 自带的 el-tree-select，封装常见配置项，避免各页面重复造轮子。

  与 DropdownSelect 的区别：
    - DropdownSelect 只有单选、无过滤；TreeSelect 支持过滤搜索、多选（勾选）、级联关联等。
    - 组织"上级组织/新增子级"等要求**禁止选父级**的单个反选场景仍可继续用 DropdownSelect，
      需要"可搜索 / 可多选 / 可勾选半选"的场景请用本组件。

  使用示例（单选，组织）：
    <TreeSelect v-model="parentId" :data="orgTree" label-prop="name" />
  使用示例（多选勾选，权限）：
    <TreeSelect v-model="permIds" multiple :data="permTree" check-strictly />
*/

import { computed } from 'vue'

/** 选中值类型：支持数字或字符串 id */
export type TreeSelectValue = number | string

/** 树节点：允许承载任意业务字段 */
export interface TreeSelectNode {
  value?: TreeSelectValue
  label?: string
  disabled?: boolean
  children?: TreeSelectNode[]
  [key: string]: unknown
}

/** TreeSelect 属性 */
interface TreeSelectOptions {
  /** v-model 绑定值：单选为 value，多选为 value 数组 */
  modelValue?: TreeSelectValue | TreeSelectValue[] | null
  /** 树数据 */
  data?: TreeSelectNode[]
  /** 取值字段名（节点上哪个字段作为选中值），默认 value */
  valueProp?: string
  /** 显示文本字段名，默认 label */
  labelProp?: string
  /** 子节点字段名，默认 children */
  childrenProp?: string
  /** 是否多选（勾选框级联），默认 false */
  multiple?: boolean
  /** 是否显示过滤搜索框，默认 true */
  filterable?: boolean
  /** 是否可清空，默认 true */
  clearable?: boolean
  /** 是否禁用 */
  disabled?: boolean
  /** 占位文案 */
  placeholder?: string
  /** 勾选时父节点与其子节点是否取消关联（true=父子独立、可半选），默认 false */
  checkStrictly?: boolean
  /** 是否默认展开全部节点 */
  defaultExpandAll?: boolean
  /** 透传到 el-tree-select 的其它属性（如 collapse-tags 等） */
  extra?: Record<string, unknown>
}

const props = withDefaults(defineProps<TreeSelectOptions>(), {
  modelValue: null,
  data: () => [],
  valueProp: 'value',
  labelProp: 'label',
  childrenProp: 'children',
  multiple: false,
  filterable: true,
  clearable: true,
  disabled: false,
  placeholder: '请选择',
  checkStrictly: false,
  defaultExpandAll: true,
  extra: () => ({}),
})

const emit = defineEmits<{
  'update:modelValue': [val: TreeSelectValue | TreeSelectValue[] | null]
  'change': [val: TreeSelectValue | TreeSelectValue[] | null]
}>()

/** 绑定值：null 归一为空（el-tree-select 内部不接受 null，用 undefined 表示未选） */
const boundValue = computed(() => props.modelValue ?? undefined)

/** 把任意"树数据"归一为 el-tree-select 需要的 { value, label, children } 形状（不改原对象） */
const normalizedData = computed<TreeSelectNode[]>(() =>
  (props.data || []).map(node => normalizeNode(node)),
)

function normalizeNode(node: TreeSelectNode): TreeSelectNode {
  const raw = node as Record<string, unknown>
  const value = raw[props.valueProp] as TreeSelectValue
  const label = (raw[props.labelProp] as string) ?? String(value)
  const children = raw[props.childrenProp] as TreeSelectNode[] | undefined
  return {
    ...node,
    value,
    label,
    disabled: raw.disabled as boolean,
    children: Array.isArray(children) ? children.map(c => normalizeNode(c)) : undefined,
  }
}
</script>

<template>
  <el-tree-select
    :model-value="boundValue"
    :data="normalizedData"
    :multiple="multiple"
    :filterable="filterable"
    :clearable="clearable"
    :disabled="disabled"
    :placeholder="placeholder"
    :check-strictly="checkStrictly"
    :default-expand-all="defaultExpandAll"
    :collapse-tags="multiple"
    node-key="value"
    :props="{ label: 'label', children: 'children', disabled: 'disabled' }"
    style="width: 100%"
    v-bind="extra"
    @update:model-value="(v: TreeSelectValue | TreeSelectValue[]) => emit('update:modelValue', v)"
    @change="(v: TreeSelectValue | TreeSelectValue[]) => emit('change', v)"
  />
</template>
