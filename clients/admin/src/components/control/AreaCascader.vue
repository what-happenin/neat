<script setup lang="ts">
import type { CascaderProps } from 'element-plus'
import { ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'

/** el-cascader 的 option 形状 */
interface CascaderNode {
  value: string
  label: string
  leaf?: boolean
  [key: string]: unknown
}

/*
  组件：地区级联选择器（AreaCascader）
  用途：省/市/区/乡镇联动选择，value 使用行政区划代码（对齐业界 110000/110100 习惯）
  数据源：/client/area/options?keyword={parentCode}（级联选项接口，带缓存，按级懒加载）
  约定：
  1. v-model 绑定 string | string[]（单选）；echo-path 展示完整路径文案
  2. 停用节点（isActive=false）不下发，避免误选已废止区划
  3. 叶节点 = 乡镇级（level=4）
*/
const props = withDefaults(defineProps<{
  modelValue?: string | string[]
  placeholder?: string
  disabled?: boolean
  clearable?: boolean
  /** 级联层级深度：1省 2市 3区 4镇；默认区级（3 级联动） */
  depth?: number
}>(), {
  modelValue: '',
  placeholder: '请选择省/市/区',
  disabled: false,
  clearable: true,
  depth: 3,
})

const emits = defineEmits<{
  'update:modelValue': [val: string | string[]]
  'change': [val: string | string[]]
}>()

const areaApi = createApi(AreaApi)

// el-cascader 只接受 string[] 作为绑定的级联路径，单选时对外保持 string 契约（内部转数组）
const internalValue = ref<string[]>([])

/** 把外部值转成数组（内部级联 path），单选 string 转单元素数组 */
function normalizeFromOuter(value: any): string[] {
  if (Array.isArray(value))
    return value.map(String).filter(Boolean)
  if (value === null || value === undefined || value === '')
    return []
  return [String(value)]
}

function syncFromOuter() {
  internalValue.value = normalizeFromOuter(props.modelValue)
}
syncFromOuter()

/** 单选场景，赋值外部；多选直接透传 */
function emitChange(path: string[]) {
  const val: string | string[] = props.modelValue === null || !Array.isArray(props.modelValue) ? path.at(-1) ?? '' : path
  emits('update:modelValue', val)
  emits('change', val)
}

/** lazy 加载：root 为根（省份）；其余按父级 code 取子级 */
const loadOptions: CascaderProps['lazyLoad'] = async (node, resolve) => {
  const parentCode = node.root ? undefined : String(node.value ?? '')
  try {
    const res = await areaApi.clientAreaOptionsGet(parentCode)
    const list = (res.data as unknown as Array<{ code?: string, name: string, level?: number }>) || []
    resolve(list
      .filter(x => x.code)
      .map<CascaderNode>(x => ({
        value: x.code as string,
        label: x.name,
        // 达到指定深度或乡镇级（level=4）不再展开
        leaf: (x.level ?? 1) >= props.depth || (x.level ?? 1) >= 4,
      })))
  }
  catch {
    // 错误提示由 http.js 统一处理
    resolve([])
  }
}

function cascaderProps(): CascaderProps {
  return {
  lazy: true,
  lazyLoad: loadOptions,
  emitPath: true,
}
}

defineExpose({
  internalValue,
})
</script>

<template>
  <el-cascader
    v-model="internalValue"
    :props="cascaderProps()"
    :placeholder="placeholder"
    :disabled="disabled"
    :clearable="clearable"
    :teleported="true"
    style="width: 100%"
    @change="emitChange"
  />
</template>
